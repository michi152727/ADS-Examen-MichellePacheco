import { api } from './api.js';
import { renderShell, money, formatDate, formatearDuracion, showToast, confirmDelete, setLoading, emptyState } from './ui.js';

const states = ['Pendiente', 'Confirmada', 'EnProceso', 'Completada', 'Cancelada'];
const stateLabels = { Pendiente: 'Pendiente', Confirmada: 'Confirmada', EnProceso: 'En proceso', Completada: 'Completada', Cancelada: 'Cancelada' };

renderShell('citas.html', 'Citas', 'Agenda, consulta y administra las citas de tu estudio.');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="newAppointment"><span aria-hidden="true">＋</span> Nueva cita</button>';
document.querySelector('#pageBody').innerHTML = `
  <section class="panel table-panel"><div class="appointment-filters"><input class="form-control" id="filterDate" type="date" aria-label="Filtrar por fecha"><select class="form-select" id="filterStylist" aria-label="Filtrar por estilista"><option value="">Todas las estilistas</option></select><select class="form-select" id="filterState" aria-label="Filtrar por estado"><option value="">Todos los estados</option><option>Pendiente</option><option>Confirmada</option><option>EnProceso</option><option>Completada</option><option>Cancelada</option></select><select class="form-select" id="filterClient" aria-label="Filtrar por cliente"><option value="">Todos los clientes</option></select><input class="form-control" id="searchClient" type="search" placeholder="Buscar cliente por nombre" aria-label="Buscar por nombre de cliente"></div><div id="appointmentTable"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando citas...</span></div></div><div class="table-footer" id="appointmentCount"></div></section>
  <div class="modal fade" id="appointmentModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="appointmentForm" novalidate><div class="modal-header"><h2 class="modal-title" id="appointmentModalTitle">Nueva cita</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="id"><div class="form-grid"><div><label class="form-label" for="appointmentClient">Cliente</label><select class="form-select" id="appointmentClient" name="clienteId"><option value="">Selecciona un cliente</option></select><small class="field-error" data-error-for="clienteId"></small></div><div><label class="form-label" for="appointmentStylist">Estilista</label><select class="form-select" id="appointmentStylist" name="estilistaId"><option value="">Selecciona una estilista</option></select><small class="field-error" data-error-for="estilistaId"></small></div><div><label class="form-label" for="appointmentState">Estado</label><select class="form-select" id="appointmentState" name="estado">${states.map((state) => `<option value="${state}">${stateLabels[state]}</option>`).join('')}</select></div><div class="form-span"><label class="form-label">Servicios</label><div class="service-picker" id="appointmentServices"><div class="form-hint">Cargando servicios...</div></div><small class="field-error" data-error-for="detalles"></small></div><div><label class="form-label" for="appointmentDate">Fecha</label><input class="form-control" id="appointmentDate" name="fecha" type="date"><small class="field-error" data-error-for="fecha"></small></div><div><label class="form-label" for="appointmentTime">Hora de inicio</label><input class="form-control" id="appointmentTime" name="horaInicio" type="time"><small class="field-error" data-error-for="horaInicio"></small></div><div class="form-span"><label class="form-label" for="appointmentNotes">Observaciones</label><textarea class="form-control" id="appointmentNotes" name="observaciones" maxlength="500" rows="2"></textarea></div></div><section class="appointment-summary" aria-live="polite"><div><span>Subtotal</span><strong id="summarySubtotal">L 0.00</strong></div><div><span>ISV (15%)</span><strong id="summaryTax">L 0.00</strong></div><div class="summary-total"><span>TOTAL A PAGAR</span><strong id="summaryTotal">L 0.00</strong></div><small>El total final lo confirma el backend según los servicios seleccionados.</small></section></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="saveAppointment">Guardar cita</button></div></form></div></div></div>
  <div class="modal fade" id="appointmentDetailModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><div class="modal-header"><h2 class="modal-title">Detalle de la cita</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body" id="appointmentDetail"></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cerrar</button></div></div></div></div>
  <div class="modal fade" id="paymentModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="paymentForm" novalidate><div class="modal-header"><h2 class="modal-title">Registrar cobro</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="citaId"><div class="mb-3"><label class="form-label" for="paymentMethod">Método de pago</label><select class="form-select" id="paymentMethod" name="metodo"><option value="Efectivo">Efectivo</option><option value="Transferencia">Transferencia</option><option value="Tarjeta">Tarjeta</option></select></div><div><label class="form-label" for="paymentAmount">Monto (L)</label><input class="form-control" id="paymentAmount" name="monto" type="number" min="0.01" step="0.01" readonly></div><small class="field-error" data-error-for="monto"></small><div class="form-hint mt-2">Se registrará el pago completo de la cita.</div></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="savePayment">Confirmar cobro</button></div></form></div></div></div>`;

