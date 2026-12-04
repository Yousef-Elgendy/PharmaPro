export const auth = {
  saveSession(loginData) {
    localStorage.setItem('pharmacy_token', loginData.token);
    localStorage.setItem('pharmacy_user', JSON.stringify({
      userId: loginData.userId,
      email: loginData.email,
      fullName: loginData.fullName,
      role: loginData.role
    }));
  },

  getUser() {
    try {
      return JSON.parse(localStorage.getItem('pharmacy_user') || 'null');
    } catch { return null; }
  },

  logout() {
    localStorage.removeItem('pharmacy_token');
    localStorage.removeItem('pharmacy_user');
    window.location.href = '/index.html';
  },

  requireAuth(allowedRoles = null) {
    const token = localStorage.getItem('pharmacy_token');
    const user = this.getUser();
    if (!token || !user) {
      window.location.href = '/index.html';
      return null;
    }
    if (allowedRoles && !allowedRoles.includes(user.role)) {
      window.location.href = '/dashboard.html';
      return null;
    }
    return user;
  },

  hasRole(...roles) {
    const user = this.getUser();
    return user && roles.includes(user.role);
  }
};

const NAV_ITEMS = [
  { section: 'Overview' },
  { href: '/dashboard.html', label: 'Dashboard', icon: 'layout', roles: ['Admin', 'SalesClerk', 'StockManager'] },
  { section: 'Point of Sale', roles: ['Admin', 'SalesClerk'] },
  { href: '/pos.html', label: 'POS Terminal', icon: 'cart', roles: ['Admin', 'SalesClerk'] },
  { href: '/sales.html', label: 'Sales History', icon: 'receipt', roles: ['Admin', 'SalesClerk'] },
  { section: 'Catalog & Stock' },
  { href: '/products.html', label: 'Products & Categories', icon: 'pill', roles: ['Admin', 'SalesClerk', 'StockManager'] },
  { href: '/inventory.html', label: 'Inventory & Batches', icon: 'boxes', roles: ['Admin', 'SalesClerk', 'StockManager'] },
  { href: '/stock-in.html', label: 'Stock-In Deliveries', icon: 'truck', roles: ['Admin', 'StockManager'] },
  { href: '/suppliers.html', label: 'Suppliers', icon: 'building', roles: ['Admin', 'StockManager'] },
  { href: '/movements.html', label: 'Movement Log', icon: 'history', roles: ['Admin', 'StockManager'] },
  { section: 'Administration', roles: ['Admin'] },
  { href: '/users.html', label: 'User Management', icon: 'users', roles: ['Admin'] }
];

const ICONS = {
  layout: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="3" y="3" width="7" height="9" rx="1"/><rect x="14" y="3" width="7" height="5" rx="1"/><rect x="14" y="12" width="7" height="9" rx="1"/><rect x="3" y="16" width="7" height="5" rx="1"/></svg>',
  cart: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="9" cy="21" r="1"/><circle cx="20" cy="21" r="1"/><path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"/></svg>',
  receipt: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 2v20l2-1 2 1 2-1 2 1 2-1 2 1 2-1 2 1V2l-2 1-2-1-2 1-2-1-2 1-2-1-2 1Z"/><path d="M8 7h8M8 11h8M8 15h5"/></svg>',
  pill: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="m10.5 20.5 10-10a4.95 4.95 0 1 0-7-7l-10 10a4.95 4.95 0 1 0 7 7Z"/><path d="m8.5 8.5 7 7"/></svg>',
  boxes: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z"/><path d="m3.3 7 8.7 5 8.7-5M12 22V12"/></svg>',
  truck: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 17h4V5H2v12h3"/><path d="M20 17h2v-3.34a4 4 0 0 0-1.17-2.83L19 9h-5v8h1"/><circle cx="7.5" cy="17.5" r="2.5"/><circle cx="17.5" cy="17.5" r="2.5"/></svg>',
  building: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="4" y="2" width="16" height="20" rx="2"/><path d="M9 22v-4h6v4M8 6h.01M16 6h.01M12 6h.01M12 10h.01M12 14h.01M16 10h.01M16 14h.01M8 10h.01M8 14h.01"/></svg>',
  history: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8"/><path d="M3 3v5h5"/><path d="M12 7v5l4 2"/></svg>',
  users: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75"/></svg>'
};

export function renderShell(pageTitle, activeHref) {
  const user = auth.getUser();
  if (!user) return;

  const sidebar = document.getElementById('sidebar');
  const topbar = document.getElementById('topbar');

  if (sidebar) {
    const navHtml = NAV_ITEMS.map(item => {
      if (item.roles && !item.roles.includes(user.role)) return '';
      if (item.section) return `<div class="nav-section">${item.section}</div>`;
      const active = activeHref === item.href ? 'active' : '';
      return `<a class="nav-link ${active}" href="${item.href}">${ICONS[item.icon] || ''}<span>${item.label}</span></a>`;
    }).join('');

    sidebar.innerHTML = `
      <div class="sidebar-brand">
        <div class="brand-icon">Rx</div>
        <div>
          <div class="brand-title">PharmaCare</div>
          <div class="brand-sub">Sales &amp; Inventory</div>
        </div>
      </div>
      <nav class="sidebar-nav">${navHtml}</nav>
      <div class="sidebar-footer">
        <button id="logout-btn" class="btn btn-secondary" style="width:100%">Sign Out</button>
      </div>
    `;
    document.getElementById('logout-btn')?.addEventListener('click', () => auth.logout());
  }

  if (topbar) {
    const initials = user.fullName.split(' ').map(w => w[0]).slice(0, 2).join('').toUpperCase();
    topbar.innerHTML = `
      <div class="topbar-left">
        <button id="menu-toggle" class="menu-toggle" aria-label="Menu">☰</button>
        <h1 class="topbar-title">${pageTitle}</h1>
      </div>
      <div class="user-pill">
        <div class="user-avatar">${initials}</div>
        <div>
          <div style="font-weight:600;font-size:12px;line-height:1.2">${user.fullName}</div>
          <div style="font-size:11px;color:var(--primary-text);font-weight:600">${user.role}</div>
        </div>
      </div>
    `;
    document.getElementById('menu-toggle')?.addEventListener('click', () => {
      sidebar?.classList.toggle('open');
    });
  }
}
