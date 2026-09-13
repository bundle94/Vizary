import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { BarChart3, ClipboardCheck, Globe2, ShieldCheck } from 'lucide-react';
import { apiClient } from '../lib/apiClient';
import type { TestimonialDto } from '../types/api';
import { Button, Card } from '../components/ui';
import { TestimonialsSection } from '../components/TestimonialsSection';
import { PartnerConsultationSection } from '../components/PartnerConsultationSection';

export function LandingPage() {
  const [testimonials, setTestimonials] = useState<TestimonialDto[]>([]);

  useEffect(() => {
    apiClient
      .get<TestimonialDto[]>('/api/testimonials')
      .then((res) => setTestimonials(res.data))
      .catch(() => setTestimonials([]));
  }, []);

  return (
    <div className="space-y-12">
      <section className="rounded-2xl bg-gradient-to-br from-brand-600 to-brand-800 px-8 py-16 text-center text-white shadow-lg">
        <h1 className="text-4xl font-bold tracking-tight sm:text-5xl">Know your visa eligibility in minutes</h1>
        <p className="mx-auto mt-4 max-w-2xl text-brand-100">
          Answer a short consultation quiz and get an instant, transparent eligibility score out of 100 — no
          account required to try it.
        </p>
        <div className="mt-8 flex justify-center gap-3">
          <Link to="/consultation">
            <Button className="px-6 py-3 text-base">Start Free Consultation</Button>
          </Link>
          <Link to="/register">
            <Button variant="secondary" className="bg-white/10 px-6 py-3 text-base text-white hover:bg-white/20">
              Create an account
            </Button>
          </Link>
        </div>
      </section>

      <section className="grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <ClipboardCheck className="h-8 w-8 text-brand-600" />
          <h3 className="mt-3 font-semibold">Quick quiz</h3>
          <p className="mt-1 text-sm text-slate-500">A handful of questions about your situation and travel history.</p>
        </Card>
        <Card>
          <Globe2 className="h-8 w-8 text-brand-600" />
          <h3 className="mt-3 font-semibold">Country aware</h3>
          <p className="mt-1 text-sm text-slate-500">Accounts for country-specific risk factors in the scoring model.</p>
        </Card>
        <Card>
          <BarChart3 className="h-8 w-8 text-brand-600" />
          <h3 className="mt-3 font-semibold">Visual results</h3>
          <p className="mt-1 text-sm text-slate-500">See your score and a full breakdown as easy-to-read charts.</p>
        </Card>
        <Card>
          <ShieldCheck className="h-8 w-8 text-brand-600" />
          <h3 className="mt-3 font-semibold">Transparent scoring</h3>
          <p className="mt-1 text-sm text-slate-500">Every factor is configured and auditable — no black-box guessing.</p>
        </Card>
      </section>

      <TestimonialsSection testimonials={testimonials} />

      <PartnerConsultationSection />
    </div>
  );
}
