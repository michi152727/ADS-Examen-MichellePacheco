import { api } from './api.js';
import { renderShell, money, formatDate, showToast, emptyState } from './ui.js';

renderShell('index.html', 'Dashboard', 'Un vistazo a la actividad de tu estudio.');
const body = document.querySelector('#pageBody');
const heading = document.querySelector('.page-heading');
heading.querySelector('.page-subtitle').textContent = 'Todo lo que sucede hoy en tu estudio, en un solo lugar.';
body.innerHTML = `
  <section class="dashboard-welcome"><div><p class="eyebrow">MARTES · GLAM STUDIO</p><h2>¡Bienvenida, Michelle Pacheco!</h2><p>Tu estudio está listo para un día lleno de belleza.</p></div><div class="welcome-date" id="welcomeDate"></div></section>
  <section class="stats-grid" id="statsGrid"><div class="panel stat-card"><div class="stat-top">Clientes registrados<span class="stat-icon">♙</span></div><div class="stat-value">—</div><div class="stat-caption">En tu agenda de clientes</div></div><div class="panel stat-card"><div class="stat-top">Servicios activos<span class="stat-icon">✳</span></div><div class="stat-value">—</div><div class="stat-caption">Experiencias disponibles</div></div><div class="panel stat-card"><div class="stat-top">Estilistas activos<span class="stat-icon">✧</span></div><div class="stat-value">—</div><div class="stat-caption">Talento en el estudio</div></div><div class="panel stat-card"><div class="stat-top">Citas de hoy<span class="stat-icon">◷</span></div><div class="stat-value">—</div><div class="stat-caption">Reservas programadas</div></div></section>
  <section class="dashboard-bottom"><div class="panel section-panel"><div class="section-title"><h2>Citas de hoy</h2><a href="#citas" data-unavailable>Ver agenda <span aria-hidden="true">→</span></a></div><div id="todayAppointments"><div class="loading-state"><span class="spinner-border spinner-border-sm text-wine"></span><span>Cargando agenda...</span></div></div></div><div class="panel section-panel"><div class="section-title"><h2>Accesos rápidos</h2></div><div class="quick-links"><a class="quick-link" href="clientes.html"><span>♙</span>Registrar cliente</a><a class="quick-link" href="servicios.html"><span>✳</span>Administrar servicios</a><a class="quick-link" href="estilistas.html"><span>✧</span>Ver estilistas</a><a class="quick-link" href="horarios.html"><span>▦</span>Editar horarios</a></div></div></section>`;
document.querySelector('#pageBody [data-unavailable]').addEventListener('click', (event) => {
  event.preventDefault();
  showToast('Este apartado estará disponible próximamente.', 'error');
});
document.querySelector('.dashboard-welcome .eyebrow').textContent = new Intl.DateTimeFormat('es-HN', { weekday: 'long' }).format(new Date()).toUpperCase() + ' · GLAM STUDIO';
document.querySelector('#welcomeDate').textContent = new Intl.DateTimeFormat('es-HN', { day: 'numeric', month: 'long', year: 'numeric' }).format(new Date());

async function loadDashboard() {
  const now = new Date();
  const date = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
  try {
    const [clients, services, stylists, report] = await Promise.all([
      api.get('/clientes'), api.get('/servicios'), api.get('/estilistas'), api.get(`/reportes/citas-del-dia?fecha=${date}`)
    ]);
    const stats = document.querySelectorAll('.stat-value');
    stats[0].textContent = clients.length;
    stats[1].textContent = services.filter((item) => item.activo).length;
    stats[2].textContent = stylists.filter((item) => item.activo).length;
    stats[3].textContent = report.cantidadCitas;
    const appointments = document.querySelector('#todayAppointments');
    if (!report.citas?.length) {
      appointments.innerHTML = emptyState('No hay citas para hoy');
      return;
    }
    const escapeHtml = (value = '') => String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]);
    appointments.innerHTML = report.citas.slice(0, 5).map((appointment) => {
      const clientName = appointment.cliente || 'Cliente';
      const initials = clientName.split(' ').map((part) => part[0]).slice(0, 2).join('').toUpperCase();
      return `<div class="appointment-row"><span class="appointment-time">${escapeHtml(String(appointment.horaInicio).slice(0, 5))}</span><div class="person-cell"><span class="person-avatar">${escapeHtml(initials)}</span><div><strong>${escapeHtml(clientName)}</strong><span class="appointment-service">${escapeHtml(appointment.estilista || 'Estilista')} · ${escapeHtml(appointment.estado)}</span></div></div><strong class="muted">${money(appointment.total)}</strong></div>`;
    }).join('');
  } catch (error) {
    document.querySelector('#todayAppointments').innerHTML = emptyState('No se pudo cargar la agenda');
    showToast(error.message, 'error');
  }
}
loadDashboard();