const appointmentForm = document.querySelector('#appointmentForm');
const paymentForm = document.querySelector('#paymentForm');
const appointmentModal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#appointmentModal'));
const detailModal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#appointmentDetailModal'));
const paymentModal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#paymentModal'));
let clients = [];
let stylists = [];
let services = [];
let appointments = [];
let requestSequence = 0;
let searchTimer;

function escapeHtml(value = '') { return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]); }
function initials(value = '') { return value.split(/\s+/).slice(0, 2).map((part) => part[0] || '').join('').toUpperCase() || 'GS'; }
function dateOnly(value) { return String(value || '').slice(0, 10); }
function timeOnly(value) { return String(value || '').slice(0, 5); }
function stateClass(value) { return `appointment-state-${String(value || '').toLowerCase()}`; }
function selectedDetails() { return [...document.querySelectorAll('.service-quantity')].filter((input) => Number(input.value) > 0).map((input) => ({ servicioId: Number(input.dataset.serviceId), cantidad: Number(input.value) })); }

function updateSummary() {
  const subtotal = selectedDetails().reduce((sum, detail) => {
    const service = services.find((item) => item.id === detail.servicioId);
    return sum + (Number(service?.precio || 0) * detail.cantidad);
  }, 0);
  const tax = Math.round((subtotal * 0.15 + Number.EPSILON) * 100) / 100;
  document.querySelector('#summarySubtotal').textContent = money(subtotal);
  document.querySelector('#summaryTax').textContent = money(tax);
  document.querySelector('#summaryTotal').textContent = money(subtotal + tax);
}

function renderServicePicker(existing = []) {
  const picker = document.querySelector('#appointmentServices');
  if (!services.length) { picker.innerHTML = '<div class="form-hint">No hay servicios activos disponibles.</div>'; return; }
  picker.innerHTML = services.filter((service) => service.activo).map((service) => {
    const selected = existing.find((detail) => detail.servicioId === service.id);
    return `<label class="service-choice"><span><strong>${escapeHtml(service.nombre)}</strong><small>${formatearDuracion(service.duracionMinutos)} · ${money(service.precio)}</small></span><input class="form-control service-quantity" type="number" min="0" max="100" step="1" value="${selected?.cantidad || 0}" aria-label="Cantidad de ${escapeHtml(service.nombre)}" data-service-id="${service.id}"></label>`;
  }).join('');
  picker.querySelectorAll('.service-quantity').forEach((input) => input.addEventListener('input', updateSummary));
  updateSummary();
}

