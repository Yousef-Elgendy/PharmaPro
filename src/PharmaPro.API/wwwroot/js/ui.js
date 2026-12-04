import { t, formatMoney, formatDate, formatDateTime, formatNumber } from '/js/i18n.js';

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
    return formatMoney(amount);
  },

  date(iso) {
    return formatDate(iso);
  },

  dateTime(iso) {
    return formatDateTime(iso);
  },

  number(value, options) {
    return formatNumber(value, options);
  },

  esc(str) {
    return String(str ?? '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  },

  roleLabel(role) {
    return t(`role.${role}`);
  },

  paymentLabel(method) {
    return t(`payment.${method}`);
  },

  saleStatusLabel(status) {
    return t(`saleStatus.${status}`);
  },

  stockBadge(status, qty) {
    const quantity = formatNumber(qty);
    if (status === 'out_of_stock' || qty === 0)
      return `<span class="badge badge-danger">${t('stock.out_of_stock')} (${quantity})</span>`;
    if (status === 'low_stock')
      return `<span class="badge badge-warning">${t('stock.low_stock')} (${quantity})</span>`;
    return `<span class="badge badge-success">${t('stock.in_stock')} (${quantity})</span>`;
  },

  batchBadge(status) {
    const map = {
      active: ['badge-success', 'batch.active'],
      near_expiry: ['badge-warning', 'batch.near_expiry'],
      expired: ['badge-danger', 'batch.expired'],
      depleted: ['badge-muted', 'batch.depleted']
    };
    const [cls, labelKey] = map[status] || ['badge-muted', null];
    const label = labelKey ? t(labelKey) : status;
    return `<span class="badge ${cls}">${label}</span>`;
  },

  movementBadge(type) {
    const map = {
      StockIn: ['badge-success', 'movement.StockIn'],
      Sale: ['badge-info', 'movement.Sale'],
      Adjustment: ['badge-warning', 'movement.Adjustment'],
      VoidReturn: ['badge-danger', 'movement.VoidReturn']
    };
    const [cls, labelKey] = map[type] || ['badge-muted', null];
    const label = labelKey ? t(labelKey) : type;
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
