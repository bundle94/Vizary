import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { LogOut, Menu, Plane, X } from 'lucide-react';
import { apiClient } from '../lib/apiClient';
import { useAuth } from '../context/AuthContext';
import type { MenuItemDto } from '../types/api';
import { DynamicIcon } from './DynamicIcon';

export function NavBar() {
  const { user, isAuthenticated, logout } = useAuth();
  const navigate = useNavigate();
  const [items, setItems] = useState<MenuItemDto[]>([]);
  const [mobileOpen, setMobileOpen] = useState(false);

  useEffect(() => {
    apiClient
      .get<MenuItemDto[]>('/api/menu')
      .then((res) => setItems(res.data))
      .catch(() => setItems([]));
  }, [user]);

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <header className="sticky top-0 z-40 border-b border-slate-200 bg-white/90 backdrop-blur">
      <div className="mx-auto flex max-w-6xl items-center justify-between px-4 py-3">
        <Link to="/" className="flex items-center gap-2 text-lg font-semibold text-brand-700">
          {/*<Plane className="h-6 w-6 text-brand-600" />*/}
          Vizary Global
        </Link>

        <nav className="hidden items-center gap-1 md:flex">
          {items.map((item) => (
            <Link
              key={item.id}
              to={item.path}
              className="flex items-center gap-1.5 rounded-md px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-100 hover:text-slate-900"
            >
              <DynamicIcon name={item.icon} className="h-4 w-4" />
              {item.label}
            </Link>
          ))}
          {isAuthenticated && (
            <button
              onClick={handleLogout}
              className="flex items-center gap-1.5 rounded-md px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-100 hover:text-red-600"
            >
              <LogOut className="h-4 w-4" />
              Logout
            </button>
          )}
          {isAuthenticated && user && (
            <span className="ml-2 rounded-full bg-brand-50 px-3 py-1 text-xs font-medium text-brand-700">
              {user.fullName} · {user.role}
            </span>
          )}
        </nav>

        <button className="md:hidden" onClick={() => setMobileOpen((v) => !v)} aria-label="Toggle menu">
          {mobileOpen ? <X className="h-6 w-6" /> : <Menu className="h-6 w-6" />}
        </button>
      </div>

      {mobileOpen && (
        <nav className="flex flex-col gap-1 border-t border-slate-200 bg-white px-4 py-3 md:hidden">
          {items.map((item) => (
            <Link
              key={item.id}
              to={item.path}
              onClick={() => setMobileOpen(false)}
              className="flex items-center gap-2 rounded-md px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-100"
            >
              <DynamicIcon name={item.icon} className="h-4 w-4" />
              {item.label}
            </Link>
          ))}
          {isAuthenticated && (
            <button
              onClick={() => {
                setMobileOpen(false);
                handleLogout();
              }}
              className="flex items-center gap-2 rounded-md px-3 py-2 text-left text-sm font-medium text-red-600 hover:bg-red-50"
            >
              <LogOut className="h-4 w-4" />
              Logout
            </button>
          )}
        </nav>
      )}
    </header>
  );
}
