import { useEffect, useRef, useState } from 'react';
import { ChevronDown } from 'lucide-react';
import type { CountryDto } from '../types/api';

export function CountryCheckboxDropdown({
  countries,
  selectedIds,
  onChange,
}: {
  countries: CountryDto[];
  selectedIds: string[];
  onChange: (ids: string[]) => void;
}) {
  const [open, setOpen] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const toggle = (id: string) =>
    onChange(selectedIds.includes(id) ? selectedIds.filter((s) => s !== id) : [...selectedIds, id]);

  const label = selectedIds.length === 0 ? 'Select countries…' : `${selectedIds.length} countr${selectedIds.length === 1 ? 'y' : 'ies'} selected`;

  return (
    <div className="relative" ref={containerRef}>
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="flex w-64 items-center justify-between rounded-md border border-slate-300 px-3 py-2 text-left text-sm"
      >
        <span className={selectedIds.length === 0 ? 'text-slate-400' : 'text-slate-700'}>{label}</span>
        <ChevronDown className="h-4 w-4 text-slate-400" />
      </button>
      {open && (
        <div className="absolute z-20 mt-1 max-h-64 w-64 overflow-y-auto rounded-md border border-slate-200 bg-white p-2 shadow-lg">
          {countries.map((country) => (
            <label key={country.id} className="flex items-center gap-2 rounded px-2 py-1.5 text-sm hover:bg-slate-50">
              <input
                type="checkbox"
                checked={selectedIds.includes(country.id)}
                onChange={() => toggle(country.id)}
                className="h-4 w-4"
              />
              {country.name}
            </label>
          ))}
        </div>
      )}
    </div>
  );
}
