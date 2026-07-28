import { useEffect, useRef, useState } from 'react';
import { AlertTriangle, CheckCircle2, ChevronDown, Loader2, Plus, Save, Trash2, X } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { AdminQuestionDto, CountryDto, QuestionScoreSummaryDto, UpsertQuestionOptionRequest } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';

interface OptionDraft {
  id?: string;
  label: string;
  scoreValue: number;
  displayOrder: number;
}

interface QuestionDraft {
  text: string;
  displayOrder: number;
  isActive: boolean;
  isGeneral: boolean;
  countryIds: string[];
  options: OptionDraft[];
}

function toDraft(q?: AdminQuestionDto): QuestionDraft {
  if (!q) {
    return {
      text: '',
      displayOrder: 1,
      isActive: true,
      isGeneral: true,
      countryIds: [],
      options: [{ label: '', scoreValue: 0, displayOrder: 1 }],
    };
  }
  return {
    text: q.text,
    displayOrder: q.displayOrder,
    isActive: q.isActive,
    isGeneral: q.isGeneral,
    countryIds: q.countryIds,
    options: q.options.map((o) => ({ id: o.id, label: o.label, scoreValue: o.scoreValue, displayOrder: o.displayOrder })),
  };
}

function OptionEditor({ options, onChange }: { options: OptionDraft[]; onChange: (opts: OptionDraft[]) => void }) {
  const update = (index: number, patch: Partial<OptionDraft>) =>
    onChange(options.map((o, i) => (i === index ? { ...o, ...patch } : o)));

  const remove = (index: number) => onChange(options.filter((_, i) => i !== index));

  const add = () => onChange([...options, { label: '', scoreValue: 0, displayOrder: options.length + 1 }]);

  return (
    <div className="space-y-2">
      {options.map((option, index) => (
        <div key={option.id ?? `new-${index}`} className="flex items-center gap-2">
          <input
            value={option.label}
            onChange={(e) => update(index, { label: e.target.value })}
            placeholder="Answer label"
            className="flex-1 rounded-md border border-slate-300 px-2 py-1.5 text-sm"
          />
          <input
            type="number"
            value={option.scoreValue}
            onChange={(e) => update(index, { scoreValue: Number(e.target.value) })}
            className="w-20 rounded-md border border-slate-300 px-2 py-1.5 text-sm"
            title="Score"
          />
          <button type="button" onClick={() => remove(index)} className="text-slate-400 hover:text-red-600">
            <X className="h-4 w-4" />
          </button>
        </div>
      ))}
      <button type="button" onClick={add} className="flex items-center gap-1 text-xs font-medium text-brand-600 hover:underline">
        <Plus className="h-3.5 w-3.5" /> Add option
      </button>
    </div>
  );
}

function CountryCheckboxDropdown({
  countries,
  selectedIds,
  onChange,
}: {
  countries: CountryDto[];
  selectedIds: string[];
  onChange: (ids: string[]) => void;
}) {
  const [open, setOpen] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const toggle = (id: string) =>
    onChange(selectedIds.includes(id) ? selectedIds.filter((s) => s !== id) : [...selectedIds, id]);

  const label = selectedIds.length === 0 ? 'Select countries…' : `${selectedIds.length} countr${selectedIds.length === 1 ? 'y' : 'ies'} selected`;

  return (
    <div className="relative" ref={containerRef}>
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="flex w-64 items-center justify-between rounded-md border border-slate-300 px-3 py-2 text-left text-sm"
      >
        <span className={selectedIds.length === 0 ? 'text-slate-400' : 'text-slate-700'}>{label}</span>
        <ChevronDown className="h-4 w-4 text-slate-400" />
      </button>
      {open && (
        <div className="absolute z-20 mt-1 max-h-64 w-64 overflow-y-auto rounded-md border border-slate-200 bg-white p-2 shadow-lg">
          {countries.map((country) => (
            <label key={country.id} className="flex items-center gap-2 rounded px-2 py-1.5 text-sm hover:bg-slate-50">
              <input
                type="checkbox"
                checked={selectedIds.includes(country.id)}
                onChange={() => toggle(country.id)}
                className="h-4 w-4"
              />
              {country.name}
            </label>
          ))}
        </div>
      )}
    </div>
  );
}

