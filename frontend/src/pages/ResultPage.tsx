import { Link, Navigate, useLocation } from 'react-router-dom';
import { CheckCircle2, AlertTriangle, XCircle, ArrowRight } from 'lucide-react';
import type { ConsultationResultDto } from '../types/api';
import { Button, Card } from '../components/ui';
import { ScoreBreakdownChart } from '../components/ScoreBreakdownChart';
import { useAuth } from '../context/AuthContext';

const STATUS = {
  Eligible: { color: '#0ca30c', bg: 'bg-emerald-50', ring: 'ring-emerald-200', Icon: CheckCircle2 },
  Conditional: { color: '#fab219', bg: 'bg-amber-50', ring: 'ring-amber-200', Icon: AlertTriangle },
  NotEligible: { color: '#d03b3b', bg: 'bg-red-50', ring: 'ring-red-200', Icon: XCircle },
} as const;

const POSITIVE = '#2a78d6';
const NEGATIVE = '#e34948';

export function ResultPage() {
  const location = useLocation();
  const { isAuthenticated } = useAuth();
  const result = (location.state as { result?: ConsultationResultDto } | null)?.result;

  if (!result) {
    return <Navigate to="/consultation" replace />;
  }

  const status = STATUS[result.outcome] ?? STATUS.NotEligible;
  const StatusIcon = status.Icon;

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <Card className={`text-center ${status.bg} ring-1 ${status.ring}`}>
        <StatusIcon className="mx-auto h-10 w-10" style={{ color: status.color }} />
        <p className="mt-3 text-sm font-medium uppercase tracking-wide text-slate-500">Your eligibility score</p>
        <p className="mt-1 text-6xl font-bold text-slate-900">{result.totalScore}</p>
        <p className="text-sm text-slate-400">out of 100</p>

        <div className="mx-auto mt-4 h-2.5 w-full max-w-sm overflow-hidden rounded-full bg-slate-200">
          <div
            className="h-full rounded-full transition-all"
            style={{ width: `${Math.min(100, Math.max(0, result.totalScore))}%`, backgroundColor: status.color }}
          />
        </div>

        <p className="mt-4 text-lg font-semibold" style={{ color: status.color }}>
          {result.outcomeLabel}
        </p>

        {!result.persisted && (
          <p className="mt-2 text-xs text-slate-500">
            This result was not saved.{' '}
            {isAuthenticated ? 'Retake the consultation to save one to your account.' : (
              <Link to="/register" className="font-medium text-brand-600 hover:underline">
                Create an account
              </Link>
            )}{' '}
            {!isAuthenticated && 'to save your results next time.'}
          </p>
        )}
      </Card>

      <Card>
        <h2 className="mb-1 text-sm font-semibold text-slate-800">Score breakdown</h2>
        <p className="mb-4 text-xs text-slate-500">
          How each factor contributed to your score. <span style={{ color: POSITIVE }}>Blue</span> helps,{' '}
          <span style={{ color: NEGATIVE }}>red</span> hurts.
        </p>
        <ScoreBreakdownChart breakdown={result.breakdown} />
      </Card>

      <div className="flex justify-center gap-3">
        <Link to="/consultation">
          <Button variant="secondary">Retake consultation</Button>
        </Link>
        {isAuthenticated && (
          <Link to="/my-results">
            <Button>
              View my history <ArrowRight className="h-4 w-4" />
            </Button>
          </Link>
        )}
      </div>
    </div>
  );
}
