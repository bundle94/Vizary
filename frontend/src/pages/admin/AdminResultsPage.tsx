import { useEffect, useMemo, useState } from 'react';
import { Loader2, Search } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { AdminConsultationSummaryDto } from '../../types/api';
import { Badge, Card, PageHeader } from '../../components/ui';
import { outcomeTone } from '../../lib/outcome';

const OUTCOME_OPTIONS = [
  { value: '', label: 'All eligibility' },
  { value: 'Eligible', label: 'Eligible' },
  { value: 'Conditional', label: 'Conditional' },
  { value: 'NotEligible', label: 'Not Eligible' },
];

export function AdminResultsPage() {
  const [results, setResults] = useState<AdminConsultationSummaryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [outcomeFilter, setOutcomeFilter] = useState('');

  useEffect(() => {
    apiClient
      .get<AdminConsultationSummaryDto[]>('/api/admin/results')
      .then((res) => setResults(res.data))
      .finally(() => setLoading(false));
  }, []);

  const filteredResults = useMemo(() => {
    const query = search.trim().toLowerCase();
    return results.filter((r) => {
      const matchesSearch =
        query === '' || r.userFullName.toLowerCase().includes(query) || r.userEmail.toLowerCase().includes(query);
      const matchesOutcome = outcomeFilter === '' || r.outcome === outcomeFilter;
      return matchesSearch && matchesOutcome;
    });
  }, [results, search, outcomeFilter]);

  return (
    <div>
      <PageHeader title="Consultation Results" description="Every saved consultation submitted by registered members." />

      <Card className="mb-4 flex flex-wrap gap-3">
        <div className="relative min-w-[220px] flex-1">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
          <input
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Search by name or email…"
            className="w-full rounded-md border border-slate-300 py-2 pl-9 pr-3 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
          />
        </div>
        <select
          value={outcomeFilter}
          onChange={(e) => setOutcomeFilter(e.target.value)}
          className="rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
        >
          {OUTCOME_OPTIONS.map((o) => (
            <option key={o.value} value={o.value}>
              {o.label}
            </option>
          ))}
        </select>
      </Card>

      <Card className="overflow-x-auto p-0">
        {loading ? (
          <div className="flex justify-center py-12">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : results.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No consultations have been saved yet.</p>
        ) : filteredResults.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No results match your search or filter.</p>
        ) : (
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase text-slate-500">
              <tr>
                <th className="px-4 py-3">User</th>
                <th className="px-4 py-3">Route</th>
                <th className="px-4 py-3">Completed</th>
                <th className="px-4 py-3">Score</th>
                <th className="px-4 py-3">Outcome</th>
              </tr>
            </thead>
            <tbody>
              {filteredResults.map((r) => (
                <tr key={r.sessionId} className="border-b border-slate-100 last:border-0">
                  <td className="px-4 py-3">
                    <p className="font-medium text-slate-800">{r.userFullName}</p>
                    <p className="text-xs text-slate-400">{r.userEmail}</p>
                  </td>
                  <td className="px-4 py-3 text-slate-600">
                    {r.originCountryName} <span className="text-slate-400">→</span> {r.destinationCountryName}
                  </td>
                  <td className="px-4 py-3 text-slate-400">{new Date(r.completedAt).toLocaleString()}</td>
                  <td className="px-4 py-3 font-semibold text-slate-800">{r.totalScore}/100</td>
                  <td className="px-4 py-3">
                    <Badge tone={outcomeTone(r.outcome)}>{r.outcome}</Badge>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>
    </div>
  );
}
