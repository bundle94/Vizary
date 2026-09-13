import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { ClipboardList, Loader2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../lib/apiClient';
import type { ConsultationResultDto, CountryDto, QuestionDto, RuleDto } from '../types/api';
import { Button, Card, ErrorAlert, PageHeader } from '../components/ui';

const FROM_COUNTRY_PLACEHOLDER = '{from_selected_country_name}';

export function ConsultationPage() {
  const navigate = useNavigate();
  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [rules, setRules] = useState<RuleDto[]>([]);
  const [questions, setQuestions] = useState<QuestionDto[]>([]);
  const [originCountryId, setOriginCountryId] = useState('');
  const [destinationCountryId, setDestinationCountryId] = useState('');
  const [answers, setAnswers] = useState<Record<string, string>>({});
  const [loadingCountries, setLoadingCountries] = useState(true);
  const [loadingQuestions, setLoadingQuestions] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [selectOriginNotice, setSelectOriginNotice] = useState(false);
  const [blockedMessage, setBlockedMessage] = useState<string | null>(null);
  const [sameCountryError, setSameCountryError] = useState(false);

  useEffect(() => {
    apiClient
      .get<CountryDto[]>('/api/countries')
      .then((res) => setCountries(res.data.sort((a, b) => a.name.localeCompare(b.name))))
      .catch(() => setError('Could not load the country list. Please try again later.'))
      .finally(() => setLoadingCountries(false));

    apiClient
      .get<RuleDto[]>('/api/rules')
      .then((res) => setRules(res.data))
      .catch(() => {
        // Rules are a client-side shortcut only — the backend still enforces them on submit, so a
        // failed fetch here just means the guidance message won't show up before that.
      });
  }, []);

  // Reset answers whenever the destination changes, since that's what determines the question set.
  useEffect(() => {
    setAnswers({});
  }, [destinationCountryId]);

  useEffect(() => {
    if (!destinationCountryId) {
      setQuestions([]);
      setSelectOriginNotice(false);
      setBlockedMessage(null);
      setSameCountryError(false);
      return;
    }

    if (!originCountryId) {
      setQuestions([]);
      setSelectOriginNotice(true);
      setBlockedMessage(null);
      setSameCountryError(false);
      return;
    }

    setSelectOriginNotice(false);

    if (originCountryId === destinationCountryId) {
      setQuestions([]);
      setBlockedMessage(null);
      setSameCountryError(true);
      return;
    }
    setSameCountryError(false);

    // A matching rule is an outright ban — resolve and show its message without ever calling the
    // questions endpoint, since there's nothing left to ask.
    const matchedRule = rules.find(
      (r) => r.toCountryId === destinationCountryId && r.fromCountryIds.includes(originCountryId),
    );
    if (matchedRule) {
      const originName = countries.find((c) => c.id === originCountryId)?.name ?? '';
      setBlockedMessage(matchedRule.message.replaceAll(FROM_COUNTRY_PLACEHOLDER, originName));
      setQuestions([]);
      return;
    }
    setBlockedMessage(null);

    setLoadingQuestions(true);
    apiClient
      .get<QuestionDto[]>('/api/consultation/questions', { params: { destinationCountryId } })
      .then((res) => setQuestions(res.data.sort((a, b) => a.displayOrder - b.displayOrder)))
      .catch(() => setError('Could not load the consultation questions for this country. Please try again later.'))
      .finally(() => setLoadingQuestions(false));
  }, [originCountryId, destinationCountryId, rules, countries]);

  const allAnswered =
    originCountryId !== '' && destinationCountryId !== '' && questions.length > 0 && questions.every((q) => answers[q.id]);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!allAnswered) return;

    setError(null);
    setSubmitting(true);
    try {
      const { data } = await apiClient.post<ConsultationResultDto>('/api/consultation/submit', {
        originCountryId,
        destinationCountryId,
        answers: questions.map((q) => ({ questionId: q.id, optionId: answers[q.id] })),
      });
      navigate('/result', { state: { result: data } });
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not submit your consultation. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  if (loadingCountries) {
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
            1. Which country are you applying from?
          </label>
          <select
            required
            value={originCountryId}
            onChange={(e) => setOriginCountryId(e.target.value)}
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

        <Card>
          <label className="mb-2 flex items-center gap-2 text-sm font-semibold text-slate-800">
            <ClipboardList className="h-4 w-4 text-brand-600" />
            2. Which country are you applying to?
          </label>
          <select
            required
            value={destinationCountryId}
            onChange={(e) => setDestinationCountryId(e.target.value)}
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

        {selectOriginNotice && (
          <div className="rounded-md border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-700">
            Please select which country you are applying from (question 1) before we can load the questions for
            this destination.
          </div>
        )}

        {sameCountryError && <ErrorAlert message="The country you are applying from and the country you are applying to cannot be the same. Please select two different countries." />}

        {blockedMessage && <ErrorAlert message={blockedMessage} />}

        {loadingQuestions && (
          <div className="flex justify-center py-8">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        )}

        {!loadingQuestions &&
          !blockedMessage &&
          questions.map((question, index) => (
            <Card key={question.id}>
              <p className="mb-3 text-sm font-semibold text-slate-800">
                {index + 3}. {question.text}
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

        {destinationCountryId && !loadingQuestions && !selectOriginNotice && !blockedMessage && !sameCountryError && (
          <Button type="submit" disabled={!allAnswered || submitting} className="w-full py-3 text-base">
            {submitting ? 'Calculating your result…' : 'Get My Eligibility Score'}
          </Button>
        )}
      </form>
    </div>
  );
}
