import { api } from './api.js';
import { renderShell, money, formatDate, showToast, setLoading, emptyState } from './ui.js';

renderShell('reportes.html', 'Reportes', 'Consulta el movimiento y los ingresos de Glam Studio.');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="printReport"><span aria-hidden="true">▤</span> Imprimir</button>';
document.querySelector('#pageBody').innerHTML = `
  <section class="panel report-controls"><div><label class="form-label mb-1" for="reportDate">Fecha del reporte</label><input class="form-control" id="reportDate" type="date"></div><button class="btn btn-light" id="loadReport">Consultar</button></section>
  <div id="reportContent"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando reporte...</span></div></div>`;

const reportDate = document.querySelector('#reportDate');
const today = new Date();
reportDate.value = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;

function escapeHtml(value = '') { return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]); }
function timeOnly(value) { return String(value || '').slice(0, 5); }

function renderReport(report) {
  const paymentBreakdown = Object.entries(report.desglosePorMetodoPago || {}).sort(([first], [second]) => first.localeCompare(second));
  const stylistTotals = new Map();
  for (const appointment of report.citas || []) {
    const key = appointment.estilista || 'Sin estilista';
    const current = stylistTotals.get(key) || { count: 0, income: 0 };
    current.count += 1;
    current.income += Number(appointment.pago?.monto || 0);
    stylistTotals.set(key, current);
  }
  const appointments = report.citas || [];
  document.querySelector('#reportContent').innerHTML = `
    <div class="report-print-heading"><p class="eyebrow">GLAM STUDIO · REPORTE DIARIO</p><h2>Actividad del ${formatDate(report.fecha || reportDate.value)}</h2></div>
    <section class="stats-grid report-stats"><article class="panel stat-card"><div class="stat-top">Citas del día<span class="stat-icon">◷</span></div><div class="stat-value">${report.cantidadCitas}</div><div class="stat-caption">Reservas registradas</div></article><article class="panel stat-card"><div class="stat-top">Ingresos recibidos<span class="stat-icon">L</span></div><div class="stat-value report-income">${money(report.ingresos)}</div><div class="stat-caption">Pagos registrados en la fecha</div></article></section>
    <section class="report-columns"><article class="panel report-panel"><div class="section-title"><h2>Desglose por método de pago</h2></div>${paymentBreakdown.length ? `<div class="report-breakdown">${paymentBreakdown.map(([method, amount]) => `<div class="report-line"><span>${escapeHtml(method)}</span><strong>${money(amount)}</strong></div>`).join('')}</div>` : emptyState('No hay pagos registrados')}</article><article class="panel report-panel"><div class="section-title"><h2>Ingresos cobrados por estilista</h2></div>${stylistTotals.size ? `<div class="report-breakdown">${[...stylistTotals.entries()].sort(([first], [second]) => first.localeCompare(second)).map(([name, data]) => `<div class="report-line"><span><strong>${escapeHtml(name)}</strong><small>${data.count} ${data.count === 1 ? 'cita' : 'citas'}</small></span><strong>${money(data.income)}</strong></div>`).join('')}</div>` : emptyState('No hay citas para esta fecha')}</article></section>
    <section class="panel table-panel report-table-panel"><div class="table-toolbar"><div class="section-title mb-0"><h2>Detalle de citas</h2></div><span class="toolbar-note">${appointments.length} ${appointments.length === 1 ? 'cita' : 'citas'}</span></div>${appointments.length ? `<div class="table-responsive"><table class="table"><thead><tr><th>HORA</th><th>CLIENTE</th><th>SERVICIOS</th><th>ESTILISTA</th><th>ESTADO</th><th>TOTAL</th><th>PAGO</th></tr></thead><tbody>${appointments.map((appointment) => `<tr><td>${timeOnly(appointment.horaInicio)}–${timeOnly(appointment.horaFin)}</td><td>${escapeHtml(appointment.cliente || '—')}</td><td>${(appointment.detalles || []).map((detail) => `${detail.cantidad} × ${escapeHtml(detail.servicio || 'Servicio')}`).join('<br>') || '—'}</td><td>${escapeHtml(appointment.estilista || '—')}</td><td>${escapeHtml(appointment.estado)}</td><td>${money(appointment.total)}</td><td>${appointment.pago ? `${escapeHtml(appointment.pago.metodo)} · ${money(appointment.pago.monto)}` : 'Pendiente'}</td></tr>`).join('')}</tbody></table></div>` : emptyState('No hay citas registradas para esta fecha')}</section>`;
}

async function loadReport() {
  if (!reportDate.value) { showToast('Selecciona una fecha para consultar.', 'error'); return; }
  const container = document.querySelector('#reportContent');
  setLoading(container, true);
  try {
    const report = await api.get(`/reportes/citas-del-dia?fecha=${encodeURIComponent(reportDate.value)}`);
    renderReport(report);
  } catch (error) {
    container.innerHTML = emptyState('No se pudo cargar el reporte');
    showToast(error.message, 'error');
  }
}

document.querySelector('#loadReport').addEventListener('click', loadReport);
reportDate.addEventListener('change', loadReport);
document.querySelector('#printReport').addEventListener('click', () => window.print());
loadReport();