import { useEffect, useMemo, useState } from 'react';
import { Loader2, Search } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { AdminPaymentDto } from '../../types/api';
import { Card, PageHeader } from '../../components/ui';

export function AdminPaymentsPage() {
  const [payments, setPayments] = useState<AdminPaymentDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');

  useEffect(() => {
    apiClient
      .get<AdminPaymentDto[]>('/api/admin/payments')
      .then((res) => setPayments(res.data))
      .finally(() => setLoading(false));
  }, []);

  const filteredPayments = useMemo(() => {
    const query = search.trim().toLowerCase();
    if (query === '') return payments;
    return payments.filter(
      (p) =>
        p.fullName.toLowerCase().includes(query) ||
        p.email.toLowerCase().includes(query) ||
        p.reference.toLowerCase().includes(query),
    );
  }, [payments, search]);

  return (
    <div>
      <PageHeader title="Payments" description="Every successful payment. This is a financial record, it cannot be edited or deleted." />

      <Card className="mb-4">
        <div className="relative">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
          <input
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Search by name, email, or payment reference…"
            className="w-full rounded-md border border-slate-300 py-2 pl-9 pr-3 text-sm focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
          />
        </div>
      </Card>

      <Card className="overflow-x-auto p-0">
        {loading ? (
          <div className="flex justify-center py-12">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : payments.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No successful payments yet.</p>
        ) : filteredPayments.length === 0 ? (
          <p className="px-4 py-8 text-center text-sm text-slate-500">No payments match your search.</p>
        ) : (
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase text-slate-500">
              <tr>
                <th className="px-4 py-3">Name</th>
                <th className="px-4 py-3">Email</th>
                <th className="px-4 py-3">Reference</th>
                <th className="px-4 py-3">Fee</th>
                <th className="px-4 py-3">Amount</th>
                <th className="px-4 py-3">Currency</th>
                <th className="px-4 py-3">Date of payment</th>
                <th className="px-4 py-3">Payment gateway</th>
              </tr>
            </thead>
            <tbody>
              {filteredPayments.map((p) => (
                <tr key={p.reference} className="border-b border-slate-100 last:border-0">
                  <td className="px-4 py-3 font-medium text-slate-800">{p.fullName}</td>
                  <td className="px-4 py-3 text-slate-600">{p.email}</td>
                  <td className="px-4 py-3 font-mono text-xs text-slate-500">{p.reference}</td>
                  <td className="px-4 py-3 text-slate-600">{p.feeKey}</td>
                  <td className="px-4 py-3 font-semibold text-slate-800">{p.amount.toFixed(2)}</td>
                  <td className="px-4 py-3 text-slate-600">{p.currency}</td>
                  <td className="px-4 py-3 text-slate-400">{new Date(p.paidAt).toLocaleString()}</td>
                  <td className="px-4 py-3 text-slate-600">{p.gateway}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>
    </div>
  );
}
