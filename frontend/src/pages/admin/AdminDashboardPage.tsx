import { useEffect, useState } from 'react';
import { AlertTriangle, CheckCircle2, Users as UsersIcon, BarChart3 } from 'lucide-react';
import { apiClient } from '../../lib/apiClient';
import type {
  AdminConsultationSummaryDto,
  ConsultationStatsDto,
  ConsultationStatsGranularity,
  CountryTravelCountDto,
  GuestConsultationCountDto,
  PaymentTotalDto,
  QuestionScoreSummaryDto,
  TopCountriesDto,
  UserAdminDto,
} from '../../types/api';
import { Card, PageHeader } from '../../components/ui';
import { ConsultationStatsChart } from '../../components/ConsultationStatsChart';

const GRANULARITY_OPTIONS: { value: ConsultationStatsGranularity; label: string }[] = [
  { value: 'Month', label: 'Months' },
  { value: 'Day', label: 'Days' },
  { value: 'Last7Days', label: 'Last 7 days' },
  { value: 'Year', label: 'Year' },
];

// NGN plus the currencies Stripe is routed to for — the only ones the platform's payment
// gateways currently ever charge in.
const CURRENCY_OPTIONS = ['NGN', 'USD', 'EUR', 'GBP'];

function formatCurrency(amount: number, currency: string): string {
  try {
    return new Intl.NumberFormat(undefined, { style: 'currency', currency }).format(amount);
  } catch {
    return `${amount.toFixed(2)} ${currency}`;
  }
}

function chartTitle(granularity: ConsultationStatsGranularity): string {
  const now = new Date();
  switch (granularity) {
    case 'Day':
      return `Consultations by day — ${now.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })}`;
    case 'Last7Days':
      return 'Consultations — last 7 days';
    case 'Year':
      return 'Consultations by year';
    default:
      return `Consultations by month — ${now.getFullYear()}`;
  }
}

function ToggleSwitch({ checked, onChange, offLabel, onLabel }: { checked: boolean; onChange: (v: boolean) => void; offLabel: string; onLabel: string }) {
  return (
    <div className="flex items-center gap-2 text-xs">
      <span className={checked ? 'text-slate-400' : 'font-semibold text-slate-800'}>{offLabel}</span>
      <button
        type="button"
        role="switch"
        aria-checked={checked}
        onClick={() => onChange(!checked)}
        className={`relative h-5 w-9 shrink-0 rounded-full transition-colors ${checked ? 'bg-brand-600' : 'bg-slate-300'}`}
      >
        <span
          className={`absolute top-0.5 h-4 w-4 rounded-full bg-white shadow transition-transform ${checked ? 'translate-x-4' : 'translate-x-0.5'}`}
        />
      </button>
      <span className={checked ? 'font-semibold text-slate-800' : 'text-slate-400'}>{onLabel}</span>
    </div>
  );
}

function TopCountriesList({ items }: { items: CountryTravelCountDto[] }) {
  if (items.length === 0) {
    return <p className="py-6 text-center text-sm text-slate-400">No consultations yet.</p>;
  }

  const maxCount = Math.max(...items.map((i) => i.count));

  return (
    <ol className="space-y-2">
      {items.map((item, index) => (
        <li key={item.countryName} className="flex items-center gap-3">
          <span className="w-4 shrink-0 text-xs font-semibold text-slate-400">{index + 1}</span>
          <div className="min-w-0 flex-1">
            <div className="flex items-center justify-between gap-2">
              <span className="truncate text-sm text-slate-700">{item.countryName}</span>
              <span className="shrink-0 text-sm font-semibold text-slate-800">{item.count}</span>
            </div>
            <div className="mt-1 h-1.5 overflow-hidden rounded-full bg-slate-100">
              <div className="h-full rounded-full bg-brand-500" style={{ width: `${(item.count / maxCount) * 100}%` }} />
            </div>
          </div>
        </li>
      ))}
    </ol>
  );
}

