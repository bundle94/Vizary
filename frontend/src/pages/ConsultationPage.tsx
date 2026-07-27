import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { ClipboardList, Loader2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../lib/apiClient';
import type { ConsultationResultDto, CountryDto, QuestionDto } from '../types/api';
import { Button, Card, ErrorAlert, PageHeader } from '../components/ui';

export function ConsultationPage() {
  const navigate = useNavigate();
  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [questions, setQuestions] = useState<QuestionDto[]>([]);
  const [countryId, setCountryId] = useState('');
  const [answers, setAnswers] = useState<Record<string, string>>({});
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([apiClient.get<CountryDto[]>('/api/countries'), apiClient.get<QuestionDto[]>('/api/consultation/questions')])
      .then(([countriesRes, questionsRes]) => {
        setCountries(countriesRes.data.sort((a, b) => a.name.localeCompare(b.name)));
        setQuestions(questionsRes.data.sort((a, b) => a.displayOrder - b.displayOrder));
      })
      .catch(() => setError('Could not load the consultation form. Please try again later.'))
      .finally(() => setLoading(false));
  }, []);

  const allAnswered = countryId !== '' && questions.every((q) => answers[q.id]);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!allAnswered) return;

    setError(null);
    setSubmitting(true);
    try {
      const { data } = await apiClient.post<ConsultationResultDto>('/api/consultation/submit', {
        countryId,
        answers: questions.map((q) => ({ questionId: q.id, optionId: answers[q.id] })),
      });
      navigate('/result', { state: { result: data } });
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not submit your consultation. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center py-20">
        <Loader2 className="h-8 w-8 animate-spin text-brand-600" />
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-2xl">
      <PageHeader
        title="Visa Eligibility Consultation"
        description="Answer honestly for the most accurate result. Your score is calculated instantly."
      />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-6">
        <Card>
          <label className="mb-2 flex items-center gap-2 text-sm font-semibold text-slate-800">
            <ClipboardList className="h-4 w-4 text-brand-600" />
            What country are you applying from?
          </label>
          <select
            required
            value={countryId}
            onChange={(e) => setCountryId(e.target.value)}
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
          >
            <option value="" disabled>
              Select a country…
            </option>
            {countries.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
        </Card>

        {questions.map((question, index) => (
          <Card key={question.id}>
            <p className="mb-3 text-sm font-semibold text-slate-800">
              {index + 1}. {question.text}
            </p>
            <div className="space-y-2">
              {question.options.map((option) => (
                <label
                  key={option.id}
                  className={`flex cursor-pointer items-center gap-3 rounded-md border px-3 py-2 text-sm transition-colors ${
                    answers[question.id] === option.id
                      ? 'border-brand-500 bg-brand-50 text-brand-800'
                      : 'border-slate-200 hover:bg-slate-50'
                  }`}
                >
                  <input
                    type="radio"
                    name={question.id}
                    value={option.id}
                    checked={answers[question.id] === option.id}
                    onChange={() => setAnswers((prev) => ({ ...prev, [question.id]: option.id }))}
                    className="h-4 w-4 text-brand-600"
                  />
                  {option.label}
                </label>
              ))}
            </div>
          </Card>
        ))}

        <Button type="submit" disabled={!allAnswered || submitting} className="w-full py-3 text-base">
          {submitting ? 'Calculating your result…' : 'Get My Eligibility Score'}
        </Button>
      </form>
    </div>
  );
}
