import { useEffect, useState, type FormEvent } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { CountryDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';

const RISK_OPTIONS = ['None', 'War', 'EconomicallyUnstable', 'Sanctioned'] as const;

function riskTone(risk: string): 'slate' | 'red' | 'amber' {
  if (risk === 'None') return 'slate';
  if (risk === 'War') return 'red';
  return 'amber';
}

export function AdminCountriesPage() {
  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [draft, setDraft] = useState<Partial<CountryDto>>({});
  const [newCountry, setNewCountry] = useState({ name: '', isoCode: '', riskCategory: 'None' as CountryDto['riskCategory'] });

  const load = () => {
    apiClient
      .get<CountryDto[]>('/api/admin/countries')
      .then((res) => setCountries(res.data.sort((a, b) => a.name.localeCompare(b.name))))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await apiClient.post('/api/admin/countries', newCountry);
      setNewCountry({ name: '', isoCode: '', riskCategory: 'None' });
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not add country.'));
    }
  };

  const startEdit = (country: CountryDto) => {
    setEditingId(country.id);
    setDraft(country);
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setError(null);
    try {
      await apiClient.put(`/api/admin/countries/${editingId}`, {
        name: draft.name,
        isoCode: draft.isoCode,
        riskCategory: draft.riskCategory,
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not update country.'));
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/countries/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete country.'));
    }
  };

  return (
    <div>
      <PageHeader title="Countries" description="Manage the country list and flag high-risk countries used in scoring." />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card className="mb-6">
        <form onSubmit={handleCreate} className="flex flex-wrap items-end gap-3">
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Name</label>
            <input
              required
              value={newCountry.name}
              onChange={(e) => setNewCountry((v) => ({ ...v, name: e.target.value }))}
              className="rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">ISO Code</label>
            <input
              required
              maxLength={3}
              value={newCountry.isoCode}
              onChange={(e) => setNewCountry((v) => ({ ...v, isoCode: e.target.value.toUpperCase() }))}
              className="w-24 rounded-md border border-slate-300 px-3 py-2 text-sm uppercase"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Risk category</label>
            <select
              value={newCountry.riskCategory}
              onChange={(e) => setNewCountry((v) => ({ ...v, riskCategory: e.target.value as CountryDto['riskCategory'] }))}
              className="rounded-md border border-slate-300 px-3 py-2 text-sm"
            >
              {RISK_OPTIONS.map((r) => (
                <option key={r} value={r}>
                  {r}
                </option>
              ))}
            </select>
          </div>
          <Button type="submit" className="px-3 py-2 text-sm">
            <Plus className="h-4 w-4" /> Add country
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
                <th className="px-4 py-3">Name</th>
                <th className="px-4 py-3">ISO</th>
                <th className="px-4 py-3">Risk category</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {countries.map((country) => (
                <tr key={country.id} className="border-b border-slate-100 last:border-0">
                  {editingId === country.id ? (
                    <>
                      <td className="px-4 py-2">
                        <input
                          value={draft.name ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, name: e.target.value }))}
                          className="w-full rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <input
                          value={draft.isoCode ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, isoCode: e.target.value.toUpperCase() }))}
                          className="w-16 rounded-md border border-slate-300 px-2 py-1 text-sm uppercase"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <select
                          value={draft.riskCategory}
                          onChange={(e) => setDraft((d) => ({ ...d, riskCategory: e.target.value as CountryDto['riskCategory'] }))}
                          className="rounded-md border border-slate-300 px-2 py-1 text-sm"
                        >
                          {RISK_OPTIONS.map((r) => (
                            <option key={r} value={r}>
                              {r}
                            </option>
                          ))}
                        </select>
                      </td>
                      <td className="px-4 py-2 text-right">
                        <Button onClick={saveEdit} className="px-3 py-1.5 text-xs">
                          <Save className="h-3.5 w-3.5" /> Save
                        </Button>
                      </td>
                    </>
                  ) : (
                    <>
                      <td className="px-4 py-3 font-medium text-slate-800">{country.name}</td>
                      <td className="px-4 py-3 text-slate-500">{country.isoCode}</td>
                      <td className="px-4 py-3">
                        <Badge tone={riskTone(country.riskCategory)}>{country.riskCategory}</Badge>
                      </td>
                      <td className="px-4 py-3 text-right">
                        <div className="flex justify-end gap-2">
                          <Button variant="secondary" onClick={() => startEdit(country)} className="px-3 py-1.5 text-xs">
                            Edit
                          </Button>
                          <Button variant="danger" onClick={() => remove(country.id)} className="px-2 py-1.5 text-xs">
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
