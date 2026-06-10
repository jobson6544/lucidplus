// =====================================================
// Utility helpers: Toast, Formatters, Guards, Navbar
// =====================================================
import { TokenStore, UserStore } from './api.js';

// ── Toast Notifications ───────────────────────────────
let toastContainer = null;

export function initToasts() {
  toastContainer = document.getElementById('toast-container');
  if (!toastContainer) {
    toastContainer = document.createElement('div');
    toastContainer.id = 'toast-container';
    document.body.appendChild(toastContainer);
  }
}

export function showToast(message, type = 'info', duration = 4000) {
  if (!toastContainer) initToasts();

  const icons = { success: '✅', error: '❌', info: 'ℹ️', warning: '⚠️' };
  const toast = document.createElement('div');
  toast.className = `toast toast-${type}`;
  toast.innerHTML = `<span>${icons[type] || 'ℹ️'}</span><span>${message}</span>`;

  toastContainer.appendChild(toast);
  setTimeout(() => {
    toast.classList.add('hide');
    setTimeout(() => toast.remove(), 300);
  }, duration);
}

// ── Formatters ────────────────────────────────────────
export function formatCurrency(amount) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 }).format(amount);
}

export function formatDate(dateStr) {
  if (!dateStr) return 'N/A';
  return new Intl.DateTimeFormat('en-US', { year: 'numeric', month: 'short', day: 'numeric' }).format(new Date(dateStr));
}

export function timeAgo(dateStr) {
  const diff = Date.now() - new Date(dateStr).getTime();
  const mins = Math.floor(diff / 60000);
  if (mins < 60) return `${mins}m ago`;
  const hrs = Math.floor(mins / 60);
  if (hrs < 24) return `${hrs}h ago`;
  return `${Math.floor(hrs / 24)}d ago`;
}

export function getStatusBadge(status) {
  const map = {
    'Pending':   'badge-warning',
    'Confirmed': 'badge-success',
    'Rejected':  'badge-danger',
  };
  return `<span class="badge ${map[status] || 'badge-muted'}">${status}</span>`;
}

export function getApprovalBadge(isApproved, isActive) {
  if (!isActive) return '<span class="badge badge-danger">Inactive</span>';
  if (!isApproved) return '<span class="badge badge-warning">Pending Approval</span>';
  return '<span class="badge badge-success">Active</span>';
}

export function getPropertyTypeBadge(type) {
  const colors = { Apartment: 'badge-primary', House: 'badge-accent', Studio: 'badge-warning', Villa: 'badge-success', Condo: 'badge-muted' };
  return `<span class="badge ${colors[type] || 'badge-muted'}">${type}</span>`;
}

export function getInitials(name) {
  return name.split(' ').map(n => n[0]).join('').toUpperCase().slice(0, 2);
}

// ── Property Card HTML ────────────────────────────────
export function renderPropertyCard(p, linkPrefix = 'property-detail.html') {
  const price = formatCurrency(p.rentPerMonth);
  const img = p.primaryImage
    ? `<img src="${p.primaryImage}" alt="${p.title}" loading="lazy" onerror="this.parentElement.innerHTML='<div class=img-placeholder><span class=icon>🏠</span><span>No Image</span></div>'">`
    : `<div class="img-placeholder"><span class="icon">🏠</span><span>No Image</span></div>`;

  return `
  <div class="property-card animate-fadeInUp" onclick="window.location='${linkPrefix}?id=${p.id}'">
    <div class="property-card-image">
      ${img}
      <div class="card-badge">${getPropertyTypeBadge(p.propertyType)}</div>
    </div>
    <div class="property-card-body">
      <div class="property-card-title">${p.title}</div>
      <div class="property-card-address">
        📍 ${p.address}
      </div>
      <div class="property-card-meta">
        <span>🛏 ${p.bedrooms > 0 ? p.bedrooms + ' Bed' : 'Studio'}</span>
        <span>🚿 ${p.bathrooms} Bath</span>
        <span>📅 Available ${formatDate(p.availableFrom)}</span>
      </div>
      <div class="property-card-footer">
        <div class="property-price">${price}<span>/mo</span></div>
        <button class="btn btn-primary btn-sm" onclick="event.stopPropagation(); window.location='${linkPrefix}?id=${p.id}'">View Details</button>
      </div>
    </div>
  </div>`;
}

// ── Auth Guards ───────────────────────────────────────
export function requireAuth(allowedRoles = []) {
  const user = UserStore.get();
  const token = TokenStore.get();
  if (!user || !token) {
    window.location.href = 'login.html';
    return false;
  }
  if (allowedRoles.length && !allowedRoles.includes(user.role)) {
    showToast('Access denied. Redirecting...', 'error');
    setTimeout(() => {
      const redirects = { Admin: 'dashboard-admin.html', Owner: 'dashboard-owner.html', Renter: 'dashboard-renter.html' };
      window.location.href = redirects[user.role] || 'index.html';
    }, 1500);
    return false;
  }
  return true;
}

export function redirectIfLoggedIn() {
  const user = UserStore.get();
  const token = TokenStore.get();
  if (user && token) {
    const redirects = { Admin: 'dashboard-admin.html', Owner: 'dashboard-owner.html', Renter: 'dashboard-renter.html' };
    window.location.href = redirects[user.role] || 'index.html';
  }
}

export function logout() {
  TokenStore.clear();
  UserStore.clear();
  window.location.href = 'index.html';
}

