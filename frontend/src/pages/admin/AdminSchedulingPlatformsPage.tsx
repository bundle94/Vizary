import { useEffect, useState } from 'react';
import { Loader2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { SchedulingPlatformDto } from '../../types/api';
import { Card, ErrorAlert, PageHeader } from '../../components/ui';

export function AdminSchedulingPlatformsPage() {
  const [platforms, setPlatforms] = useState<SchedulingPlatformDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    apiClient
      .get<SchedulingPlatformDto[]>('/api/admin/scheduling-platforms')
      .then((res) => setPlatforms(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const activate = async (id: string) => {
    setError(null);
    try {
      await apiClient.put(`/api/admin/scheduling-platforms/${id}/activate`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not switch scheduling platform.'));
    }
  };

  return (
    <div>
      <PageHeader
        title="Scheduling"
        description="Which scheduling platform is used for booking a one-on-one consultation. Only one can be active at a time."
      />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card>
        {loading ? (
          <div className="flex justify-center py-8">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : platforms.length === 0 ? (
          <p className="py-6 text-center text-sm text-slate-400">No scheduling platforms are registered.</p>
        ) : (
          <div className="space-y-1">
            {platforms.map((platform) => (
              <label
                key={platform.id}
                className="flex cursor-pointer items-center gap-3 rounded-md px-3 py-2.5 text-sm hover:bg-slate-50"
              >
                <input
                  type="radio"
                  name="scheduling-platform"
                  checked={platform.isActive}
                  onChange={() => activate(platform.id)}
                  className="h-4 w-4 text-brand-600"
                />
                <span className="font-medium text-slate-800">{platform.name}</span>
              </label>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
}