export function AdminDashboardPage() {
  const [users, setUsers] = useState<UserAdminDto[]>([]);
  const [results, setResults] = useState<AdminConsultationSummaryDto[]>([]);
  const [scoreSummary, setScoreSummary] = useState<QuestionScoreSummaryDto | null>(null);
  const [stats, setStats] = useState<ConsultationStatsDto | null>(null);
  const [granularity, setGranularity] = useState<ConsultationStatsGranularity>('Month');
  const [loadingStats, setLoadingStats] = useState(true);
  const [topCountries, setTopCountries] = useState<TopCountriesDto | null>(null);
  const [showOrigin, setShowOrigin] = useState(false);
  const [guestCount, setGuestCount] = useState<number | null>(null);
  const [paymentTotals, setPaymentTotals] = useState<PaymentTotalDto[]>([]);
  const [totalsCurrency, setTotalsCurrency] = useState('NGN');

  useEffect(() => {
    apiClient.get<UserAdminDto[]>('/api/admin/users').then((res) => setUsers(res.data));
    apiClient.get<AdminConsultationSummaryDto[]>('/api/admin/results').then((res) => setResults(res.data));
    apiClient.get<QuestionScoreSummaryDto>('/api/admin/questions/score-summary').then((res) => setScoreSummary(res.data));
    apiClient.get<TopCountriesDto>('/api/admin/results/top-countries').then((res) => setTopCountries(res.data));
    apiClient.get<GuestConsultationCountDto>('/api/admin/results/guest-count').then((res) => setGuestCount(res.data.count));
    apiClient.get<PaymentTotalDto[]>('/api/admin/payments/totals').then((res) => setPaymentTotals(res.data));
  }, []);

  useEffect(() => {
    setLoadingStats(true);
    apiClient
      .get<ConsultationStatsDto>('/api/admin/results/stats', { params: { granularity } })
      .then((res) => setStats(res.data))
      .finally(() => setLoadingStats(false));
  }, [granularity]);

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
          <div className="mt-3 grid grid-cols-2 gap-3 pt-3">
            <div>
              <p className="text-xs font-semibold text-slate-700">{guestCount ?? '—'} Unsaved (guest)</p>
              {/*<p className="text-xs text-slate-500">Unsaved (guest)</p>*/}
            </div>
            <div>
              <p className="text-xs font-semibold text-slate-700">{guestCount === null ? '—' : results.length + guestCount} Combined total</p>
              {/*<p className="text-xs text-slate-500">Combined total</p>*/}
            </div>
          </div>
        </Card>
        <Card>
          <div className="flex items-center gap-3">
            {scoreSummary?.generalIsBalanced ? (
              <CheckCircle2 className="h-8 w-8 text-emerald-600" />
            ) : (
              <AlertTriangle className="h-8 w-8 text-amber-600" />
            )}
            <div>
              <p className="text-2xl font-bold text-slate-900">{scoreSummary?.generalMaxScore ?? '—'} / 100</p>
              <p className="text-xs text-slate-500">
                {scoreSummary?.generalIsBalanced ? 'General question scoring is balanced' : 'General question scoring is out of balance'}
              </p>
            </div>
          </div>
        </Card>
      </div>

      <Card className="mt-4">
        <div className="mb-1 flex items-start justify-between gap-3">
          <p className="text-sm font-semibold text-slate-800">{chartTitle(granularity)}</p>
          <select
            value={granularity}
            onChange={(e) => setGranularity(e.target.value as ConsultationStatsGranularity)}
            className="shrink-0 rounded-md border border-slate-300 px-2 py-1 text-xs focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
          >
            {GRANULARITY_OPTIONS.map((o) => (
              <option key={o.value} value={o.value}>
                {o.label}
              </option>
            ))}
          </select>
        </div>
        <p className="mb-4 text-xs text-slate-500">Saved consultations come from registered members; guest consultations are scored but never saved.</p>
        {stats && !loadingStats ? (
          <ConsultationStatsChart buckets={stats.buckets} />
        ) : (
          <div className="flex h-[280px] items-center justify-center text-sm text-slate-400">Loading…</div>
        )}
      </Card>

      <div className="mt-4 grid gap-4 sm:grid-cols-2">
        <Card>
          <div className="mb-1 flex items-center justify-between gap-3">
            <div className="flex items-center gap-2">
              {/*showOrigin ? <Plane className="h-4 w-4 text-brand-600" /> : <MapPin className="h-4 w-4 text-brand-600" />*/}
              <p className="text-sm font-semibold text-slate-800">Top 5 {showOrigin ? 'origin' : 'destination'} countries</p>
            </div>
            <ToggleSwitch checked={showOrigin} onChange={setShowOrigin} offLabel="Destination" onLabel="Origin" />
          </div>
          <p className="mb-4 text-xs text-slate-500">
            {showOrigin
              ? 'Most applicants are from these countries, saved and guest consultations combined.'
              : 'Most applied-to countries, saved and guest consultations combined.'}
          </p>
          {topCountries ? (
            <TopCountriesList items={showOrigin ? topCountries.topOrigins : topCountries.topDestinations} />
          ) : (
            <div className="flex h-24 items-center justify-center text-sm text-slate-400">Loading…</div>
          )}
        </Card>

        <Card>
          <div className="mb-1 flex items-center justify-between gap-3">
            <p className="text-sm font-semibold text-slate-800">Total amount made</p>
            <select
              value={totalsCurrency}
              onChange={(e) => setTotalsCurrency(e.target.value)}
              className="shrink-0 rounded-md border border-slate-300 px-2 py-1 text-xs focus:border-brand-500 focus:outline-none focus:ring-1 focus:ring-brand-500"
            >
              {CURRENCY_OPTIONS.map((currency) => (
                <option key={currency} value={currency}>
                  {currency}
                </option>
              ))}
            </select>
          </div>
          <p className="mb-4 text-xs text-slate-500">Total of all successful payments received in the selected currency.</p>
          <div className="flex h-24 items-center">
            <p className="text-3xl font-bold text-slate-900">
              {formatCurrency(paymentTotals.find((t) => t.currency === totalsCurrency)?.totalAmount ?? 0, totalsCurrency)}
            </p>
          </div>
        </Card>
      </div>
    </div>
  );
}
