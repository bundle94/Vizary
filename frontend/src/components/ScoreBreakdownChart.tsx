import { Bar, BarChart, Cell, ReferenceLine, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import type { ScoreBreakdownItemDto } from '../types/api';

const POSITIVE = '#2a78d6';
const NEGATIVE = '#e34948';

export function ScoreBreakdownChart({ breakdown }: { breakdown: ScoreBreakdownItemDto[] }) {
  const chartData = [...breakdown]
    .sort((a, b) => b.points - a.points)
    .map((item) => ({ ...item, fill: item.points >= 0 ? POSITIVE : NEGATIVE }));

  const chartHeight = Math.max(120, chartData.length * 40);

  return (
    <ResponsiveContainer width="100%" height={chartHeight}>
      <BarChart data={chartData} layout="vertical" margin={{ left: 8, right: 32, top: 4, bottom: 4 }}>
        <XAxis type="number" hide />
        <YAxis
          type="category"
          dataKey="label"
          width={220}
          tick={{ fontSize: 12, fill: '#52514e' }}
          axisLine={{ stroke: '#e1e0d9' }}
          tickLine={false}
        />
        <ReferenceLine x={0} stroke="#c3c2b7" />
        <Tooltip
          cursor={{ fill: 'rgba(0,0,0,0.03)' }}
          formatter={(value) => {
            const n = Number(value);
            return [`${n >= 0 ? '+' : ''}${n} pts`, 'Impact'];
          }}
        />
        <Bar
          dataKey="points"
          radius={4}
          barSize={20}
          label={{
            position: 'right',
            fontSize: 12,
            fill: '#52514e',
            formatter: (v: unknown) => {
              const n = Number(v);
              return `${n >= 0 ? '+' : ''}${n}`;
            },
          }}
        >
          {chartData.map((entry, index) => (
            <Cell key={index} fill={entry.fill} />
          ))}
        </Bar>
      </BarChart>
    </ResponsiveContainer>
  );
}