function QuestionForm({
  draft,
  countries,
  onChange,
  onSave,
  onCancel,
  saving,
}: {
  draft: QuestionDraft;
  countries: CountryDto[];
  onChange: (d: QuestionDraft) => void;
  onSave: () => void;
  onCancel?: () => void;
  saving: boolean;
}) {
  return (
    <div className="space-y-3">
      <div className="flex gap-3">
        <div className="flex-1">
          <label className="mb-1 block text-xs font-medium text-slate-500">Question text</label>
          <input
            value={draft.text}
            onChange={(e) => onChange({ ...draft, text: e.target.value })}
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
          />
        </div>
        <div className="w-24">
          <label className="mb-1 block text-xs font-medium text-slate-500">Order</label>
          <input
            type="number"
            value={draft.displayOrder}
            onChange={(e) => onChange({ ...draft, displayOrder: Number(e.target.value) })}
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
          />
        </div>
        <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
          <input type="checkbox" checked={draft.isActive} onChange={(e) => onChange({ ...draft, isActive: e.target.checked })} className="h-4 w-4" />
          Active
        </label>
      </div>

      <div>
        <label className="mb-1 block text-xs font-medium text-slate-500">Applies to</label>
        <div className="flex flex-wrap items-center gap-4">
          <label className="flex items-center gap-1.5 text-sm text-slate-600">
            <input
              type="radio"
              checked={draft.isGeneral}
              onChange={() => onChange({ ...draft, isGeneral: true })}
              className="h-4 w-4"
            />
            General (every applicant)
          </label>
          <label className="flex items-center gap-1.5 text-sm text-slate-600">
            <input
              type="radio"
              checked={!draft.isGeneral}
              onChange={() => onChange({ ...draft, isGeneral: false })}
              className="h-4 w-4"
            />
            Specific countries
          </label>
          {!draft.isGeneral && (
            <CountryCheckboxDropdown
              countries={countries}
              selectedIds={draft.countryIds}
              onChange={(countryIds) => onChange({ ...draft, countryIds })}
            />
          )}
        </div>
      </div>

      <div>
        <p className="mb-1 text-xs font-medium text-slate-500">Answer options (score contributes to the 0-100 total)</p>
        <OptionEditor options={draft.options} onChange={(options) => onChange({ ...draft, options })} />
      </div>

      <div className="flex gap-2">
        <Button onClick={onSave} disabled={saving} className="px-3 py-1.5 text-xs">
          <Save className="h-3.5 w-3.5" /> Save
        </Button>
        {onCancel && (
          <Button variant="secondary" onClick={onCancel} className="px-3 py-1.5 text-xs">
            Cancel
          </Button>
        )}
      </div>
    </div>
  );
}

