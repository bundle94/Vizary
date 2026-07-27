import { HelpCircle, type LucideIcon, type LucideProps } from 'lucide-react';
import * as icons from 'lucide-react';

export function DynamicIcon({ name, ...props }: { name: string } & LucideProps) {
  const Icon = (icons as unknown as Record<string, LucideIcon>)[name] ?? HelpCircle;
  return <Icon {...props} />;
}