// Expose logout globally so navbar inline onclick can call it
window.lucidLogout = logout;

// ── Theme ─────────────────────────────────────────────
export function initTheme() {
  const saved = localStorage.getItem('lucid_theme') || 'dark';
  applyTheme(saved);
}

function applyTheme(theme) {
  const html = document.documentElement;
  if (theme === 'light') {
    html.setAttribute('data-theme', 'light');
    html.classList.add('theme-light');
    html.classList.remove('theme-dark');
  } else {
    html.setAttribute('data-theme', 'dark');
    html.classList.add('theme-dark');
    html.classList.remove('theme-light');
  }
}

export function toggleTheme() {
  const current = localStorage.getItem('lucid_theme') || 'dark';
  const next = current === 'dark' ? 'light' : 'dark';
  applyTheme(next);
  localStorage.setItem('lucid_theme', next);

  // Update all toggle button icons in the navbar
  document.querySelectorAll('.theme-toggle-btn').forEach(btn => {
    btn.innerHTML = next === 'light' ? '🌙' : '☀️';
    btn.title = next === 'light' ? 'Switch to Dark Mode' : 'Switch to Light Mode';
  });
}

// Run immediately on module load so the theme is set before first paint
initTheme();
window.lucidToggleTheme = toggleTheme;

// ── Navbar ────────────────────────────────────────────
export function renderNavbar(activePage = '') {
  const user = UserStore.get();
  const navEl = document.getElementById('navbar');
  if (!navEl) return;

  const isDark = (document.documentElement.getAttribute('data-theme') || 'dark') === 'dark';
  const themeIcon = isDark ? '☀️' : '🌙';
  const themeTitle = isDark ? 'Switch to Light Mode' : 'Switch to Dark Mode';

  const dashLinks = {
    Admin: 'dashboard-admin.html',
    Owner: 'dashboard-owner.html',
    Renter: 'dashboard-renter.html',
  };

  navEl.innerHTML = `
    <div class="container">
      <a href="index.html" class="nav-logo">🏡 LucidPlus</a>
      <nav class="nav-links">
        <a href="index.html" ${activePage === 'home' ? 'style="color:var(--clr-text)"' : ''}>Home</a>
        <a href="dashboard-renter.html" ${activePage === 'browse' ? 'style="color:var(--clr-text)"' : ''}>Browse</a>
      </nav>
      <div class="nav-actions">
        <button class="theme-toggle-btn" onclick="window.lucidToggleTheme()" title="${themeTitle}"
          style="background:none;border:1px solid var(--clr-border);border-radius:var(--radius-full);
                 width:38px;height:38px;cursor:pointer;font-size:1.1rem;display:flex;align-items:center;
                 justify-content:center;transition:var(--transition-fast);color:var(--clr-text-2)">
          ${themeIcon}
        </button>
        ${user ? `
          <a href="${dashLinks[user.role] || 'index.html'}" class="btn btn-ghost btn-sm">Dashboard</a>
          <div class="nav-user" onclick="document.getElementById('nav-dropdown').classList.toggle('hidden')">
            <div class="nav-avatar">${getInitials(user.fullName)}</div>
            <span>${user.fullName.split(' ')[0]}</span>
            <span>▾</span>
          </div>
          <div id="nav-dropdown" class="hidden" style="position:absolute;top:64px;right:24px;background:var(--clr-surface);border:1px solid var(--clr-border);border-radius:var(--radius-lg);padding:var(--sp-2);min-width:180px;z-index:2000;box-shadow:var(--shadow-lg)">
            <a href="${dashLinks[user.role]}" style="display:block;padding:var(--sp-2) var(--sp-3);border-radius:var(--radius-sm);color:var(--clr-text-2);font-size:var(--text-sm)">🏠 Dashboard</a>
            <a href="profile.html" style="display:block;padding:var(--sp-2) var(--sp-3);border-radius:var(--radius-sm);color:var(--clr-text-2);font-size:var(--text-sm)">👤 My Profile</a>
            <div style="height:1px;background:var(--clr-border);margin:var(--sp-1) 0"></div>
            <a href="#" onclick="event.preventDefault(); window.lucidLogout()" style="display:block;padding:var(--sp-2) var(--sp-3);border-radius:var(--radius-sm);color:var(--clr-danger);font-size:var(--text-sm)">Sign Out</a>
          </div>
        ` : `
          <a href="login.html" class="btn btn-ghost btn-sm">Log In</a>
          <a href="signup.html" class="btn btn-primary btn-sm">Sign Up</a>
        `}
      </div>
    </div>`;

  // Navbar scroll effect
  window.addEventListener('scroll', () => {
    navEl.classList.toggle('scrolled', window.scrollY > 20);
  });
}

// ── Page loader ───────────────────────────────────────
export function hideLoader() {
  const loader = document.getElementById('page-loader');
  if (loader) {
    loader.classList.add('fade-out');
    setTimeout(() => loader.remove(), 400);
  }
}

// ── URL params helper ─────────────────────────────────
export function getParam(name) {
  return new URLSearchParams(window.location.search).get(name);
}

// ── Close dropdowns on outside click ─────────────────
document.addEventListener('click', (e) => {
  if (!e.target.closest('.nav-user') && !e.target.closest('#nav-dropdown')) {
    document.getElementById('nav-dropdown')?.classList.add('hidden');
  }
});
