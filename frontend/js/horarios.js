import { api } from './api.js';
import { renderShell, showToast, confirmDelete, setLoading, emptyState, validateForm, bindFieldValidation, weekdayNames } from './ui.js';

renderShell('horarios.html', 'Horarios', 'Organiza la disponibilidad semanal de cada estilista.');
const body = document.querySelector('#pageBody');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="newSchedule"><span aria-hidden="true">＋</span> Nuevo horario</button>';
body.innerHTML = `
  <section class="panel table-panel"><div class="table-toolbar"><div><div class="toolbar-note">Disponibilidad semanal</div><div class="form-hint">Selecciona una estilista para consultar su agenda.</div></div><select class="form-select filter-select" id="stylistFilter" aria-label="Seleccionar estilista"><option value="">Selecciona estilista</option></select></div><div id="scheduleList"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando horarios...</span></div></div><div class="table-footer" id="scheduleCount"></div></section>
  <div class="modal fade" id="scheduleModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="scheduleForm" novalidate><div class="modal-header"><h2 class="modal-title" id="scheduleModalTitle">Nuevo horario</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="id"><div class="form-grid"><div class="form-span"><label class="form-label" for="scheduleStylist">Estilista</label><select class="form-select" id="scheduleStylist" name="estilistaId"><option value="">Selecciona una estilista</option></select><small class="field-error" data-error-for="estilistaId"></small></div><div class="form-span"><label class="form-label" for="scheduleDay">Día de la semana</label><select class="form-select" id="scheduleDay" name="diaSemana"><option value="">Selecciona un día</option>${weekdayNames().map((day) => `<option value="${day}">${day}</option>`).join('')}</select><small class="field-error" data-error-for="diaSemana"></small></div><div><label class="form-label" for="scheduleStart">Hora de inicio</label><input class="form-control" id="scheduleStart" name="horaInicio" type="time"><small class="field-error" data-error-for="horaInicio"></small></div><div><label class="form-label" for="scheduleEnd">Hora de fin</label><input class="form-control" id="scheduleEnd" name="horaFin" type="time"><small class="field-error" data-error-for="horaFin"></small></div></div></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="saveSchedule">Guardar horario</button></div></form></div></div></div>`;

const form = document.querySelector('#scheduleForm');
const modal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#scheduleModal'));
const rules = { estilistaId: { required: true }, diaSemana: { required: true }, horaInicio: { required: true }, horaFin: { required: true, endAfter: 'horaInicio' } };
bindFieldValidation(form, rules);
let stylists = [];
let schedules = [];
const weekDays = weekdayNames();

function escapeHtml(value = '') { return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]); }
function clearForm() { form.querySelectorAll('.field-error').forEach((item) => { item.textContent = ''; }); form.querySelectorAll('.is-invalid').forEach((item) => item.classList.remove('is-invalid')); }
function timeValue(value) { return String(value || '').slice(0, 5); }

function renderSchedules() {
  const container = document.querySelector('#scheduleList');
  const stylistId = Number(document.querySelector('#stylistFilter').value);
  const stylistSchedules = schedules.filter((schedule) => schedule.estilistaId === stylistId);
  if (!stylistId) { container.innerHTML = emptyState(stylists.length ? 'Selecciona una estilista' : 'Registra una estilista para comenzar'); document.querySelector('#scheduleCount').textContent = ''; return; }
  if (!stylistSchedules.length) { container.innerHTML = emptyState('Aún no hay horarios registrados'); document.querySelector('#scheduleCount').textContent = '0 horarios'; return; }
  const orderedSchedules = stylistSchedules.slice().sort((first, second) => weekDays.indexOf(first.diaSemana) - weekDays.indexOf(second.diaSemana) || first.horaInicio.localeCompare(second.horaInicio));
  container.innerHTML = `<div>${orderedSchedules.map((schedule) => `<div class="schedule-day"><strong>${escapeHtml(schedule.diaSemana)}</strong><div class="day-hours"><span>${timeValue(schedule.horaInicio)}</span><span>—</span><span>${timeValue(schedule.horaFin)}</span></div><div class="schedule-actions"><button class="icon-btn" data-edit="${schedule.id}" title="Editar horario" aria-label="Editar horario del ${escapeHtml(schedule.diaSemana)}">✎</button><button class="icon-btn delete" data-delete="${schedule.id}" title="Eliminar horario" aria-label="Eliminar horario del ${escapeHtml(schedule.diaSemana)}">×</button></div></div>`).join('')}</div>`;
  document.querySelector('#scheduleCount').textContent = `${orderedSchedules.length} ${orderedSchedules.length === 1 ? 'bloque horario' : 'bloques horarios'} · ${stylists.find((stylist) => stylist.id === stylistId)?.nombre || ''}`;
}

