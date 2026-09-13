import { NavLink, Outlet } from 'react-router-dom';
import {
  BarChart3,
  CalendarCheck,
  CalendarClock,
  CreditCard,
  Flag,
  Gavel,
  Globe2,
  LayoutDashboard,
  ListChecks,
  Menu as MenuIcon,
  MessageSquareQuote,
  Receipt,
  SlidersHorizontal,
  Users,
  Wallet,
} from 'lucide-react';

const links = [
  { to: '/admin', label: 'Dashboard', icon: LayoutDashboard, end: true },
  { to: '/admin/users', label: 'Users', icon: Users },
  { to: '/admin/scoring-factors', label: 'Scoring Factors', icon: Flag },
  { to: '/admin/countries', label: 'Countries', icon: Globe2 },
  { to: '/admin/questions', label: 'Questions', icon: ListChecks },
  { to: '/admin/rules', label: 'Rules', icon: Gavel },
  { to: '/admin/menu', label: 'Menu', icon: MenuIcon },
  { to: '/admin/thresholds', label: 'Thresholds', icon: SlidersHorizontal },
  { to: '/admin/testimonials', label: 'Testimonials', icon: MessageSquareQuote },
  { to: '/admin/fees', label: 'Fees', icon: Wallet },
  { to: '/admin/payment-gateways', label: 'Payment Gateways', icon: CreditCard },
  { to: '/admin/scheduling', label: 'Scheduling', icon: CalendarClock },
  { to: '/admin/payments', label: 'Payments', icon: Receipt },
  { to: '/admin/consultations', label: 'Consultations', icon: CalendarCheck },
  { to: '/admin/results', label: 'Results', icon: BarChart3 },
];

export function AdminLayout() {
  return (
    <div className="flex flex-col gap-6 md:flex-row">
      <aside className="shrink-0 md:w-56 md:self-start md:sticky md:top-20">
        <nav className="flex flex-row gap-1 overflow-x-auto md:flex-col md:max-h-[calc(100vh-6rem)] md:overflow-y-auto">
          {links.map(({ to, label, icon: Icon, end }) => (
            <NavLink
              key={to}
              to={to}
              end={end}
              className={({ isActive }) =>
                `flex items-center gap-2 whitespace-nowrap rounded-md px-3 py-2 text-sm font-medium ${
                  isActive ? 'bg-brand-600 text-white' : 'text-slate-600 hover:bg-slate-100'
                }`
              }
            >
              <Icon className="h-4 w-4" />
              {label}
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="min-w-0 flex-1">
        <Outlet />
      </div>
    </div>
  );
}
