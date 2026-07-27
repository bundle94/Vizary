import { useEffect, useState, type FormEvent } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { ThresholdDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';
import { outcomeTone } from '../../lib/outcome';

const OUTCOME_OPTIONS = ['Eligible', 'Conditional', 'NotEligible'] as const;

export function AdminThresholdsPage() {
  const [thresholds, setThresholds] = useState<ThresholdDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [draft, setDraft] = useState<Partial<ThresholdDto>>({});
  const [newThreshold, setNewThreshold] = useState({ minScore: 0, maxScore: 100, outcome: 'Eligible', label: '' });

  const load = () => {
    apiClient
      .get<ThresholdDto[]>('/api/admin/thresholds')
      .then((res) => setThresholds(res.data.sort((a, b) => b.minScore - a.minScore)))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await apiClient.post('/api/admin/thresholds', newThreshold);
      setNewThreshold({ minScore: 0, maxScore: 100, outcome: 'Eligible', label: '' });
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not add threshold.'));
    }
  };

  const startEdit = (threshold: ThresholdDto) => {
    setEditingId(threshold.id);
    setDraft(threshold);
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setError(null);
    try {
      await apiClient.put(`/api/admin/thresholds/${editingId}`, {
        minScore: draft.minScore,
        maxScore: draft.maxScore,
        outcome: draft.outcome,
        label: draft.label,
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not update threshold.'));
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/thresholds/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete threshold.'));
    }
  };

  return (
    <div>
      <PageHeader title="Eligibility Thresholds" description="Configure the score ranges that determine each outcome." />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card className="mb-6">
        <form onSubmit={handleCreate} className="flex flex-wrap items-end gap-3">
          <div className="w-24">
            <label className="mb-1 block text-xs font-medium text-slate-500">Min score</label>
            <input
              type="number"
              min={0}
              max={100}
              value={newThreshold.minScore}
              onChange={(e) => setNewThreshold((v) => ({ ...v, minScore: Number(e.target.value) }))}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div className="w-24">
            <label className="mb-1 block text-xs font-medium text-slate-500">Max score</label>
            <input
              type="number"
              min={0}
              max={100}
              value={newThreshold.maxScore}
              onChange={(e) => setNewThreshold((v) => ({ ...v, maxScore: Number(e.target.value) }))}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Outcome</label>
            <select
              value={newThreshold.outcome}
              onChange={(e) => setNewThreshold((v) => ({ ...v, outcome: e.target.value }))}
              className="rounded-md border border-slate-300 px-3 py-2 text-sm"
            >
              {OUTCOME_OPTIONS.map((o) => (
                <option key={o} value={o}>
                  {o}
                </option>
              ))}
            </select>
          </div>
          <div className="min-w-[200px] flex-1">
            <label className="mb-1 block text-xs font-medium text-slate-500">Label</label>
            <input
              required
              value={newThreshold.label}
              onChange={(e) => setNewThreshold((v) => ({ ...v, label: e.target.value }))}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <Button type="submit" className="px-3 py-2 text-sm">
            <Plus className="h-4 w-4" /> Add
          </Button>
        </form>
      </Card>

      <Card className="overflow-x-auto p-0">
        {loading ? (
          <div className="flex justify-center py-12">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : (
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase text-slate-500">
              <tr>
                <th className="px-4 py-3">Range</th>
                <th className="px-4 py-3">Outcome</th>
                <th className="px-4 py-3">Label</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {thresholds.map((t) => (
                <tr key={t.id} className="border-b border-slate-100 last:border-0">
                  {editingId === t.id ? (
                    <>
                      <td className="px-4 py-2">
                        <div className="flex items-center gap-1">
                          <input
                            type="number"
                            value={draft.minScore}
                            onChange={(e) => setDraft((d) => ({ ...d, minScore: Number(e.target.value) }))}
                            className="w-16 rounded-md border border-slate-300 px-2 py-1 text-sm"
                          />
                          <span>–</span>
                          <input
                            type="number"
                            value={draft.maxScore}
                            onChange={(e) => setDraft((d) => ({ ...d, maxScore: Number(e.target.value) }))}
                            className="w-16 rounded-md border border-slate-300 px-2 py-1 text-sm"
                          />
                        </div>
                      </td>
                      <td className="px-4 py-2">
                        <select
                          value={draft.outcome}
                          onChange={(e) => setDraft((d) => ({ ...d, outcome: e.target.value }))}
                          className="rounded-md border border-slate-300 px-2 py-1 text-sm"
                        >
                          {OUTCOME_OPTIONS.map((o) => (
                            <option key={o} value={o}>
                              {o}
                            </option>
                          ))}
                        </select>
                      </td>
                      <td className="px-4 py-2">
                        <input
                          value={draft.label ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, label: e.target.value }))}
                          className="w-full rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2 text-right">
                        <Button onClick={saveEdit} className="px-3 py-1.5 text-xs">
                          <Save className="h-3.5 w-3.5" /> Save
                        </Button>
                      </td>
                    </>
                  ) : (
                    <>
                      <td className="px-4 py-3 font-medium text-slate-800">
                        {t.minScore}–{t.maxScore}
                      </td>
                      <td className="px-4 py-3">
                        <Badge tone={outcomeTone(t.outcome)}>{t.outcome}</Badge>
                      </td>
                      <td className="px-4 py-3 text-slate-600">{t.label}</td>
                      <td className="px-4 py-3 text-right">
                        <div className="flex justify-end gap-2">
                          <Button variant="secondary" onClick={() => startEdit(t)} className="px-3 py-1.5 text-xs">
                            Edit
                          </Button>
                          <Button variant="danger" onClick={() => remove(t.id)} className="px-2 py-1.5 text-xs">
                            <Trash2 className="h-3.5 w-3.5" />
                          </Button>
                        </div>
                      </td>
                    </>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>
    </div>
  );
}