function renderAppointments() {
  const nameQuery = document.querySelector('#searchClient').value.trim().toLocaleLowerCase('es-HN');
  const visible = appointments.filter((appointment) => !nameQuery || (appointment.cliente || '').toLocaleLowerCase('es-HN').includes(nameQuery));
  const container = document.querySelector('#appointmentTable');
  if (!visible.length) {
    container.innerHTML = emptyState(appointments.length && nameQuery ? 'No hay coincidencias por nombre' : 'Aún no hay citas registradas');
    document.querySelector('#appointmentCount').textContent = '0 citas';
    return;
  }
  container.innerHTML = `<div class="table-responsive"><table class="table appointment-table"><thead><tr><th>CLIENTE</th><th>SERVICIOS</th><th>ESTILISTA</th><th>FECHA Y HORA</th><th>TOTAL</th><th>ESTADO</th><th>ACCIONES</th></tr></thead><tbody>${visible.map((appointment) => {
    const serviceSummary = (appointment.detalles || []).map((detail) => `${detail.cantidad > 1 ? `${detail.cantidad} × ` : ''}${escapeHtml(detail.servicio || 'Servicio')}`).join(', ') || '—';
    return `<tr><td><div class="person-cell"><span class="person-avatar">${initials(appointment.cliente)}</span><div><strong>${escapeHtml(appointment.cliente || 'Cliente')}</strong><small>#${appointment.id}</small></div></div></td><td class="appointment-services-cell">${serviceSummary}</td><td>${escapeHtml(appointment.estilista || '—')}</td><td>${formatDate(appointment.fecha)}<small class="table-subline">${timeOnly(appointment.horaInicio)}</small></td><td><strong>${money(appointment.total)}</strong></td><td><span class="appointment-state ${stateClass(appointment.estado)}">${stateLabels[appointment.estado] || escapeHtml(appointment.estado)}</span></td><td><div class="table-actions"><button class="icon-btn" data-view="${appointment.id}" title="Ver detalle" aria-label="Ver cita ${appointment.id}">⌕</button>${!appointment.pago && appointment.estado !== 'Cancelada' ? `<button class="icon-btn pay-action" data-pay="${appointment.id}" title="Cobrar" aria-label="Cobrar cita ${appointment.id}">$</button>` : ''}${!appointment.pago && appointment.estado !== 'Cancelada' ? `<button class="icon-btn" data-edit="${appointment.id}" title="Editar" aria-label="Editar cita ${appointment.id}">✎</button>` : ''}${appointment.estado !== 'Cancelada' ? `<button class="icon-btn delete" data-cancel="${appointment.id}" title="Cancelar cita" aria-label="Cancelar cita ${appointment.id}">×</button>` : ''}</div></td></tr>`;
  }).join('')}</tbody></table></div>`;
  document.querySelector('#appointmentCount').textContent = `${visible.length} ${visible.length === 1 ? 'cita' : 'citas'}`;
}

async function loadAppointments() {
  const sequence = ++requestSequence;
  const container = document.querySelector('#appointmentTable');
  setLoading(container, true);
  const params = new URLSearchParams();
  for (const [field, parameter] of [['filterDate', 'fecha'], ['filterStylist', 'estilistaId'], ['filterState', 'estado'], ['filterClient', 'clienteId']]) {
    const value = document.querySelector(`#${field}`).value;
    if (value) params.set(parameter, value);
  }
  try {
    appointments = await api.get(`/citas${params.size ? `?${params}` : ''}`);
    if (sequence !== requestSequence) return;
    renderAppointments();
  } catch (error) {
    if (sequence !== requestSequence) return;
    container.innerHTML = emptyState('No se pudieron cargar las citas');
    showToast(error.message, 'error');
  }
}

function renderReferenceOptions() {
  const clientOptions = clients.map((client) => `<option value="${client.id}">${escapeHtml(client.nombre)}</option>`).join('');
  const stylistOptions = stylists.filter((stylist) => stylist.activo).map((stylist) => `<option value="${stylist.id}">${escapeHtml(stylist.nombre)}</option>`).join('');
  document.querySelector('#filterClient').insertAdjacentHTML('beforeend', clientOptions);
  document.querySelector('#appointmentClient').insertAdjacentHTML('beforeend', clientOptions);
  document.querySelector('#filterStylist').insertAdjacentHTML('beforeend', stylistOptions);
  document.querySelector('#appointmentStylist').insertAdjacentHTML('beforeend', stylistOptions);
}

async function loadReferences() {
  try {
    [clients, stylists, services] = await Promise.all([api.get('/clientes'), api.get('/estilistas'), api.get('/servicios')]);
    renderReferenceOptions();
    renderServicePicker();
    await loadAppointments();
  } catch (error) {
    document.querySelector('#appointmentTable').innerHTML = emptyState('No se pudieron cargar los datos de agenda');
    showToast(error.message, 'error');
  }
}

function resetAppointmentForm() {
  appointmentForm.reset();
  appointmentForm.elements.namedItem('id').value = '';
  appointmentForm.querySelectorAll('.field-error').forEach((error) => { error.textContent = ''; });
  appointmentForm.querySelectorAll('.is-invalid').forEach((field) => field.classList.remove('is-invalid'));
  renderServicePicker();
}

function validateAppointment() {
  appointmentForm.querySelectorAll('.field-error').forEach((error) => { error.textContent = ''; });
  appointmentForm.querySelectorAll('.is-invalid').forEach((field) => field.classList.remove('is-invalid'));
  let valid = true;
  for (const name of ['clienteId', 'estilistaId', 'fecha', 'horaInicio']) {
    const field = appointmentForm.elements.namedItem(name);
    if (!field.value) {
      field.classList.add('is-invalid');
      appointmentForm.querySelector(`[data-error-for="${name}"]`).textContent = 'Este campo es obligatorio.';
      valid = false;
    }
  }
  if (!selectedDetails().length) {
    appointmentForm.querySelector('[data-error-for="detalles"]').textContent = 'Selecciona al menos un servicio y una cantidad.';
    valid = false;
  }
  for (const input of document.querySelectorAll('.service-quantity')) {
    if (Number(input.value) < 0 || Number(input.value) > 100 || !Number.isInteger(Number(input.value))) {
      input.classList.add('is-invalid');
      appointmentForm.querySelector('[data-error-for="detalles"]').textContent = 'La cantidad debe ser un número entero entre 0 y 100.';
      valid = false;
    }
  }
  return valid;
}

