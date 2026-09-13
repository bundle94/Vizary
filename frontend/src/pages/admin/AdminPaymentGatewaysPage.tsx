import { useEffect, useState } from 'react';
import { Loader2 } from 'lucide-react';
import { apiClient, extractErrorMessage } from '../../lib/apiClient';
import type { PaymentGatewayDto } from '../../types/api';
import { Card, ErrorAlert, PageHeader } from '../../components/ui';

export function AdminPaymentGatewaysPage() {
  const [gateways, setGateways] = useState<PaymentGatewayDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    apiClient
      .get<PaymentGatewayDto[]>('/api/admin/payment-gateways')
      .then((res) => setGateways(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(load, []);

  const activate = async (id: string) => {
    setError(null);
    try {
      await apiClient.put(`/api/admin/payment-gateways/${id}/activate`);
      load();
    } catch (err) {
      setError(extractErrorMessage(err, 'Could not switch payment gateway.'));
    }
  };

  return (
    <div>
      <PageHeader
        title="Payment Gateways"
        description="Which payment gateway is used to charge fees like the one-on-one consultation booking. Only one of the selectable gateways below can be active at a time — Stripe is used automatically for USD, EUR, and GBP payments and cannot be selected."
      />
      {error && (
        <div className="mb-4">
          <ErrorAlert message={error} />
        </div>
      )}

      <Card>
        {loading ? (
          <div className="flex justify-center py-8">
            <Loader2 className="h-6 w-6 animate-spin text-brand-600" />
          </div>
        ) : gateways.length === 0 ? (
          <p className="py-6 text-center text-sm text-slate-400">No payment gateways are registered.</p>
        ) : (
          <div className="space-y-1">
            {gateways.map((gateway) =>
              gateway.isSelectable ? (
                <label
                  key={gateway.id}
                  className="flex cursor-pointer items-center gap-3 rounded-md px-3 py-2.5 text-sm hover:bg-slate-50"
                >
                  <input
                    type="radio"
                    name="payment-gateway"
                    checked={gateway.isActive}
                    onChange={() => activate(gateway.id)}
                    className="h-4 w-4 text-brand-600"
                  />
                  <span className="font-medium text-slate-800">{gateway.name}</span>
                </label>
              ) : (
                <div key={gateway.id} className="flex items-center gap-3 rounded-md px-3 py-2.5 text-sm">
                  <span className="h-4 w-4 shrink-0" aria-hidden="true" />
                  <span className="font-medium text-slate-800">{gateway.name}</span>
                  <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs text-slate-500">
                    Automatic for USD, EUR, GBP
                  </span>
                </div>
              ),
            )}
          </div>
        )}
      </Card>
    </div>
  );
}
