import { useEffect, useState, type FormEvent } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { FeeDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';

const emptyForm = { key: '', amount: 0, currency: 'USD', isActive: true };

export function AdminFeesPage() {
  const [fees, setFees] = useState<FeeDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [draft, setDraft] = useState<Partial<FeeDto>>({});
  const [newFee, setNewFee] = useState(emptyForm);

  const load = () => {
    apiClient
      .get<FeeDto[]>('/api/admin/fees')
      .then((res) => setFees(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await apiClient.post('/api/admin/fees', newFee);
      setNewFee(emptyForm);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not add fee.'));
    }
  };

  const startEdit = (fee: FeeDto) => {
    setEditingId(fee.id);
    setDraft(fee);
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setError(null);
    try {
      await apiClient.put(`/api/admin/fees/${editingId}`, {
        key: draft.key,
        amount: draft.amount,
        currency: draft.currency,
        isActive: draft.isActive,
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not update fee.'));
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/fees/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete fee.'));
    }
  };

  return (
    <div>
      <PageHeader
        title="Fees"
        description="Configurable amounts for paid add-ons, e.g. the one-on-one consultation booking fee. Paystack's own API keys live in server config, never here."
      />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card className="mb-6">
        <form onSubmit={handleCreate} className="space-y-3">
          <div className="flex flex-wrap gap-3">
            <div className="min-w-[220px] flex-1">
              <label className="mb-1 block text-xs font-medium text-slate-500">Key</label>
              <input
                required
                value={newFee.key}
                onChange={(e) => setNewFee((v) => ({ ...v, key: e.target.value }))}
                placeholder="e.g. ONE_ON_ONE_CONSULTATION_FEE"
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div className="w-32">
              <label className="mb-1 block text-xs font-medium text-slate-500">Amount</label>
              <input
                required
                type="number"
                step="0.01"
                min="0"
                value={newFee.amount}
                onChange={(e) => setNewFee((v) => ({ ...v, amount: Number(e.target.value) }))}
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div className="w-28">
              <label className="mb-1 block text-xs font-medium text-slate-500">Currency</label>
              <input
                required
                value={newFee.currency}
                onChange={(e) => setNewFee((v) => ({ ...v, currency: e.target.value.toUpperCase() }))}
                maxLength={3}
                placeholder="USD"
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm uppercase"
              />
            </div>
            <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
              <input
                type="checkbox"
                checked={newFee.isActive}
                onChange={(e) => setNewFee((v) => ({ ...v, isActive: e.target.checked }))}
                className="h-4 w-4"
              />
              Active
            </label>
          </div>
          <Button type="submit" className="px-3 py-2 text-sm">
            <Plus className="h-4 w-4" /> Add fee
          </Button>
        </form>
      </Card>

      {loading ? (
        <div className="flex justify-center py-12">
          <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
        </div>
      ) : (
        <div className="space-y-4">
          {fees.map((fee) => (
            <Card key={fee.id}>
              {editingId === fee.id ? (
                <div className="space-y-3">
                  <div className="flex flex-wrap gap-3">
                    <div className="min-w-[220px] flex-1">
                      <label className="mb-1 block text-xs font-medium text-slate-500">Key</label>
                      <input
                        value={draft.key ?? ''}
                        onChange={(e) => setDraft((d) => ({ ...d, key: e.target.value }))}
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
                      />
                    </div>
                    <div className="w-32">
                      <label className="mb-1 block text-xs font-medium text-slate-500">Amount</label>
                      <input
                        type="number"
                        step="0.01"
                        min="0"
                        value={draft.amount ?? 0}
                        onChange={(e) => setDraft((d) => ({ ...d, amount: Number(e.target.value) }))}
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
                      />
                    </div>
                    <div className="w-28">
                      <label className="mb-1 block text-xs font-medium text-slate-500">Currency</label>
                      <input
                        value={draft.currency ?? ''}
                        onChange={(e) => setDraft((d) => ({ ...d, currency: e.target.value.toUpperCase() }))}
                        maxLength={3}
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm uppercase"
                      />
                    </div>
                    <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
                      <input
                        type="checkbox"
                        checked={draft.isActive ?? true}
                        onChange={(e) => setDraft((d) => ({ ...d, isActive: e.target.checked }))}
                        className="h-4 w-4"
                      />
                      Active
                    </label>
                  </div>
                  <div className="flex gap-2">
                    <Button onClick={saveEdit} className="px-3 py-1.5 text-xs">
                      <Save className="h-3.5 w-3.5" /> Save
                    </Button>
                    <Button variant="secondary" onClick={() => setEditingId(null)} className="px-3 py-1.5 text-xs">
                      Cancel
                    </Button>
                  </div>
                </div>
              ) : (
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <p className="font-medium text-slate-800">{fee.key}</p>
                    <div className="mt-1 flex items-center gap-2">
                      <Badge tone={fee.isActive ? 'green' : 'slate'}>{fee.isActive ? 'Active' : 'Inactive'}</Badge>
                      <span className="text-sm text-slate-600">
                        {fee.currency} {fee.amount.toFixed(2)}
                      </span>
                    </div>
                  </div>
                  <div className="flex shrink-0 gap-2">
                    <Button variant="secondary" onClick={() => startEdit(fee)} className="px-3 py-1.5 text-xs">
                      Edit
                    </Button>
                    <Button variant="danger" onClick={() => remove(fee.id)} className="px-2 py-1.5 text-xs">
                      <Trash2 className="h-3.5 w-3.5" />
                    </Button>
                  </div>
                </div>
              )}
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
