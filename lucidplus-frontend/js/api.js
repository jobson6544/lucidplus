// =====================================================
// API Service – Centralized fetch wrapper
// All requests go through this file
// =====================================================

// Auto-detect base URL: works whether opened via file://, Live Server, or dotnet run
const API_BASE = (location.hostname === '127.0.0.1' || location.hostname === 'localhost')
  ? `${location.protocol}//${location.hostname}:${location.port || (location.protocol === 'https:' ? 7001 : 5001)}/api`
  : 'https://localhost:7001/api';

// ── Token management ──────────────────────────────────
export const TokenStore = {
  get: () => sessionStorage.getItem('lucid_token'),
  set: (token) => sessionStorage.setItem('lucid_token', token),
  clear: () => sessionStorage.removeItem('lucid_token'),
};

// ── User info ─────────────────────────────────────────
export const UserStore = {
  get: () => JSON.parse(sessionStorage.getItem('lucid_user') || 'null'),
  set: (user) => sessionStorage.setItem('lucid_user', JSON.stringify(user)),
  clear: () => sessionStorage.removeItem('lucid_user'),
};

// ── Core fetch wrapper ────────────────────────────────
async function request(method, path, body = null, isFormData = false) {
  const headers = {};
  const token = TokenStore.get();
  if (token) headers['Authorization'] = `Bearer ${token}`;
  if (!isFormData) headers['Content-Type'] = 'application/json';

  const options = { method, headers };
  if (body) options.body = isFormData ? body : JSON.stringify(body);

  const res = await fetch(`${API_BASE}${path}`, options);

  if (res.status === 204) return null;

  const data = await res.json().catch(() => ({ message: 'Unknown error' }));

  if (!res.ok) {
    throw new Error(data.message || `HTTP ${res.status}`);
  }
  return data;
}

// ── Auth API ──────────────────────────────────────────
export const AuthAPI = {
  register: (body) => request('POST', '/auth/register', body),
  login: (body) => request('POST', '/auth/login', body),
};

// ── Properties API ────────────────────────────────────
export const PropertiesAPI = {
  getAll: (params = {}) => {
    const q = new URLSearchParams(Object.fromEntries(
      Object.entries(params).filter(([, v]) => v !== null && v !== '' && v !== undefined)
    ));
    return request('GET', `/properties?${q}`);
  },
  getById: (id) => request('GET', `/properties/${id}`),
  getMy: () => request('GET', '/properties/my'),
  create: (body) => request('POST', '/properties', body),
  update: (id, body) => request('PUT', `/properties/${id}`, body),
  delete: (id) => request('DELETE', `/properties/${id}`),
  uploadImage: (id, formData) => request('POST', `/properties/${id}/images`, formData, true),
  deleteImage: (propertyId, imageId) => request('DELETE', `/properties/${propertyId}/images/${imageId}`),
};

// ── Bookings API ──────────────────────────────────────
export const BookingsAPI = {
  create: (body) => request('POST', '/bookings', body),
  getMy: () => request('GET', '/bookings/my'),
  getIncoming: () => request('GET', '/bookings/incoming'),
  approve: (id) => request('PUT', `/bookings/${id}/approve`),
  reject: (id) => request('PUT', `/bookings/${id}/reject`),
};

// ── Admin API ─────────────────────────────────────────
export const AdminAPI = {
  getUsers: () => request('GET', '/admin/users'),
  toggleUser: (id) => request('PUT', `/admin/users/${id}/toggle`),
  getListings: () => request('GET', '/admin/listings'),
  approveListing: (id) => request('PUT', `/admin/listings/${id}/approve`),
  toggleListing: (id) => request('PUT', `/admin/listings/${id}/toggle`),
  getMetrics: () => request('GET', '/admin/metrics'),
};