document.querySelector('#newAppointment').addEventListener('click', () => {
  if (!clients.length || !stylists.some((stylist) => stylist.activo) || !services.some((service) => service.activo)) {
    showToast('Para agendar necesitas clientes, estilistas activas y servicios activos.', 'error');
    return;
  }
  resetAppointmentForm();
  document.querySelector('#appointmentModalTitle').textContent = 'Nueva cita';
  appointmentModal.show();
});

document.querySelector('#appointmentForm').addEventListener('input', (event) => {
  if (event.target.name) {
    const error = appointmentForm.querySelector(`[data-error-for="${event.target.name}"]`);
    if (error) error.textContent = '';
    event.target.classList.remove('is-invalid');
  }
});

appointmentForm.addEventListener('submit', async (event) => {
  event.preventDefault();
  if (!validateAppointment()) return;
  const data = Object.fromEntries(new FormData(appointmentForm));
  const id = data.id;
  const payload = {
    clienteId: Number(data.clienteId),
    estilistaId: Number(data.estilistaId),
    fecha: data.fecha,
    horaInicio: `${data.horaInicio}:00`,
    estado: data.estado || 'Pendiente',
    observaciones: data.observaciones.trim() || null,
    detalles: selectedDetails()
  };
  const button = document.querySelector('#saveAppointment');
  button.disabled = true;
  try {
    if (id) await api.put(`/citas/${id}`, payload); else await api.post('/citas', payload);
    appointmentModal.hide();
    showToast(id ? 'Cita actualizada correctamente.' : 'Cita agendada correctamente.');
    await loadAppointments();
  } catch (error) {
    const message = error.message;
    showToast(message, 'error');
  } finally { button.disabled = false; }
});

function showAppointmentDetail(appointment) {
  const detail = document.querySelector('#appointmentDetail');
  const serviceDetails = (appointment.detalles || []).map((item) => {
    const service = services.find((entry) => entry.id === item.servicioId);
    const duration = service ? ` · ${formatearDuracion(service.duracionMinutos)}` : '';
    return `${escapeHtml(item.servicio || 'Servicio')} × ${item.cantidad}${duration} <span>${money(item.subtotal)}</span>`;
  }).join('<br>') || '—';
  detail.innerHTML = `<div class="detail-heading"><span class="appointment-state ${stateClass(appointment.estado)}">${stateLabels[appointment.estado] || escapeHtml(appointment.estado)}</span><strong>#${appointment.id}</strong></div><dl class="appointment-detail-list"><div><dt>Cliente</dt><dd>${escapeHtml(appointment.cliente || '—')}</dd></div><div><dt>Estilista</dt><dd>${escapeHtml(appointment.estilista || '—')}</dd></div><div><dt>Fecha y hora</dt><dd>${formatDate(appointment.fecha)} · ${timeOnly(appointment.horaInicio)}–${timeOnly(appointment.horaFin)}</dd></div><div><dt>Servicios</dt><dd>${serviceDetails}</dd></div><div><dt>Subtotal</dt><dd>${money(appointment.subtotal)}</dd></div><div><dt>ISV</dt><dd>${money(appointment.isv)}</dd></div><div class="detail-total"><dt>Total</dt><dd>${money(appointment.total)}</dd></div>${appointment.pago ? `<div><dt>Pago</dt><dd>${escapeHtml(appointment.pago.metodo)} · ${money(appointment.pago.monto)}${appointment.pago.esAnticipo ? ' · Anticipo' : ''}</dd></div>` : '<div><dt>Pago</dt><dd>Pendiente</dd></div>'}${appointment.observaciones ? `<div><dt>Observaciones</dt><dd>${escapeHtml(appointment.observaciones)}</dd></div>` : ''}</dl>`;
  detailModal.show();
}

