export const ui = {
  toast(message, type = 'success') {
    let container = document.getElementById('toast-container');
    if (!container) {
      container = document.createElement('div');
      container.id = 'toast-container';
      container.className = 'toast-container';
      document.body.appendChild(container);
    }
    const el = document.createElement('div');
    el.className = `toast toast-${type}`;
    el.textContent = message;
    container.appendChild(el);
    setTimeout(() => el.remove(), 3600);
  },

  money(amount) {
    return `${Number(amount || 0).toFixed(2)} EGP`;
  },

  date(iso) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('en-GB', { year: 'numeric', month: 'short', day: 'numeric' });
  },

  dateTime(iso) {
    if (!iso) return '—';
    return new Date(iso).toLocaleString('en-GB', {
      year: 'numeric', month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit'
    });
  },

  esc(str) {
    return String(str ?? '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  },

  stockBadge(status, qty) {
    if (status === 'out_of_stock' || qty === 0)
      return `<span class="badge badge-danger">Out of Stock (0)</span>`;
    if (status === 'low_stock')
      return `<span class="badge badge-warning">Low Stock (${qty})</span>`;
    return `<span class="badge badge-success">In Stock (${qty})</span>`;
  },

  batchBadge(status) {
    const map = {
      active: ['badge-success', 'OK'],
      near_expiry: ['badge-warning', 'Near Expiry'],
      expired: ['badge-danger', 'Expired'],
      depleted: ['badge-muted', 'Depleted']
    };
    const [cls, label] = map[status] || ['badge-muted', status];
    return `<span class="badge ${cls}">${label}</span>`;
  },

  movementBadge(type) {
    const map = {
      StockIn: ['badge-success', 'StockIn'],
      Sale: ['badge-info', 'Sale'],
      Adjustment: ['badge-warning', 'Adjustment'],
      VoidReturn: ['badge-danger', 'VoidReturn']
    };
    const [cls, label] = map[type] || ['badge-muted', type];
    return `<span class="badge ${cls}">${label}</span>`;
  },

  medicineFallbackSvg() {
    return `data:image/svg+xml;utf8,` + encodeURIComponent(
      `<svg xmlns="http://www.w3.org/2000/svg" width="200" height="140" viewBox="0 0 200 140"><rect width="200" height="140" fill="#f1f5f9"/><g transform="translate(80,45)" stroke="#0d9488" stroke-width="2.5" fill="none"><rect x="4" y="4" width="32" height="42" rx="6"/><path d="M12 4V0h16v4M20 18v14M13 25h14"/></g></svg>`
    );
  },

  openModal(id) { document.getElementById(id)?.classList.add('open'); },
  closeModal(id) { document.getElementById(id)?.classList.remove('open'); }
};
