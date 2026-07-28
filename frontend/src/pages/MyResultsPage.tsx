import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Loader2, ArrowRight } from 'lucide-react';
import { apiClient } from '../lib/apiClient';
import type { ConsultationHistoryItemDto } from '../types/api';
import { Badge, Card, PageHeader } from '../components/ui';
import { outcomeTone } from '../lib/outcome';

export function MyResultsPage() {
  const [items, setItems] = useState<ConsultationHistoryItemDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    apiClient
      .get<ConsultationHistoryItemDto[]>('/api/consultation/my-history')
      .then((res) => setItems(res.data))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="mx-auto max-w-3xl">
      <PageHeader title="My Consultation History" description="Every consultation you've completed while logged in." />

      {loading && (
        <div className="flex justify-center py-12">
          <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
        </div>
      )}

      {!loading && items.length === 0 && (
        <Card className="text-center text-sm text-slate-500">
          You haven't completed a consultation yet.{' '}
          <Link to="/consultation" className="font-medium text-brand-600 hover:underline">
            Start one now
          </Link>
          .
        </Card>
      )}

      <div className="space-y-3">
        {items.map((item) => (
          <Link key={item.sessionId} to={`/my-results/${item.sessionId}`}>
            <Card className="flex items-center justify-between hover:border-brand-300">
              <div>
                <p className="font-medium text-slate-800">
                  {item.originCountryName} <span className="text-slate-400">→</span> {item.destinationCountryName}
                </p>
                <p className="text-xs text-slate-400">{new Date(item.completedAt).toLocaleString()}</p>
              </div>
              <div className="flex items-center gap-4">
                <span className="text-lg font-semibold text-slate-800">{item.totalScore}/100</span>
                <Badge tone={outcomeTone(item.outcome)}>{item.outcome}</Badge>
                <ArrowRight className="h-4 w-4 text-slate-300" />
              </div>
            </Card>
          </Link>
        ))}
      </div>
    </div>
  );
}