function openEdit(appointment) {
  resetAppointmentForm();
  appointmentForm.elements.namedItem('id').value = appointment.id;
  appointmentForm.elements.namedItem('clienteId').value = appointment.clienteId;
  appointmentForm.elements.namedItem('estilistaId').value = appointment.estilistaId;
  appointmentForm.elements.namedItem('estado').value = appointment.estado;
  appointmentForm.elements.namedItem('fecha').value = dateOnly(appointment.fecha);
  appointmentForm.elements.namedItem('horaInicio').value = timeOnly(appointment.horaInicio);
  appointmentForm.elements.namedItem('observaciones').value = appointment.observaciones || '';
  renderServicePicker((appointment.detalles || []).map((item) => ({ servicioId: item.servicioId, cantidad: item.cantidad })));
  document.querySelector('#appointmentModalTitle').textContent = 'Editar cita';
  appointmentModal.show();
}

function openPayment(appointment) {
  paymentForm.reset();
  paymentForm.elements.namedItem('citaId').value = appointment.id;
  paymentForm.elements.namedItem('monto').value = Number(appointment.total).toFixed(2);
  paymentModal.show();
}

async function confirmCancellation(appointment) {
  const modalElement = document.querySelector('#confirmModal');
  const title = modalElement.querySelector('.modal-title');
  const label = modalElement.querySelector('[data-confirm-label]');
  const action = modalElement.querySelector('[data-confirm-action]');
  const body = modalElement.querySelector('.modal-body');
  const originalTitle = title.textContent;
  const originalAction = action.textContent;
  const firstText = body.childNodes[0];
  const lastText = body.childNodes[2];
  const originalFirstText = firstText.nodeValue;
  const originalLastText = lastText.nodeValue;
  title.textContent = 'Cancelar cita';
  firstText.nodeValue = '¿Deseas cancelar ';
  lastText.nodeValue = '? La cita permanecerá en el historial.';
  label.textContent = `la cita de ${appointment.cliente || 'la clienta'} del ${formatDate(appointment.fecha)}`;
  action.textContent = 'Cancelar cita';
  const confirmed = await confirmDelete(`la cita de ${appointment.cliente || 'la clienta'} del ${formatDate(appointment.fecha)}`);
  title.textContent = originalTitle;
  firstText.nodeValue = originalFirstText;
  lastText.nodeValue = originalLastText;
  action.textContent = originalAction;
  return confirmed;
}

document.querySelector('#appointmentTable').addEventListener('click', async (event) => {
  const button = event.target.closest('[data-view], [data-edit], [data-pay], [data-cancel]');
  if (!button) return;
  const appointment = appointments.find((item) => item.id === Number(button.dataset.view || button.dataset.edit || button.dataset.pay || button.dataset.cancel));
  if (!appointment) return;
  if (button.hasAttribute('data-view')) showAppointmentDetail(appointment);
  if (button.hasAttribute('data-edit')) openEdit(appointment);
  if (button.hasAttribute('data-pay')) openPayment(appointment);
  if (button.hasAttribute('data-cancel')) {
    if (!await confirmCancellation(appointment)) return;
    const payload = { clienteId: appointment.clienteId, estilistaId: appointment.estilistaId, fecha: dateOnly(appointment.fecha), horaInicio: `${timeOnly(appointment.horaInicio)}:00`, estado: 'Cancelada', observaciones: appointment.observaciones || null, detalles: (appointment.detalles || []).map((item) => ({ servicioId: item.servicioId, cantidad: item.cantidad })) };
    try { await api.put(`/citas/${appointment.id}`, payload); showToast('Cita cancelada.'); await loadAppointments(); }
    catch (error) { showToast(error.message, 'error'); }
  }
});

paymentForm.addEventListener('submit', async (event) => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(paymentForm));
  const button = document.querySelector('#savePayment'); button.disabled = true;
  try {
    await api.post('/pagos', { citaId: Number(data.citaId), metodo: data.metodo, monto: Number(data.monto), fecha: new Date().toISOString(), esAnticipo: false });
    paymentModal.hide(); showToast('Cobro registrado correctamente.'); await loadAppointments();
  } catch (error) { showToast(error.message, 'error'); }
  finally { button.disabled = false; }
});

for (const id of ['filterDate', 'filterStylist', 'filterState', 'filterClient']) document.querySelector(`#${id}`).addEventListener('change', loadAppointments);
document.querySelector('#searchClient').addEventListener('input', () => { clearTimeout(searchTimer); searchTimer = setTimeout(renderAppointments, 180); });
loadReferences();