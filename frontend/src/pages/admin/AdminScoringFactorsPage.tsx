import { useEffect, useState } from 'react';
import { Loader2, Save } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { ScoringFactorDto } from '../../types/api';
import { Button, Card, ErrorAlert, PageHeader } from '../../components/ui';

export function AdminScoringFactorsPage() {
  const [factors, setFactors] = useState<ScoringFactorDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [savingId, setSavingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    apiClient
      .get<ScoringFactorDto[]>('/api/admin/scoring-factors')
      .then((res) => setFactors(res.data))
      .finally(() => setLoading(false));
  }, []);

  const updateLocal = (id: string, patch: Partial<ScoringFactorDto>) =>
    setFactors((prev) => prev.map((f) => (f.id === id ? { ...f, ...patch } : f)));

  const save = async (factor: ScoringFactorDto) => {
    setSavingId(factor.id);
    setError(null);
    try {
      await apiClient.put(`/api/admin/scoring-factors/${factor.id}`, {
        description: factor.description,
        pointsImpact: factor.pointsImpact,
        isActive: factor.isActive,
      });
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not save this scoring factor.'));
    } finally {
      setSavingId(null);
    }
  };

  return (
    <div>
      <PageHeader
        title="Scoring Factors"
        description="Automatic, non-question factors — e.g. the penalty applied when an applicant's country is flagged."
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
          {factors.map((factor) => (
            <Card key={factor.id}>
              <div className="flex flex-wrap items-end gap-4">
                <div className="min-w-[140px]">
                  <p className="text-xs font-medium uppercase text-slate-400">Key</p>
                  <p className="font-mono text-sm text-slate-700">{factor.key}</p>
                </div>
                <div className="min-w-[240px] flex-1">
                  <label className="mb-1 block text-xs font-medium text-slate-500">Description</label>
                  <input
                    value={factor.description}
                    onChange={(e) => updateLocal(factor.id, { description: e.target.value })}
                    className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
                  />
                </div>
                <div className="w-32">
                  <label className="mb-1 block text-xs font-medium text-slate-500">Points impact</label>
                  <input
                    type="number"
                    value={factor.pointsImpact}
                    onChange={(e) => updateLocal(factor.id, { pointsImpact: Number(e.target.value) })}
                    className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
                  />
                </div>
                <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
                  <input
                    type="checkbox"
                    checked={factor.isActive}
                    onChange={(e) => updateLocal(factor.id, { isActive: e.target.checked })}
                    className="h-4 w-4"
                  />
                  Active
                </label>
                <Button disabled={savingId === factor.id} onClick={() => save(factor)} className="px-3 py-2 text-xs">
                  <Save className="h-3.5 w-3.5" />
                  Save
                </Button>
              </div>
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
