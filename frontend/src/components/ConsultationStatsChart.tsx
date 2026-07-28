import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import type { ConsultationStatsBucketDto } from '../types/api';

const SAVED_COLOR = '#2a78d6';
const GUEST_COLOR = '#eb6834';

export function ConsultationStatsChart({ buckets }: { buckets: ConsultationStatsBucketDto[] }) {
  const data = buckets.map((b) => ({
    label: b.label,
    Saved: b.savedCount,
    Guest: b.guestCount,
  }));

  return (
    <ResponsiveContainer width="100%" height={280}>
      <BarChart data={data} barCategoryGap="24%" barGap={2} margin={{ top: 4, right: 8, left: 0, bottom: 0 }}>
        <CartesianGrid vertical={false} stroke="#e1e0d9" />
        <XAxis dataKey="label" tick={{ fontSize: 12, fill: '#52514e' }} axisLine={{ stroke: '#c3c2b7' }} tickLine={false} />
        <YAxis allowDecimals={false} tick={{ fontSize: 12, fill: '#898781' }} axisLine={false} tickLine={false} width={28} />
        <Tooltip cursor={{ fill: 'rgba(0,0,0,0.03)' }} />
        <Legend wrapperStyle={{ fontSize: 12, color: '#52514e' }} iconType="circle" iconSize={8} />
        <Bar dataKey="Saved" name="Saved consultations" fill={SAVED_COLOR} radius={[4, 4, 0, 0]} maxBarSize={24} />
        <Bar dataKey="Guest" name="Guest / unsaved consultations" fill={GUEST_COLOR} radius={[4, 4, 0, 0]} maxBarSize={24} />
      </BarChart>
    </ResponsiveContainer>
  );
}
