import { useState } from 'react';
import { ChevronLeft, ChevronRight, Quote } from 'lucide-react';
import type { TestimonialDto } from '../types/api';

const PAGE_SIZE = 3;

function TestimonialCard({ testimonial }: { testimonial: TestimonialDto }) {
  return (
    <div className="flex h-full flex-col">
      <Quote className="h-6 w-6 shrink-0 text-brand-300" />
      <p className="mt-3 flex-1 text-sm italic text-slate-600">"{testimonial.message}"</p>
      <p className="mt-4 text-sm font-semibold text-slate-800">{testimonial.authorName}</p>
    </div>
  );
}

export function TestimonialsSection({ testimonials }: { testimonials: TestimonialDto[] }) {
  const [page, setPage] = useState(0);

  if (testimonials.length === 0) return null;

  const pageCount = Math.ceil(testimonials.length / PAGE_SIZE);
  const showCarousel = testimonials.length > PAGE_SIZE;
  const visible = testimonials.slice(page * PAGE_SIZE, page * PAGE_SIZE + PAGE_SIZE);

  const prev = () => setPage((p) => (p - 1 + pageCount) % pageCount);
  const next = () => setPage((p) => (p + 1) % pageCount);

  return (
    <section>
      <h2 className="mb-6 text-center text-2xl font-bold text-slate-900">What our users say</h2>
      <div className="flex items-center gap-3">
        {showCarousel && (
          <button
            type="button"
            onClick={prev}
            aria-label="Previous testimonials"
            className="hidden shrink-0 rounded-full border border-slate-200 bg-white p-2 text-slate-500 shadow-sm hover:bg-slate-50 sm:flex"
          >
            <ChevronLeft className="h-5 w-5" />
          </button>
        )}

        <div className="grid flex-1 gap-6 sm:grid-cols-3">
          {visible.map((testimonial) => (
            <TestimonialCard key={testimonial.id} testimonial={testimonial} />
          ))}
        </div>

        {showCarousel && (
          <button
            type="button"
            onClick={next}
            aria-label="Next testimonials"
            className="hidden shrink-0 rounded-full border border-slate-200 bg-white p-2 text-slate-500 shadow-sm hover:bg-slate-50 sm:flex"
          >
            <ChevronRight className="h-5 w-5" />
          </button>
        )}
      </div>

      {showCarousel && (
        <div className="mt-4 flex items-center justify-center gap-3 sm:hidden">
          <button type="button" onClick={prev} aria-label="Previous testimonials" className="rounded-full border border-slate-200 bg-white p-2 text-slate-500">
            <ChevronLeft className="h-4 w-4" />
          </button>
          <button type="button" onClick={next} aria-label="Next testimonials" className="rounded-full border border-slate-200 bg-white p-2 text-slate-500">
            <ChevronRight className="h-4 w-4" />
          </button>
        </div>
      )}

      {showCarousel && (
        <div className="mt-4 flex justify-center gap-1.5">
          {Array.from({ length: pageCount }).map((_, i) => (
            <button
              key={i}
              type="button"
              onClick={() => setPage(i)}
              aria-label={`Go to testimonial page ${i + 1}`}
              className={`h-1.5 rounded-full transition-all ${i === page ? 'w-5 bg-brand-600' : 'w-1.5 bg-slate-300'}`}
            />
          ))}
        </div>
      )}
    </section>
  );
}
