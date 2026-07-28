import { useEffect, useState, type FormEvent } from 'react';
import { Loader2, Plus, Save, Trash2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { TestimonialDto } from '../../types/api';
import { Badge, Button, Card, ErrorAlert, PageHeader } from '../../components/ui';

const emptyForm = { authorName: '', message: '', displayOrder: 1, isActive: true };

export function AdminTestimonialsPage() {
  const [testimonials, setTestimonials] = useState<TestimonialDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [draft, setDraft] = useState<Partial<TestimonialDto>>({});
  const [newTestimonial, setNewTestimonial] = useState(emptyForm);

  const load = () => {
    apiClient
      .get<TestimonialDto[]>('/api/admin/testimonials')
      .then((res) => setTestimonials(res.data.sort((a, b) => a.displayOrder - b.displayOrder)))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await apiClient.post('/api/admin/testimonials', newTestimonial);
      setNewTestimonial(emptyForm);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not add testimonial.'));
    }
  };

  const startEdit = (testimonial: TestimonialDto) => {
    setEditingId(testimonial.id);
    setDraft(testimonial);
  };

  const saveEdit = async () => {
    if (!editingId) return;
    setError(null);
    try {
      await apiClient.put(`/api/admin/testimonials/${editingId}`, {
        authorName: draft.authorName,
        message: draft.message,
        displayOrder: draft.displayOrder,
        isActive: draft.isActive,
      });
      setEditingId(null);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not update testimonial.'));
    }
  };

  const remove = async (id: string) => {
    setError(null);
    try {
      await apiClient.delete(`/api/admin/testimonials/${id}`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not delete testimonial.'));
    }
  };

  return (
    <div>
      <PageHeader title="Testimonials" description="Shown on the landing page — up to 3 at a time, with a carousel once there are more than 3." />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card className="mb-6">
        <form onSubmit={handleCreate} className="space-y-3">
          <div className="flex flex-wrap gap-3">
            <div className="min-w-[200px] flex-1">
              <label className="mb-1 block text-xs font-medium text-slate-500">Author name</label>
              <input
                required
                value={newTestimonial.authorName}
                onChange={(e) => setNewTestimonial((v) => ({ ...v, authorName: e.target.value }))}
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div className="w-24">
              <label className="mb-1 block text-xs font-medium text-slate-500">Order</label>
              <input
                type="number"
                value={newTestimonial.displayOrder}
                onChange={(e) => setNewTestimonial((v) => ({ ...v, displayOrder: Number(e.target.value) }))}
                className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <label className="flex items-center gap-2 pb-2 text-sm text-slate-600">
              <input
                type="checkbox"
                checked={newTestimonial.isActive}
                onChange={(e) => setNewTestimonial((v) => ({ ...v, isActive: e.target.checked }))}
                className="h-4 w-4"
              />
              Active
            </label>
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-slate-500">What they said</label>
            <textarea
              required
              rows={2}
              value={newTestimonial.message}
              onChange={(e) => setNewTestimonial((v) => ({ ...v, message: e.target.value }))}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <Button type="submit" className="px-3 py-2 text-sm">
            <Plus className="h-4 w-4" /> Add testimonial
          </Button>
        </form>
      </Card>

      {loading ? (
        <div className="flex justify-center py-12">
          <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
        </div>
      ) : (
        <div className="space-y-4">
          {testimonials.map((testimonial) => (
            <Card key={testimonial.id}>
              {editingId === testimonial.id ? (
                <div className="space-y-3">
                  <div className="flex flex-wrap gap-3">
                    <div className="min-w-[200px] flex-1">
                      <label className="mb-1 block text-xs font-medium text-slate-500">Author name</label>
                      <input
                        value={draft.authorName ?? ''}
                        onChange={(e) => setDraft((d) => ({ ...d, authorName: e.target.value }))}
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
                      />
                    </div>
                    <div className="w-24">
                      <label className="mb-1 block text-xs font-medium text-slate-500">Order</label>
                      <input
                        type="number"
                        value={draft.displayOrder}
                        onChange={(e) => setDraft((d) => ({ ...d, displayOrder: Number(e.target.value) }))}
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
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
                  <div>
                    <label className="mb-1 block text-xs font-medium text-slate-500">What they said</label>
                    <textarea
                      rows={2}
                      value={draft.message ?? ''}
                      onChange={(e) => setDraft((d) => ({ ...d, message: e.target.value }))}
                      className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm"
                    />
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
                <div>
                  <div className="flex items-start justify-between gap-3">
                    <div>
                      <p className="font-medium text-slate-800">{testimonial.authorName}</p>
                      <div className="mt-1 flex items-center gap-2">
                        <Badge tone={testimonial.isActive ? 'green' : 'slate'}>{testimonial.isActive ? 'Active' : 'Inactive'}</Badge>
                        <span className="text-xs text-slate-400">order {testimonial.displayOrder}</span>
                      </div>
                    </div>
                    <div className="flex shrink-0 gap-2">
                      <Button variant="secondary" onClick={() => startEdit(testimonial)} className="px-3 py-1.5 text-xs">
                        Edit
                      </Button>
                      <Button variant="danger" onClick={() => remove(testimonial.id)} className="px-2 py-1.5 text-xs">
                        <Trash2 className="h-3.5 w-3.5" />
                      </Button>
                    </div>
                  </div>
                  <p className="mt-3 text-sm italic text-slate-600">"{testimonial.message}"</p>
                </div>
              )}
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
