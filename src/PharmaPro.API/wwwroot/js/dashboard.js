import { api } from '/js/api.js';
import { auth, renderShell } from '/js/auth.js';
import { ui } from '/js/ui.js';
import { t } from '/js/i18n.js';

const user = auth.requireAuth(['Admin', 'StockManager', 'SalesClerk']);

if (user) {
  renderShell('dashboard.pageTitle', '/dashboard.html');
  if (auth.hasRole('Admin', 'SalesClerk')) document.getElementById('qa-pos').style.display = 'inline-flex';
  if (auth.hasRole('Admin', 'StockManager')) document.getElementById('qa-stockin').style.display = 'inline-flex';

  document.getElementById('trend-days').addEventListener('change', loadDashboard);
  document.getElementById('expiry-days').addEventListener('change', loadDashboard);
  loadDashboard();
}

document.addEventListener('languageChanged', () => {
  if (user) loadDashboard();
});

let loadSequence = 0;

async function loadDashboard() {
  const trendDays = Number(document.getElementById('trend-days').value) || 7;
  const expiryDays = Number(document.getElementById('expiry-days').value) || 30;
  const sequence = ++loadSequence;

  try {
    const [sumRes, alertsRes, trendRes, topRes] = await Promise.all([
      api.get(`/dashboard/summary?expiryDays=${expiryDays}`),
      api.get(`/dashboard/alerts?expiryDays=${expiryDays}`),
      api.get(`/dashboard/sales-trend?days=${trendDays}`),
      api.get(`/dashboard/top-products?days=${trendDays}&limit=5`)
    ]);

    // Avoid older in-flight responses overwriting a newer filter selection.
    if (sequence !== loadSequence) return;

    renderSummary(sumRes.data);
    renderTrendChart(trendRes.data);
    renderTopProducts(topRes.data);
    renderAlerts(alertsRes.data);
  } catch (err) {
    if (sequence === loadSequence) ui.toast(err.message, 'error');
  }
}

function renderSummary(s) {
  document.getElementById('kpi-products').textContent = ui.number(s.totalActiveProducts);
  document.getElementById('kpi-units').textContent = t('dashboard.activeUnitsAtCost', {
    units: ui.number(s.totalAvailableUnits),
    value: ui.money(s.estimatedStockValue)
  });

  document.getElementById('kpi-low').textContent = ui.number(s.lowStockCount);
  document.getElementById('kpi-expiry').textContent = ui.number(s.nearExpiryCount);
  document.getElementById('kpi-expired-sub').textContent =
    s.expiredWithStockCount > 0
      ? t(s.expiredWithStockCount === 1 ? 'dashboard.expiredBatchWithStock' : 'dashboard.expiredBatchesWithStock', {
          count: ui.number(s.expiredWithStockCount)
        })
      : t('dashboard.noExpiredStock');

  const todayCount = s.todaySalesCount === 1
    ? t('dashboard.saleCount', { count: ui.number(s.todaySalesCount) })
    : t('dashboard.saleCountPlural', { count: ui.number(s.todaySalesCount) });

  document.getElementById('kpi-today-sales').textContent = ui.money(s.todayRevenue);
  document.getElementById('kpi-total-sales').textContent = t('dashboard.todaySalesSummary', {
    today: todayCount,
    total: ui.number(s.totalCompletedSalesCount),
    revenue: ui.money(s.totalCompletedRevenue)
  });
}

