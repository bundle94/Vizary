import { useEffect, useState } from 'react';
import { Loader2 } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { AdminConsultationSummaryDto } from '../../types/api';
import { Badge, Card, PageHeader } from '../../components/ui';
import { outcomeTone } from '../../lib/outcome';

export function AdminResultsPage() {
  const [results, setResults] = useState<AdminConsultationSummaryDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    apiClient
      .get<AdminConsultationSummaryDto[]>('/api/admin/results')
      .then((res) => setResults(res.data))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div>
      <PageHeader title="Consultation Results" description="Every saved consultation submitted by registered members." />
      <Card className="overflow-x-auto p-0">
        {loading ? (
          <div className="flex justify-center py-12">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : results.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No consultations have been saved yet.</p>
        ) : (
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase text-slate-500">
              <tr>
                <th className="px-4 py-3">User</th>
                <th className="px-4 py-3">Country</th>
                <th className="px-4 py-3">Completed</th>
                <th className="px-4 py-3">Score</th>
                <th className="px-4 py-3">Outcome</th>
              </tr>
            </thead>
            <tbody>
              {results.map((r) => (
                <tr key={r.sessionId} className="border-b border-slate-100 last:border-0">
                  <td className="px-4 py-3">
                    <p className="font-medium text-slate-800">{r.userFullName}</p>
                    <p className="text-xs text-slate-400">{r.userEmail}</p>
                  </td>
                  <td className="px-4 py-3 text-slate-600">{r.countryName}</td>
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
