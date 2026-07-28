import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ArrowLeft, Loader2 } from 'lucide-react';
import { apiClient } from '../lib/apiClient';
import type { ConsultationHistoryDetailDto } from '../types/api';
import { Badge, Card, PageHeader } from '../components/ui';
import { ScoreBreakdownChart } from '../components/ScoreBreakdownChart';
import { outcomeTone } from '../lib/outcome';

export function MyResultDetailPage() {
  const { sessionId } = useParams<{ sessionId: string }>();
  const [detail, setDetail] = useState<ConsultationHistoryDetailDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    apiClient
      .get<ConsultationHistoryDetailDto>(`/api/consultation/my-history/${sessionId}`)
      .then((res) => setDetail(res.data))
      .finally(() => setLoading(false));
  }, [sessionId]);

  if (loading) {
    return (
      <div className="flex justify-center py-20">
        <Loader2 className="h-8 w-8 animate-spin text-brand-600" />
      </div>
    );
  }

  if (!detail) {
    return <p className="text-center text-sm text-slate-500">Result not found.</p>;
  }

  return (
    <div className="mx-auto max-w-2xl">
      <Link to="/my-results" className="mb-4 inline-flex items-center gap-1 text-sm text-slate-500 hover:text-slate-700">
        <ArrowLeft className="h-4 w-4" /> Back to history
      </Link>

      <PageHeader
        title={`${detail.originCountryName} → ${detail.destinationCountryName}`}
        description={new Date(detail.completedAt).toLocaleString()}
      />

      <Card className="mb-6 text-center">
        <p className="text-5xl font-bold text-slate-900">{detail.totalScore}</p>
        <p className="text-sm text-slate-400">out of 100</p>
        <div className="mt-3">
          <Badge tone={outcomeTone(detail.outcome)}>{detail.outcome}</Badge>
        </div>
      </Card>

      <Card>
        <h2 className="mb-4 text-sm font-semibold text-slate-800">Score breakdown</h2>
        <ScoreBreakdownChart breakdown={detail.breakdown} />
      </Card>
    </div>
  );
}
