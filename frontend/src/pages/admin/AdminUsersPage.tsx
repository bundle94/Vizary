import { useEffect, useState } from 'react';
import { Loader2 } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { UserAdminDto } from '../../types/api';
import { Badge, Button, Card, PageHeader } from '../../components/ui';

export function AdminUsersPage() {
  const [users, setUsers] = useState<UserAdminDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);

  const load = () => {
    apiClient
      .get<UserAdminDto[]>('/api/admin/users')
      .then((res) => setUsers(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const toggleActive = async (user: UserAdminDto) => {
    setBusyId(user.id);
    try {
      await apiClient.patch(`/api/admin/users/${user.id}/${user.isActive ? 'deactivate' : 'activate'}`);
      setUsers((prev) => prev.map((u) => (u.id === user.id ? { ...u, isActive: !u.isActive } : u)));
    } finally {
      setBusyId(null);
    }
  };

  return (
    <div>
      <PageHeader title="Users" description="View registered members and control account access." />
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
                <th className="px-4 py-3">Email</th>
                <th className="px-4 py-3">Role</th>
                <th className="px-4 py-3">Status</th>
                <th className="px-4 py-3">Joined</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.id} className="border-b border-slate-100 last:border-0">
                  <td className="px-4 py-3 font-medium text-slate-800">{user.fullName}</td>
                  <td className="px-4 py-3 text-slate-500">{user.email}</td>
                  <td className="px-4 py-3">
                    <Badge>{user.role}</Badge>
                  </td>
                  <td className="px-4 py-3">
                    <Badge tone={user.isActive ? 'green' : 'red'}>{user.isActive ? 'Active' : 'Deactivated'}</Badge>
                  </td>
                  <td className="px-4 py-3 text-slate-400">{new Date(user.createdAt).toLocaleDateString()}</td>
                  <td className="px-4 py-3 text-right">
                    <Button
                      variant={user.isActive ? 'danger' : 'secondary'}
                      disabled={busyId === user.id}
                      onClick={() => toggleActive(user)}
                      className="px-3 py-1.5 text-xs"
                    >
                      {user.isActive ? 'Deactivate' : 'Activate'}
                    </Button>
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
