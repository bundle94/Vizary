import { useEffect, useState, type FormEvent } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { MenuItemDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';
import { DynamicIcon } from '../../components/DynamicIcon';

const ROLES = ['Guest', 'Member', 'Admin'] as const;

function toggleRole(current: string, role: string): string {
  const roles = new Set(current.split(',').map((r) => r.trim()).filter(Boolean));
  if (roles.has(role)) roles.delete(role);
  else roles.add(role);
  return Array.from(roles).join(',') || 'Guest';
}

function RoleCheckboxes({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  return (
    <div className="flex gap-3">
      {ROLES.map((role) => (
        <label key={role} className="flex items-center gap-1 text-xs text-slate-600">
          <input type="checkbox" checked={value.includes(role)} onChange={() => onChange(toggleRole(value, role))} className="h-3.5 w-3.5" />
          {role}
        </label>
      ))}
    </div>
  );
}

const emptyForm = { label: '', path: '', icon: 'Circle', displayOrder: 1, isActive: true, visibleToRoles: 'Guest,Member,Admin' };

export function AdminMenuPage() {
  const [items, setItems] = useState<MenuItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [draft, setDraft] = useState<Partial<MenuItemDto>>({});
  const [newItem, setNewItem] = useState(emptyForm);

  const load = () => {
    apiClient
      .get<MenuItemDto[]>('/api/admin/menu-items')
      .then((res) => setItems(res.data.sort((a, b) => a.displayOrder - b.displayOrder)))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await apiClient.post('/api/admin/menu-items', newItem);
      setNewItem(emptyForm);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not add menu item.'));
    }
  };

  const startEdit = (item: MenuItemDto) => {
    setEditingId(item.id);
    setDraft(item);
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setError(null);
    try {
      await apiClient.put(`/api/admin/menu-items/${editingId}`, {
        label: draft.label,
        path: draft.path,
        icon: draft.icon,
        displayOrder: draft.displayOrder,
        isActive: draft.isActive,
        visibleToRoles: draft.visibleToRoles,
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not update menu item.'));
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/menu-items/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete menu item.'));
    }
  };

  return (
    <div>
      <PageHeader title="Navigation Menu" description="Control what appears in the site nav and who sees it. Icon names come from lucide-react." />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card className="mb-6">
        <form onSubmit={handleCreate} className="flex flex-wrap items-end gap-3">
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Label</label>
            <input
              required
              value={newItem.label}
              onChange={(e) => setNewItem((v) => ({ ...v, label: e.target.value }))}
              className="rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Path</label>
            <input
              required
              value={newItem.path}
              onChange={(e) => setNewItem((v) => ({ ...v, path: e.target.value }))}
              className="rounded-md border border-slate-300 px-3 py-2 text-sm"
              placeholder="/consultation"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Icon</label>
            <div className="flex items-center gap-2">
              <input
                value={newItem.icon}
                onChange={(e) => setNewItem((v) => ({ ...v, icon: e.target.value }))}
                className="w-32 rounded-md border border-slate-300 px-3 py-2 text-sm"
                placeholder="Home"
              />
              <DynamicIcon name={newItem.icon} className="h-4 w-4 text-slate-500" />
            </div>
          </div>
          <div className="w-20">
            <label className="mb-1 block text-xs font-medium text-slate-500">Order</label>
            <input
              type="number"
              value={newItem.displayOrder}
              onChange={(e) => setNewItem((v) => ({ ...v, displayOrder: Number(e.target.value) }))}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">Visible to</label>
            <RoleCheckboxes value={newItem.visibleToRoles} onChange={(v) => setNewItem((prev) => ({ ...prev, visibleToRoles: v }))} />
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
                <th className="px-4 py-3">Order</th>
                <th className="px-4 py-3">Icon</th>
                <th className="px-4 py-3">Label</th>
                <th className="px-4 py-3">Path</th>
                <th className="px-4 py-3">Visible to</th>
                <th className="px-4 py-3">Active</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {items.map((item) => (
                <tr key={item.id} className="border-b border-slate-100 last:border-0">
                  {editingId === item.id ? (
                    <>
                      <td className="px-4 py-2">
                        <input
                          type="number"
                          value={draft.displayOrder}
                          onChange={(e) => setDraft((d) => ({ ...d, displayOrder: Number(e.target.value) }))}
                          className="w-16 rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <input
                          value={draft.icon ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, icon: e.target.value }))}
                          className="w-24 rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <input
                          value={draft.label ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, label: e.target.value }))}
                          className="w-full rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <input
                          value={draft.path ?? ''}
                          onChange={(e) => setDraft((d) => ({ ...d, path: e.target.value }))}
                          className="w-full rounded-md border border-slate-300 px-2 py-1 text-sm"
                        />
                      </td>
                      <td className="px-4 py-2">
                        <RoleCheckboxes value={draft.visibleToRoles ?? ''} onChange={(v) => setDraft((d) => ({ ...d, visibleToRoles: v }))} />
                      </td>
                      <td className="px-4 py-2">
                        <input
                          type="checkbox"
                          checked={draft.isActive ?? true}
                          onChange={(e) => setDraft((d) => ({ ...d, isActive: e.target.checked }))}
                          className="h-4 w-4"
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
                      <td className="px-4 py-3 text-slate-500">{item.displayOrder}</td>
                      <td className="px-4 py-3">
                        <DynamicIcon name={item.icon} className="h-4 w-4 text-slate-500" />
                      </td>
                      <td className="px-4 py-3 font-medium text-slate-800">{item.label}</td>
                      <td className="px-4 py-3 font-mono text-xs text-slate-500">{item.path}</td>
                      <td className="px-4 py-3 text-xs text-slate-500">{item.visibleToRoles}</td>
                      <td className="px-4 py-3">
                        <Badge tone={item.isActive ? 'green' : 'red'}>{item.isActive ? 'Active' : 'Hidden'}</Badge>
                      </td>
                      <td className="px-4 py-3 text-right">
                        <div className="flex justify-end gap-2">
                          <Button variant="secondary" onClick={() => startEdit(item)} className="px-3 py-1.5 text-xs">
                            Edit
                          </Button>
                          <Button variant="danger" onClick={() => remove(item.id)} className="px-2 py-1.5 text-xs">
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
