import { useEffect, useState } from 'react';
import { AlertTriangle, CheckCircle2, Users as UsersIcon, BarChart3 } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type { AdminConsultationSummaryDto, QuestionScoreSummaryDto, UserAdminDto } from '../../types/api';
import { Card, PageHeader } from '../../components/ui';

export function AdminDashboardPage() {
  const [users, setUsers] = useState<UserAdminDto[]>([]);
  const [results, setResults] = useState<AdminConsultationSummaryDto[]>([]);
  const [scoreSummary, setScoreSummary] = useState<QuestionScoreSummaryDto | null>(null);

  useEffect(() => {
    apiClient.get<UserAdminDto[]>('/api/admin/users').then((res) => setUsers(res.data));
    apiClient.get<AdminConsultationSummaryDto[]>('/api/admin/results').then((res) => setResults(res.data));
    apiClient.get<QuestionScoreSummaryDto>('/api/admin/questions/score-summary').then((res) => setScoreSummary(res.data));
  }, []);

  return (
    <div>
      <PageHeader title="Admin Dashboard" description="Platform overview and quick health checks." />

      <div className="grid gap-4 sm:grid-cols-3">
        <Card>
          <div className="flex items-center gap-3">
            <UsersIcon className="h-8 w-8 text-brand-600" />
            <div>
              <p className="text-2xl font-bold text-slate-900">{users.length}</p>
              <p className="text-xs text-slate-500">Registered users</p>
            </div>
          </div>
        </Card>
        <Card>
          <div className="flex items-center gap-3">
            <BarChart3 className="h-8 w-8 text-brand-600" />
            <div>
              <p className="text-2xl font-bold text-slate-900">{results.length}</p>
              <p className="text-xs text-slate-500">Saved consultations</p>
            </div>
          </div>
        </Card>
        <Card>
          <div className="flex items-center gap-3">
            {scoreSummary?.isBalanced ? (
              <CheckCircle2 className="h-8 w-8 text-emerald-600" />
            ) : (
              <AlertTriangle className="h-8 w-8 text-amber-600" />
            )}
            <div>
              <p className="text-2xl font-bold text-slate-900">{scoreSummary?.totalMaxScore ?? '—'} / 100</p>
              <p className="text-xs text-slate-500">
                {scoreSummary?.isBalanced ? 'Question scoring is balanced' : 'Question scoring is out of balance'}
              </p>
            </div>
          </div>
        </Card>
      </div>
    </div>
  );
}
