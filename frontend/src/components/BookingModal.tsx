import { useEffect, useRef, useState, type FormEvent } from 'react';
import { CheckCircle2 } from 'lucide-react';
import { Modal } from './Modal';
import { Button, ErrorAlert } from './ui';
import { apiClient, extractErrorMessage } from '../lib/apiClient';
import type {
  BookingUrlResponse,
  InitializePaymentResponse,
  PublicFeeDto,
  ScheduleConsultationResponse,
  VerifyPaymentResponse,
} from '../types/api';

const FEE_KEY = 'ONE_ON_ONE_CONSULTATION_FEE';
const POLL_INTERVAL_MS = 3000;

type Step = 'details' | 'scheduling' | 'payment' | 'done';

export function BookingModal({ open, onClose }: { open: boolean; onClose: () => void }) {
  const [step, setStep] = useState<Step>('details');
  const [fee, setFee] = useState<PublicFeeDto | null>(null);
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [schedulingUrl, setSchedulingUrl] = useState<string | null>(null);
  const [consultationId, setConsultationId] = useState<string | null>(null);
  const [paymentInfo, setPaymentInfo] = useState<InitializePaymentResponse | null>(null);
  const pollRef = useRef<ReturnType<typeof setInterval> | null>(null);
  // Calendly can emit the same "scheduled" message more than once; this keeps us from
  // double-booking the follow-up work even though the backend is idempotent too.
  const handledScheduleRef = useRef(false);

  const stopPolling = () => {
    if (pollRef.current) {
      clearInterval(pollRef.current);
      pollRef.current = null;
    }
  };

  useEffect(() => {
    if (!open) return;
    apiClient
      .get<PublicFeeDto>(`/api/fees/${FEE_KEY}`)
      .then((res) => setFee(res.data))
      .catch(() => setFee(null));
  }, [open]);

  // Reset everything on close so re-opening starts fresh instead of resuming a stale step.
  useEffect(() => {
    if (open) return;
    stopPolling();
    handledScheduleRef.current = false;
    setStep('details');
    setFullName('');
    setEmail('');
    setError(null);
    setSchedulingUrl(null);
    setConsultationId(null);
    setPaymentInfo(null);
    setSubmitting(false);
  }, [open]);

  // Stop polling if the component unmounts mid-payment.
  useEffect(() => stopPolling, []);

  // Scheduling now comes first: once Calendly reports a booked slot we record it (server-side the
  // details are re-fetched from Calendly, never trusted from here) and move on to payment.
  useEffect(() => {
    if (step !== 'scheduling' || !schedulingUrl) return;

    const schedulingOrigin = new URL(schedulingUrl).origin;

    const onMessage = async (e: MessageEvent) => {
      if (e.origin !== schedulingOrigin) return;
      if (e.data?.event !== 'calendly.event_scheduled') return;
      if (handledScheduleRef.current) return;
      handledScheduleRef.current = true;

      setError(null);
      setSubmitting(true);
      try {
        const { data: scheduled } = await apiClient.post<ScheduleConsultationResponse>('/api/booking/schedule', {
          fullName,
          email,
          eventUri: e.data?.payload?.event?.uri,
          inviteeUri: e.data?.payload?.invitee?.uri,
        });
        setConsultationId(scheduled.consultationId);

        const { data: payment } = await apiClient.post<InitializePaymentResponse>('/api/payments/initialize', {
          feeKey: FEE_KEY,
          email,
          fullName,
        });
        setPaymentInfo(payment);
        setStep('payment');
      } catch (err) {
        handledScheduleRef.current = false;
        setError(extractErrorMessage(err, 'Your slot was booked but we could not start the payment. Please contact support.'));
      } finally {
        setSubmitting(false);
      }
    };

    window.addEventListener('message', onMessage);
    return () => window.removeEventListener('message', onMessage);
  }, [step, schedulingUrl, fullName, email]);

  const handleDetailsSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const { data } = await apiClient.get<BookingUrlResponse>('/api/booking/scheduling-url', {
        params: { fullName, email },
      });
      setSchedulingUrl(data.url);
      setStep('scheduling');
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not open the booking calendar. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  // Every gateway hands back a real hosted-checkout URL in authorizationUrl (Paystack's own
  // checkout page, Flutterwave's, Stripe Checkout), so opening that directly instead of a
  // gateway-specific JS SDK means this modal never needs to know which gateway is active.
  const handlePayNow = () => {
    if (!paymentInfo) return;
    setError(null);

    const popup = window.open(paymentInfo.authorizationUrl, '_blank', 'width=500,height=700');
    if (!popup) {
      setError('Please allow popups for this site, then try again.');
      return;
    }

    setSubmitting(true);
    const reference = paymentInfo.reference;

    pollRef.current = setInterval(async () => {
      if (popup.closed) {
        stopPolling();
        setSubmitting(false);
        setError('Payment window closed before we could confirm your payment. If you completed payment, click "Pay Now" again — it will pick up the same transaction.');
        return;
      }

      try {
        const { data } = await apiClient.post<VerifyPaymentResponse>('/api/payments/verify', { reference });
        if (data.verified) {
          stopPolling();
          popup.close();
          await apiClient.post('/api/booking/confirm', { consultationId, reference });
          setStep('done');
          setSubmitting(false);
        }
        // Not verified yet — the provider may still be waiting on the user, keep polling silently.
      } catch (err) {
        stopPolling();
        setSubmitting(false);
        setError(extractErrorMessage(err, 'Could not confirm your payment. Please contact support.'));
      }
    }, POLL_INTERVAL_MS);
  };

  // Calendly only posts scheduling events back to the parent page when the embed identifies
  // itself as an inline embed on this domain.
  const embeddedSchedulingUrl = schedulingUrl
    ? `${schedulingUrl}${schedulingUrl.includes('?') ? '&' : '?'}embed_domain=${encodeURIComponent(
        window.location.hostname,
      )}&embed_type=Inline`
    : null;

  return (
    <Modal open={open} onClose={onClose}>
      {step === 'details' && (
        <div>
          <h3 className="text-lg font-semibold text-slate-900">Book a 1-on-1 Consultation</h3>
          <p className="mt-1 text-sm text-slate-500">
            {fee
              ? `Pick a time that works for you, then pay the ${fee.currency} ${fee.amount.toFixed(2)} fee to confirm.`
              : 'Loading pricing…'}
          </p>
          {error && (
            <div className="mt-3">
              <ErrorAlert message={error} />
            </div>
          )}
          <form onSubmit={handleDetailsSubmit} className="mt-4 space-y-3">
            <div>
              <label className="mb-1 block text-xs font-medium text-slate-500">Full name</label>
              <input
                required
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
              />
            </div>
            <div>
              <label className="mb-1 block text-xs font-medium text-slate-500">Email</label>
              <input
                required
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
              />
            </div>
            <Button type="submit" disabled={submitting || !fee} className="w-full py-2.5">
              {submitting ? 'Please wait…' : 'Pick a Time'}
            </Button>
          </form>
        </div>
      )}

      {step === 'scheduling' && embeddedSchedulingUrl && (
        <div>
          <h3 className="text-lg font-semibold text-slate-900">Pick a time</h3>
          <p className="mt-1 text-sm text-slate-500">
            {submitting ? 'Confirming your slot…' : "Once you've picked a slot, we'll take you to payment to confirm it."}
          </p>
          {error && (
            <div className="mt-3">
              <ErrorAlert message={error} />
            </div>
          )}
          <iframe title="Book your consultation" src={embeddedSchedulingUrl} className="mt-3 h-[600px] w-full rounded-lg border-0" />
        </div>
      )}

      {step === 'payment' && paymentInfo && (
        <div>
          <h3 className="text-lg font-semibold text-slate-900">Payment</h3>
          <p className="mt-1 text-sm text-slate-500">
            Your slot is reserved. Pay {paymentInfo.currency} {paymentInfo.amount.toFixed(2)} to confirm your consultation.
          </p>
          {error && (
            <div className="mt-3">
              <ErrorAlert message={error} />
            </div>
          )}
          <Button onClick={handlePayNow} disabled={submitting} className="mt-4 w-full py-2.5">
            {submitting ? 'Processing…' : 'Pay Now'}
          </Button>
        </div>
      )}

      {step === 'done' && (
        <div className="py-4 text-center">
          <CheckCircle2 className="mx-auto h-12 w-12 text-emerald-600" />
          <h3 className="mt-3 text-lg font-semibold text-slate-900">Your consultation is confirmed</h3>
          <p className="mt-1 text-sm text-slate-500">
            We've emailed your booking details. We look forward to speaking with you.
          </p>
          <Button onClick={onClose} className="mt-5 w-full py-2.5">
            Done
          </Button>
        </div>
      )}
    </Modal>
  );
}
