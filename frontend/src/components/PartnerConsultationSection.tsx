import { useState } from 'react';
import { CheckCircle2, Users } from 'lucide-react';
import { Button } from './ui';
import { BookingModal } from './BookingModal';

const BENEFITS = [
  'Speak directly with a licensed immigration partner, not just an algorithm',
  'Personalized guidance that goes beyond your automated eligibility score',
  'Priority review of your documents before you apply',
  'Ask questions specific to your situation in real time',
];

export function PartnerConsultationSection() {
  const [modalOpen, setModalOpen] = useState(false);
  const [imageFailed, setImageFailed] = useState(false);

  return (
    <section className="grid overflow-hidden rounded-2xl sm:grid-cols-2">
      <div className="relative min-h-[280px] sm:min-h-[420px]">
        {!imageFailed ? (
          <img
            src="/consultation-partners.png"
            alt="Two consultation partners smiling at the camera"
            onError={() => setImageFailed(true)}
            className="h-full w-full object-cover"
          />
        ) : (
          <div className="flex h-full w-full items-center justify-center bg-gradient-to-br from-brand-600 to-brand-800">
            <Users className="h-20 w-20 text-brand-200" />
          </div>
        )}
      </div>

      <div className="flex flex-col justify-center bg-white p-8">
        <h2 className="text-2xl font-bold text-slate-900">Want a real person to guide you through it?</h2>
        <p className="mt-2 text-sm text-slate-500">
          Book a one-on-one session with one of our consultation partners for hands-on support tailored to your case.
        </p>

        <ul className="mt-5 space-y-2.5">
          {BENEFITS.map((benefit) => (
            <li key={benefit} className="flex items-start gap-2.5 text-sm text-slate-700">
              <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-brand-600" />
              {benefit}
            </li>
          ))}
        </ul>

        <Button onClick={() => setModalOpen(true)} className="mt-6 w-full py-3 text-base sm:w-auto">
          Book Consultation Now
        </Button>
      </div>

      <BookingModal open={modalOpen} onClose={() => setModalOpen(false)} />
    </section>
  );
}
