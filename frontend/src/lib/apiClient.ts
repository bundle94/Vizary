import axios from 'axios';

const baseURL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export const apiClient = axios.create({ baseURL });

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('vc_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// A 401 from any authenticated endpoint means the token is missing/expired/invalid —
// destroy the local session and send the user to log in again. Auth endpoints themselves
// (login/register rejecting bad credentials) are excluded so their own error handling runs.
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const url = axios.isAxiosError(error) ? error.config?.url ?? '' : '';
    const isAuthEndpoint = url.includes('/api/auth/');

    if (axios.isAxiosError(error) && error.response?.status === 401 && !isAuthEndpoint) {
      localStorage.removeItem('vc_token');
      localStorage.removeItem('vc_user');
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }

    return Promise.reject(error);
  },
);

export function extractErrorMessage(error: unknown, fallback = 'Something went wrong.'): string {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { error?: string } | undefined;
    return data?.error ?? fallback;
  }
  return fallback;
}