export function AdminQuestionsPage() {
  const [questions, setQuestions] = useState<AdminQuestionDto[]>([]);
  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [summary, setSummary] = useState<QuestionScoreSummaryDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editDraft, setEditDraft] = useState<QuestionDraft>(toDraft());
  const [creating, setCreating] = useState(false);
  const [newDraft, setNewDraft] = useState<QuestionDraft>(toDraft());
  const [saving, setSaving] = useState(false);

  const load = () => {
    Promise.all([
      apiClient.get<AdminQuestionDto[]>('/api/admin/questions'),
      apiClient.get<QuestionScoreSummaryDto>('/api/admin/questions/score-summary'),
      apiClient.get<CountryDto[]>('/api/admin/countries'),
    ])
      .then(([qRes, sRes, cRes]) => {
        setQuestions(qRes.data.sort((a, b) => a.displayOrder - b.displayOrder));
        setSummary(sRes.data);
        setCountries(cRes.data.sort((a, b) => a.name.localeCompare(b.name)));
      })
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const countryName = (id: string) => countries.find((c) => c.id === id)?.name ?? 'Unknown';

  const toRequestOptions = (options: OptionDraft[]): UpsertQuestionOptionRequest[] =>
    options.map((o) => ({ id: o.id ?? null, label: o.label, scoreValue: o.scoreValue, displayOrder: o.displayOrder }));

  const startEdit = (question: AdminQuestionDto) => {
    setEditingId(question.id);
    setEditDraft(toDraft(question));
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setSaving(true);
    setError(null);
    try {
      await apiClient.put(`/api/admin/questions/${editingId}`, {
        text: editDraft.text,
        displayOrder: editDraft.displayOrder,
        isActive: editDraft.isActive,
        isGeneral: editDraft.isGeneral,
        countryIds: editDraft.countryIds,
        options: toRequestOptions(editDraft.options),
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not save this question.'));
    } finally {
      setSaving(false);
    }
  };

  const saveNew = async () => {
    setSaving(true);
    setError(null);
    try {
      await apiClient.post('/api/admin/questions', {
        text: newDraft.text,
        displayOrder: newDraft.displayOrder,
        isActive: newDraft.isActive,
        isGeneral: newDraft.isGeneral,
        countryIds: newDraft.countryIds,
        options: toRequestOptions(newDraft.options),
      });
      setCreating(false);
      setNewDraft(toDraft());
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not create this question.'));
    } finally {
      setSaving(false);
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/questions/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete this question.'));
    }
  };

  return (
    <div>
      <PageHeader title="Consultation Questions" description="Each question's options carry the score that feeds the eligibility model." />

      {summary && (
        <div className="mb-6 space-y-3">
          <Card className={summary.generalIsBalanced ? 'bg-emerald-50 ring-1 ring-emerald-200' : 'bg-amber-50 ring-1 ring-amber-200'}>
            <div className="flex items-center gap-3">
              {summary.generalIsBalanced ? (
                <CheckCircle2 className="h-6 w-6 text-emerald-600" />
              ) : (
                <AlertTriangle className="h-6 w-6 text-amber-600" />
              )}
              <div>
                <p className="font-semibold text-slate-800">
                  General questions' best-case scores sum to {summary.generalMaxScore} / 100
                </p>
                <p className="text-xs text-slate-500">
                  {summary.generalIsBalanced
                    ? 'Baseline scoring is balanced — a perfect quiz yields exactly 100 points for any country with no specific questions.'
                    : 'Adjust general option scores so the maximum achievable baseline total is exactly 100.'}
                </p>
              </div>
            </div>
          </Card>

          {summary.perCountry.length > 0 && (
            <Card>
              <p className="mb-2 text-sm font-semibold text-slate-800">Per-country totals (general + country-specific)</p>
              <ul className="space-y-1">
                {summary.perCountry.map((c) => (
                  <li key={c.countryId} className="flex items-center justify-between rounded-md bg-slate-50 px-3 py-1.5 text-sm">
                    <span className="text-slate-600">{c.countryName}</span>
                    <span className="flex items-center gap-2">
                      <span className="text-slate-500">
                        {summary.generalMaxScore} + {c.countrySpecificMaxScore} = {c.totalMaxScore}
                      </span>
                      <Badge tone={c.isBalanced ? 'green' : 'amber'}>{c.isBalanced ? 'Balanced' : 'Unbalanced'}</Badge>
                    </span>
                  </li>
                ))}
              </ul>
            </Card>
          )}
        </div>
      )}

      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      {loading ? (
        <div className="flex justify-center py-12">
          <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
        </div>
      ) : (
        <div className="space-y-4">
          {questions.map((question) => (
            <Card key={question.id}>
              {editingId === question.id ? (
                <QuestionForm
                  draft={editDraft}
                  countries={countries}
                  onChange={setEditDraft}
                  onSave={saveEdit}
                  onCancel={() => setEditingId(null)}
                  saving={saving}
                />
              ) : (
                <div>
                  <div className="flex items-start justify-between gap-3">
                    <div>
                      <p className="font-medium text-slate-800">
                        {question.displayOrder}. {question.text}
                      </p>
                      <div className="mt-1 flex flex-wrap items-center gap-2">
                        <Badge tone={question.isActive ? 'green' : 'slate'}>{question.isActive ? 'Active' : 'Inactive'}</Badge>
                        <Badge tone={question.isGeneral ? 'slate' : 'amber'}>
                          {question.isGeneral ? 'General' : question.countryIds.map(countryName).join(', ') || 'No countries selected'}
                        </Badge>
                        <span className="text-xs text-slate-400">
                          max {question.options.length ? Math.max(...question.options.map((o) => o.scoreValue)) : 0} pts
                        </span>
                      </div>
                    </div>
                    <div className="flex shrink-0 gap-2">
                      <Button variant="secondary" onClick={() => startEdit(question)} className="px-3 py-1.5 text-xs">
                        Edit
                      </Button>
                      <Button variant="danger" onClick={() => remove(question.id)} className="px-2 py-1.5 text-xs">
                        <Trash2 className="h-3.5 w-3.5" />
                      </Button>
                    </div>
                  </div>
                  <ul className="mt-3 space-y-1 text-sm text-slate-600">
                    {question.options.map((o) => (
                      <li key={o.id} className="flex justify-between rounded-md bg-slate-50 px-3 py-1.5">
                        <span>{o.label}</span>
                        <span className={o.scoreValue >= 0 ? 'text-emerald-700' : 'text-red-600'}>
                          {o.scoreValue >= 0 ? '+' : ''}
                          {o.scoreValue}
                        </span>
                      </li>
                    ))}
                  </ul>
                </div>
              )}
            </Card>
          ))}

          <Card>
            {creating ? (
              <QuestionForm
                draft={newDraft}
                countries={countries}
                onChange={setNewDraft}
                onSave={saveNew}
                onCancel={() => setCreating(false)}
                saving={saving}
              />
            ) : (
              <button
                onClick={() => setCreating(true)}
                className="flex w-full items-center justify-center gap-2 py-2 text-sm font-medium text-brand-600 hover:underline"
              >
                <Plus className="h-4 w-4" /> Add a new question
              </button>
            )}
          </Card>
        </div>
      )}
    </div>
  );
}
