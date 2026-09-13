import { useEffect, useMemo, useState } from 'react';
import { Loader2, Search } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { AdminConsultationDto } from '../../types/api';
import { Card, PageHeader } from '../../components/ui';

export function AdminConsultationsPage() {
  const [consultations, setConsultations] = useState<AdminConsultationDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');

  useEffect(() => {
    apiClient
      .get<AdminConsultationDto[]>('/api/admin/consultations')
      .then((res) => setConsultations(res.data))
      .finally(() => setLoading(false));
  }, []);

  const filtered = useMemo(() => {
    const query = search.trim().toLowerCase();
    if (query === '') return consultations;
    // Searches the whole row, including the rendered date, so "September" or "2026" match too.
    return consultations.filter((c) =>
      [c.inviteeName, c.inviteeEmail, c.consultationType, c.hostName, c.paymentReference, new Date(c.scheduledAt).toLocaleString()]
        .join(' ')
        .toLowerCase()
        .includes(query),
    );
  }, [consultations, search]);

  return (
    <div>
      <PageHeader
        title="Consultations"
        description="Every booked and paid-for consultation. This is a record of what was sold, it cannot be edited or deleted."
      />

      <Card className="mb-4">
        <div className="relative">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
          <input
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Search name, email, consultation type, host, date, or reference…"
            className="w-full rounded-md border border-slate-300 py-2 pl-9 pr-3 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
          />
        </div>
      </Card>

      <Card className="overflow-x-auto p-0">
        {loading ? (
          <div className="flex justify-center py-12">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : consultations.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No consultations have been booked yet.</p>
        ) : filtered.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No consultations match your search.</p>
        ) : (
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase text-slate-500">
              <tr>
                <th className="px-4 py-3">Name</th>
                <th className="px-4 py-3">Email</th>
                <th className="px-4 py-3">Consultation type</th>
                <th className="px-4 py-3">Date and time</th>
                <th className="px-4 py-3">Booked with</th>
                <th className="px-4 py-3">Reference</th>
              </tr>
            </thead>
            <tbody>
              {filtered.map((c) => (
                <tr key={c.paymentReference || `${c.inviteeEmail}-${c.scheduledAt}`} className="border-b border-slate-100 last:border-0">
                  <td className="px-4 py-3 font-medium text-slate-800">{c.inviteeName}</td>
                  <td className="px-4 py-3 text-slate-600">{c.inviteeEmail}</td>
                  <td className="px-4 py-3 text-slate-600">{c.consultationType}</td>
                  <td className="px-4 py-3 text-slate-600">{new Date(c.scheduledAt).toLocaleString()}</td>
                  <td className="px-4 py-3 text-slate-600">{c.hostName}</td>
                  <td className="px-4 py-3 font-mono text-xs text-slate-500">{c.paymentReference}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>
    </div>
  );
}
