export function outcomeTone(outcome: string): 'green' | 'amber' | 'red' {
  if (outcome === 'Eligible') return 'green';
  if (outcome === 'Conditional') return 'amber';
  return 'red';
}

export function outcomeColor(outcome: string): string {
  if (outcome === 'Eligible') return '#059669';
  if (outcome === 'Conditional') return '#d97706';
  return '#dc2626';
}