function renderTrendChart(points) {
  const container = document.getElementById('sales-chart');
  if (!points.length) {
    container.innerHTML = `<div class="empty-state">${t('dashboard.noSalesData')}</div>`;
    return;
  }

  const values = points.map(p => Number(p.revenue) || 0);
  const totalRevenue = values.reduce((a, b) => a + b, 0);
  const totalSales = points.reduce((a, p) => a + (Number(p.salesCount) || 0), 0);
  const hasSales = totalSales > 0;
  const maxVal = Math.max(...values, 1);

  const w = 640, h = 230, padL = 54, padR = 14, padT = 18, padB = 38;
  const plotW = w - padL - padR;
  const plotH = h - padT - padB;
  const slotW = plotW / points.length;
  const barW = Math.min(36, Math.max(6, slotW * 0.58));

  const grid = [0, 0.25, 0.5, 0.75, 1].map(ratio => {
    const y = padT + plotH - ratio * plotH;
    return `
      <line x1="${padL}" y1="${y.toFixed(1)}" x2="${w - padR}" y2="${y.toFixed(1)}"
            stroke="${ratio === 0 ? '#cbd5e1' : '#e2e8f0'}" stroke-width="1" />
      <text x="${padL - 8}" y="${(y + 3).toFixed(1)}" text-anchor="end"
            font-size="9" fill="#94a3b8">${compactMoney(maxVal * ratio)}</text>
    `;
  }).join('');

  const labelEvery = Math.max(1, Math.ceil(points.length / 8));
  const bars = points.map((p, idx) => {
    const val = Number(p.revenue) || 0;
    const count = Number(p.salesCount) || 0;
    const barH = val > 0 ? Math.max(3, (val / maxVal) * plotH) : 2;
    const x = padL + idx * slotW + (slotW - barW) / 2;
    const y = padT + (plotH - barH);
    const label = p.date.slice(5);
    const showLabel = points.length <= 10 || idx % labelEvery === 0;
    const saleCount = count === 1
      ? t('dashboard.saleCount', { count: ui.number(count) })
      : t('dashboard.saleCountPlural', { count: ui.number(count) });
    const tip = `${p.date}: ${ui.money(val)} • ${saleCount}`;

    return `
      <g>
        <title>${ui.esc(tip)}</title>
        <rect x="${x.toFixed(1)}" y="${y.toFixed(1)}" width="${barW.toFixed(1)}" height="${barH.toFixed(1)}"
              rx="4" fill="${val > 0 ? '#0d9488' : '#e2e8f0'}" />
        ${showLabel ? `<text x="${(x + barW / 2).toFixed(1)}" y="${h - 12}" text-anchor="middle"
              font-size="9" fill="#64748b">${label}</text>` : ''}
      </g>
    `;
  }).join('');

  const revenueSummary = totalSales === 1
    ? t('dashboard.revenueSummary', { count: ui.number(totalSales) })
    : t('dashboard.revenueSummaryPlural', { count: ui.number(totalSales) });

  container.innerHTML = `
    <div style="display:flex;justify-content:space-between;align-items:center;gap:12px;margin-bottom:8px;flex-wrap:wrap;">
      <div style="font-size:12px;color:var(--text-muted);">
        <strong style="color:var(--text);font-size:15px;">${ui.money(totalRevenue)}</strong>
        <span>${revenueSummary}</span>
      </div>
      <span class="badge badge-teal">${t('dashboard.revenuePerDay')}</span>
    </div>
    <svg viewBox="0 0 ${w} ${h}" role="img" aria-label="${t('dashboard.chartAria')}"
         style="width:100%;height:auto;display:block;">
      ${grid}
      ${bars}
    </svg>
    ${hasSales ? '' : `<div style="text-align:center;font-size:12px;color:var(--text-muted);margin-top:-6px;">
      ${t('dashboard.noCompletedSalesPeriod')}</div>`}
  `;
}

function renderTopProducts(items) {
  const el = document.getElementById('top-products');
  if (!items.length) {
    el.innerHTML = `<div class="empty-state" style="padding:24px;">${t('dashboard.noCompletedSalesWindow')}</div>`;
    return;
  }

  el.innerHTML = items.map((p, idx) => `
    <div style="display:flex;justify-content:space-between;align-items:center;padding:10px 0;border-bottom:1px solid var(--border);">
      <div>
        <span class="badge badge-teal" style="margin-inline-end:6px;">#${idx + 1}</span>
        <strong>${ui.esc(p.productName)}</strong>
        <span style="font-size:11px;color:var(--text-muted);margin-inline-start:4px;">${ui.esc(p.sku)}</span>
      </div>
      <div style="text-align:end;">
        <div style="font-weight:700;">${t('dashboard.sold', { count: ui.number(p.quantitySold) })}</div>
        <div style="font-size:12px;color:var(--primary-text);">${ui.money(p.revenue)}</div>
      </div>
    </div>
  `).join('');
}

function renderAlerts(alerts) {
  const lowBody = document.getElementById('low-stock-tbody');
  lowBody.innerHTML = alerts.lowStockProducts.length
    ? alerts.lowStockProducts.map(p => `
        <tr>
          <td>
            <a href="/stock-in.html" style="color:var(--text);text-decoration:none;">
              <strong>${ui.esc(p.productName)}</strong>
            </a>
            <br><span style="font-size:11px;color:var(--text-muted);">${ui.esc(p.sku)}</span>
          </td>
          <td><span class="badge ${p.availableStock === 0 ? 'badge-danger' : 'badge-warning'}">${ui.number(p.availableStock)}</span></td>
          <td>${ui.number(p.reorderLevel)}</td>
        </tr>
      `).join('')
    : `<tr><td colspan="3" class="empty-state" style="padding:20px;">${t('dashboard.noLowStock')}</td></tr>`;

  const expBody = document.getElementById('near-expiry-tbody');
  expBody.innerHTML = alerts.nearExpiryBatches.length
    ? alerts.nearExpiryBatches.map(b => `
        <tr>
          <td>
            <a href="/inventory.html?status=near_expiry" style="color:var(--text);text-decoration:none;">
              <strong>${ui.esc(b.productName)}</strong>
            </a>
            <br><span style="font-size:11px;color:var(--text-muted);">${t('common.batchLabel')} ${ui.esc(b.batchNumber)}</span>
          </td>
          <td>${ui.date(b.expiryDate)} <span class="badge badge-warning">${ui.number(b.daysRemaining)}${t('common.daysShort')}</span></td>
          <td><strong>${ui.number(b.quantityRemaining)}</strong></td>
        </tr>
      `).join('')
    : `<tr><td colspan="3" class="empty-state" style="padding:20px;">${t('dashboard.noExpiringBatches')}</td></tr>`;
}

function compactMoney(value) {
  return ui.number(value, { notation: 'compact', maximumFractionDigits: 1 });
}
