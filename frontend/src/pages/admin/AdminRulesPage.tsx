import { useEffect, useState } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { AdminRuleDto, CountryDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';
import { CountryCheckboxDropdown } from '../../components/CountryCheckboxDropdown';

interface RuleDraft {
  key: string;
  toCountryId: string;
  fromCountryIds: string[];
  message: string;
  isActive: boolean;
}

function toDraft(r?: AdminRuleDto): RuleDraft {
  if (!r) {
    return { key: '', toCountryId: '', fromCountryIds: [], message: '', isActive: true };
  }
  return { key: r.key, toCountryId: r.toCountryId, fromCountryIds: r.fromCountryIds, message: r.message, isActive: r.isActive };
}

function RuleForm({
  draft,
  countries,
  onChange,
  onSave,
  onCancel,
  saving,
}: {
  draft: RuleDraft;
  countries: CountryDto[];
  onChange: (d: RuleDraft) => void;
  onSave: () => void;
  onCancel?: () => void;
  saving: boolean;
}) {
  return (
    <div className="space-y-3">
      <div className="flex flex-wrap gap-3">
        <div className="min-w-[180px] flex-1">
          <label className="mb-1 block text-xs font-medium text-slate-500">Key</label>
          <input
            value={draft.key}
            onChange={(e) => onChange({ ...draft, key: e.target.value })}
            placeholder="e.g. USA_BANNED_LIST"
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
          />
        </div>
        <div className="min-w-[180px] flex-1">
          <label className="mb-1 block text-xs font-medium text-slate-500">To country</label>
          <select
            value={draft.toCountryId}
            onChange={(e) => onChange({ ...draft, toCountryId: e.target.value })}
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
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
        </div>
        <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
          <input type="checkbox" checked={draft.isActive} onChange={(e) => onChange({ ...draft, isActive: e.target.checked })} className="h-4 w-4" />
          Active
        </label>
      </div>

      <div>
        <label className="mb-1 block text-xs font-medium text-slate-500">From countries</label>
        <CountryCheckboxDropdown
          countries={countries}
          selectedIds={draft.fromCountryIds}
          onChange={(fromCountryIds) => onChange({ ...draft, fromCountryIds })}
        />
      </div>

      <div>
        <label className="mb-1 block text-xs font-medium text-slate-500">
          Message — use <code className="rounded bg-slate-100 px-1 py-0.5">{'{from_selected_country_name}'}</code> to insert the applicant's chosen origin country
        </label>
        <textarea
          rows={2}
          value={draft.message}
          onChange={(e) => onChange({ ...draft, message: e.target.value })}
          className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
        />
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

export function AdminRulesPage() {
  const [rules, setRules] = useState<AdminRuleDto[]>([]);
  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editDraft, setEditDraft] = useState<RuleDraft>(toDraft());
  const [creating, setCreating] = useState(false);
  const [newDraft, setNewDraft] = useState<RuleDraft>(toDraft());
  const [saving, setSaving] = useState(false);

  const load = () => {
    Promise.all([apiClient.get<AdminRuleDto[]>('/api/admin/rules'), apiClient.get<CountryDto[]>('/api/admin/countries')])
      .then(([rRes, cRes]) => {
        setRules(rRes.data);
        setCountries(cRes.data.sort((a, b) => a.name.localeCompare(b.name)));
      })
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const countryName = (id: string) => countries.find((c) => c.id === id)?.name ?? 'Unknown';

  const startEdit = (rule: AdminRuleDto) => {
    setEditingId(rule.id);
    setEditDraft(toDraft(rule));
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setSaving(true);
    setError(null);
    try {
      await apiClient.put(`/api/admin/rules/${editingId}`, editDraft);
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not save this rule.'));
    } finally {
      setSaving(false);
    }
  };

  const saveNew = async () => {
    setSaving(true);
    setError(null);
    try {
      await apiClient.post('/api/admin/rules', newDraft);
      setCreating(false);
      setNewDraft(toDraft());
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not create this rule.'));
    } finally {
      setSaving(false);
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/rules/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete this rule.'));
    }
  };

  return (
    <div>
      <PageHeader
        title="Rules"
        description="Outright bans on an origin → destination combination. When an applicant's chosen countries match an active rule, they see the rule's message instead of the questionnaire — no questions are fetched and no score is calculated."
      />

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
          {rules.map((rule) => (
            <Card key={rule.id}>
              {editingId === rule.id ? (
                <RuleForm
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
                      <p className="font-medium text-slate-800">{rule.key}</p>
                      <div className="mt-1 flex flex-wrap items-center gap-2">
                        <Badge tone={rule.isActive ? 'green' : 'slate'}>{rule.isActive ? 'Active' : 'Inactive'}</Badge>
                        <span className="text-xs text-slate-500">
                          {rule.fromCountryIds.map(countryName).join(', ') || 'No origin countries'} → {countryName(rule.toCountryId)}
                        </span>
                      </div>
                    </div>
                    <div className="flex shrink-0 gap-2">
                      <Button variant="secondary" onClick={() => startEdit(rule)} className="px-3 py-1.5 text-xs">
                        Edit
                      </Button>
                      <Button variant="danger" onClick={() => remove(rule.id)} className="px-2 py-1.5 text-xs">
                        <Trash2 className="h-3.5 w-3.5" />
                      </Button>
                    </div>
                  </div>
                  <p className="mt-3 text-sm italic text-slate-600">"{rule.message}"</p>
                </div>
              )}
            </Card>
          ))}

          <Card>
            {creating ? (
              <RuleForm draft={newDraft} countries={countries} onChange={setNewDraft} onSave={saveNew} onCancel={() => setCreating(false)} saving={saving} />
            ) : (
              <button
                onClick={() => setCreating(true)}
                className="flex w-full items-center justify-center gap-2 py-2 text-sm font-medium text-brand-600 hover:underline"
              >
                <Plus className="h-4 w-4" /> Add a new rule
              </button>
            )}
          </Card>
        </div>
      )}
    </div>
  );
}