async function loadData() {
  const container = document.querySelector('#scheduleList'); setLoading(container, true);
  try {
    const selectedStylist = document.querySelector('#stylistFilter').value;
    [stylists, schedules] = await Promise.all([api.get('/estilistas'), api.get('/horarios')]);
    const options = stylists.map((stylist) => `<option value="${stylist.id}">${escapeHtml(stylist.nombre)}</option>`).join('');
    const stylistFilter = document.querySelector('#stylistFilter');
    const stylistSelect = document.querySelector('#scheduleStylist');
    stylistFilter.innerHTML = `<option value="">Selecciona estilista</option>${options}`;
    stylistSelect.innerHTML = `<option value="">Selecciona una estilista</option>${options}`;
    stylistFilter.value = selectedStylist;
    renderSchedules();
  } catch (error) { container.innerHTML = emptyState('No se pudieron cargar los horarios'); showToast(error.message, 'error'); }
}

document.querySelector('#stylistFilter').addEventListener('change', renderSchedules);
document.querySelector('#newSchedule').addEventListener('click', () => {
  if (!stylists.length) { showToast('Primero registra una estilista.', 'error'); return; }
  form.reset(); form.elements.namedItem('id').value = ''; form.elements.namedItem('estilistaId').value = document.querySelector('#stylistFilter').value || String(stylists[0].id); clearForm(); document.querySelector('#scheduleModalTitle').textContent = 'Nuevo horario'; modal.show();
});

form.addEventListener('submit', async (event) => {
  event.preventDefault(); if (!validateForm(form, rules)) return;
  const data = Object.fromEntries(new FormData(form)); const id = data.id;
  const payload = { estilistaId: Number(data.estilistaId), diaSemana: data.diaSemana, horaInicio: `${data.horaInicio}:00`, horaFin: `${data.horaFin}:00` };
  const button = document.querySelector('#saveSchedule'); button.disabled = true;
  try { if (id) await api.put(`/horarios/${id}`, payload); else await api.post('/horarios', payload); modal.hide(); document.querySelector('#stylistFilter').value = String(payload.estilistaId); showToast(id ? 'Horario actualizado correctamente.' : 'Horario registrado correctamente.'); await loadData(); }
  catch (error) { showToast(error.message, 'error'); }
  finally { button.disabled = false; }
});

document.querySelector('#scheduleList').addEventListener('click', async (event) => {
  const editButton = event.target.closest('[data-edit]'); const deleteButton = event.target.closest('[data-delete]');
  if (editButton) {
    const schedule = schedules.find((item) => item.id === Number(editButton.dataset.edit)); if (!schedule) return;
    form.elements.namedItem('id').value = schedule.id; form.elements.namedItem('estilistaId').value = schedule.estilistaId; form.elements.namedItem('diaSemana').value = schedule.diaSemana; form.elements.namedItem('horaInicio').value = timeValue(schedule.horaInicio); form.elements.namedItem('horaFin').value = timeValue(schedule.horaFin);
    clearForm(); document.querySelector('#scheduleModalTitle').textContent = 'Editar horario'; modal.show();
  }
  if (deleteButton) {
    const schedule = schedules.find((item) => item.id === Number(deleteButton.dataset.delete)); if (!schedule || !await confirmDelete(`el horario del ${schedule.diaSemana}`)) return;
    try { await api.delete(`/horarios/${schedule.id}`); showToast('Horario eliminado correctamente.'); await loadData(); } catch (error) { showToast(error.message, 'error'); }
  }
});

loadData();