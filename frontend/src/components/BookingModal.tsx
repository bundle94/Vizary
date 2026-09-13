import { useEffect, useRef, useState, type FormEvent } from 'react';
import { Modal } from './Modal';
import { Button, ErrorAlert } from './ui';
import { apiClient, extractErrorMessage } from '../lib/apiClient';
import type { BookingUrlResponse, InitializePaymentResponse, PublicFeeDto, VerifyPaymentResponse } from '../types/api';

const FEE_KEY = 'ONE_ON_ONE_CONSULTATION_FEE';
const POLL_INTERVAL_MS = 3000;

type Step = 'details' | 'payment' | 'scheduling';

export function BookingModal({ open, onClose }: { open: boolean; onClose: () => void }) {
  const [step, setStep] = useState<Step>('details');
  const [fee, setFee] = useState<PublicFeeDto | null>(null);
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [paymentInfo, setPaymentInfo] = useState<InitializePaymentResponse | null>(null);
  const [schedulingUrl, setSchedulingUrl] = useState<string | null>(null);
  const pollRef = useRef<ReturnType<typeof setInterval> | null>(null);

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
    setStep('details');
    setFullName('');
    setEmail('');
    setError(null);
    setPaymentInfo(null);
    setSchedulingUrl(null);
    setSubmitting(false);
  }, [open]);

  // Stop polling if the component unmounts mid-payment.
  useEffect(() => stopPolling, []);

  const handleDetailsSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const { data } = await apiClient.post<InitializePaymentResponse>('/api/payments/initialize', {
        feeKey: FEE_KEY,
        email,
        fullName,
      });
      setPaymentInfo(data);
      setStep('payment');
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not start the payment. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  // Every gateway hands back a real hosted-checkout URL in authorizationUrl (Paystack's own
  // checkout page, Flutterwave's, or a future provider's) — opening that directly instead of a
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
          const bookingRes = await apiClient.get<BookingUrlResponse>('/api/booking/scheduling-url', { params: { reference } });
          setSchedulingUrl(bookingRes.data.url);
          setStep('scheduling');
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

  return (
    <Modal open={open} onClose={onClose}>
      {step === 'details' && (
        <div>
          <h3 className="text-lg font-semibold text-slate-900">Book a 1-on-1 Consultation</h3>
          <p className="mt-1 text-sm text-slate-500">
            {fee ? `A one-time fee of ${fee.currency} ${fee.amount.toFixed(2)} applies.` : 'Loading pricing…'}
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
              {submitting ? 'Please wait…' : 'Continue to Payment'}
            </Button>
          </form>
        </div>
      )}

      {step === 'payment' && paymentInfo && (
        <div>
          <h3 className="text-lg font-semibold text-slate-900">Payment</h3>
          <p className="mt-1 text-sm text-slate-500">
            You're about to pay {paymentInfo.currency} {paymentInfo.amount.toFixed(2)} to book your consultation.
          </p>
          {error && (
            <div className="mt-3">
              <ErrorAlert message={error} />
            </div>
          )}
          <div className="mt-4 flex gap-2">
            <Button variant="secondary" onClick={() => setStep('details')} className="px-3 py-2.5">
              Back
            </Button>
            <Button onClick={handlePayNow} disabled={submitting} className="flex-1 py-2.5">
              {submitting ? 'Processing…' : 'Pay Now'}
            </Button>
          </div>
        </div>
      )}

      {step === 'scheduling' && schedulingUrl && (
        <div>
          <h3 className="mb-3 text-lg font-semibold text-slate-900">Pick a time</h3>
          <iframe title="Book your consultation" src={schedulingUrl} className="h-[600px] w-full rounded-lg border-0" />
        </div>
      )}
    </Modal>
  );
}
