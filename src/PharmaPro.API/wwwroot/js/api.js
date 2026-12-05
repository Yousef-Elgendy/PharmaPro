import { i18n } from '/js/i18n.js';

const API_BASE = '/api';

export const api = {
  getToken() {
    return localStorage.getItem('pharmacy_token');
  },

  async request(path, options = {}) {
    const token = this.getToken();
    const headers = {
      'Content-Type': 'application/json',
      ...(options.headers || {})
    };
    if (token) headers['Authorization'] = `Bearer ${token}`;

    let res;
    try {
      res = await fetch(`${API_BASE}${path}`, { ...options, headers });
    } catch {
      throw new Error(i18n.t('api.networkError'));
    }

    if (res.status === 401 && !path.startsWith('/auth/login')) {
      localStorage.removeItem('pharmacy_token');
      localStorage.removeItem('pharmacy_user');
      window.location.href = '/index.html';
      throw new Error(i18n.t('api.sessionExpired'));
    }

    const payload = await res.json().catch(() => null);
    if (!res.ok || (payload && payload.success === false)) {
      const details = payload?.errors?.length
        ? ` (${payload.errors.map(error => i18n.localizeApiMessage(error)).join(', ')})`
        : '';
      const message = payload?.message
        ? i18n.localizeApiMessage(payload.message)
        : i18n.t('api.requestFailed', { status: res.status });
      throw new Error(message + details);
    }
    return payload;
  },

  get(path) { return this.request(path, { method: 'GET' }); },
  post(path, body) { return this.request(path, { method: 'POST', body: JSON.stringify(body) }); },
  put(path, body) { return this.request(path, { method: 'PUT', body: JSON.stringify(body) }); },
  patch(path, body = {}) { return this.request(path, { method: 'PATCH', body: JSON.stringify(body) }); },
  delete(path) { return this.request(path, { method: 'DELETE' }); }
};
