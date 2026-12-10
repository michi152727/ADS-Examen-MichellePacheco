import { api } from './api.js';
import { renderShell, showToast, confirmDelete, setLoading, emptyState, validateForm, bindFieldValidation } from './ui.js';

renderShell('estilistas.html', 'Estilistas', 'Conoce y administra el talento de Glam Studio.');
const body = document.querySelector('#pageBody');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="newStylist"><span aria-hidden="true">＋</span> Nueva estilista</button>';
body.innerHTML = `<section class="panel table-panel"><div class="table-toolbar"><div class="toolbar-note">Equipo de Glam Studio</div><div class="toolbar-note" id="stylistCount"></div></div><div class="p-3 p-md-4" id="stylistCards"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando estilistas...</span></div></div></section>
  <div class="modal fade" id="stylistModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="stylistForm" novalidate><div class="modal-header"><h2 class="modal-title" id="stylistModalTitle">Nueva estilista</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="id"><div class="form-grid"><div class="form-span"><label class="form-label" for="stylistName">Nombre completo</label><input class="form-control" id="stylistName" name="nombre" maxlength="150"><small class="field-error" data-error-for="nombre"></small></div><div class="form-span"><label class="form-label" for="stylistSpecialty">Especialidad</label><input class="form-control" id="stylistSpecialty" name="especialidad" maxlength="150" placeholder="Colorista, estilista..." ><small class="field-error" data-error-for="especialidad"></small></div><div><label class="form-label" for="stylistPhone">Teléfono</label><input class="form-control" id="stylistPhone" name="telefono" inputmode="numeric" maxlength="8"><small class="field-error" data-error-for="telefono"></small></div><div><label class="form-label" for="stylistCommission">Comisión (%)</label><input class="form-control" id="stylistCommission" name="porcentajeComision" type="number" min="0" max="100" step="0.01" value="0"><small class="field-error" data-error-for="porcentajeComision"></small></div><div class="form-span"><div class="form-check form-switch"><input class="form-check-input" type="checkbox" role="switch" id="stylistActive" name="activo" checked><label class="form-check-label form-label mb-0" for="stylistActive">Estilista activa</label></div></div></div></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="saveStylist">Guardar estilista</button></div></form></div></div></div>`;

const form = document.querySelector('#stylistForm');
const modal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#stylistModal'));
const rules = { nombre: { required: true }, especialidad: { required: true }, telefono: { required: true, phone: true }, porcentajeComision: { required: true, min: 0, max: 100 } };
bindFieldValidation(form, rules);
let stylists = [];

function escapeHtml(value = '') { return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]); }
function initials(name = '') { return name.trim().split(/\s+/).slice(0, 2).map((part) => part[0] || '').join('').toUpperCase() || 'GS'; }
function clearForm() { form.querySelectorAll('.field-error').forEach((item) => { item.textContent = ''; }); form.querySelectorAll('.is-invalid').forEach((item) => item.classList.remove('is-invalid')); }

function renderStylists() {
  const container = document.querySelector('#stylistCards');
  if (!stylists.length) { container.innerHTML = emptyState('Aún no hay estilistas registradas'); document.querySelector('#stylistCount').textContent = '0 integrantes'; return; }
  container.innerHTML = `<div class="cards-grid">${stylists.map((stylist) => `<article class="panel stylist-card"><div class="stylist-card-top"><span class="person-avatar">${initials(stylist.nombre)}</span><div class="stylist-card-actions"><button class="icon-btn" data-edit="${stylist.id}" title="Editar" aria-label="Editar ${escapeHtml(stylist.nombre)}">✎</button><button class="icon-btn delete" data-delete="${stylist.id}" title="Eliminar" aria-label="Eliminar ${escapeHtml(stylist.nombre)}">×</button></div></div><h3>${escapeHtml(stylist.nombre)}</h3><div class="stylist-specialty">${escapeHtml(stylist.especialidad)}</div><div class="stylist-meta"><span>${escapeHtml(stylist.telefono)}</span><span>${Number(stylist.porcentajeComision).toLocaleString('es-HN')}% comisión</span></div><div class="mt-3"><span class="status-pill ${stylist.activo ? 'status-active' : 'status-inactive'}">${stylist.activo ? 'Activa' : 'Inactiva'}</span></div></article>`).join('')}</div>`;
  document.querySelector('#stylistCount').textContent = `${stylists.length} ${stylists.length === 1 ? 'integrante' : 'integrantes'}`;
}

async function loadStylists() {
  const container = document.querySelector('#stylistCards'); setLoading(container, true);
  try { stylists = await api.get('/estilistas'); renderStylists(); }
  catch (error) { container.innerHTML = emptyState('No se pudo cargar el equipo'); showToast(error.message, 'error'); }
}

document.querySelector('#newStylist').addEventListener('click', () => { form.reset(); form.elements.namedItem('id').value = ''; document.querySelector('#stylistActive').checked = true; form.elements.namedItem('porcentajeComision').value = '0'; clearForm(); document.querySelector('#stylistModalTitle').textContent = 'Nueva estilista'; modal.show(); });
form.addEventListener('submit', async (event) => {
  event.preventDefault(); if (!validateForm(form, rules)) return;
  const data = Object.fromEntries(new FormData(form)); const id = data.id;
  const payload = { nombre: data.nombre.trim(), especialidad: data.especialidad.trim(), telefono: data.telefono.trim(), activo: document.querySelector('#stylistActive').checked, porcentajeComision: Number(data.porcentajeComision) };
  const button = document.querySelector('#saveStylist'); button.disabled = true;
  try { if (id) await api.put(`/estilistas/${id}`, payload); else await api.post('/estilistas', payload); modal.hide(); showToast(id ? 'Estilista actualizada correctamente.' : 'Estilista registrada correctamente.'); await loadStylists(); }
  catch (error) { showToast(error.message, 'error'); }
  finally { button.disabled = false; }
});

document.querySelector('#stylistCards').addEventListener('click', async (event) => {
  const editButton = event.target.closest('[data-edit]'); const deleteButton = event.target.closest('[data-delete]');
  if (editButton) {
    const stylist = stylists.find((item) => item.id === Number(editButton.dataset.edit)); if (!stylist) return;
    form.elements.namedItem('id').value = stylist.id; form.elements.namedItem('nombre').value = stylist.nombre; form.elements.namedItem('especialidad').value = stylist.especialidad; form.elements.namedItem('telefono').value = stylist.telefono; form.elements.namedItem('porcentajeComision').value = stylist.porcentajeComision; document.querySelector('#stylistActive').checked = stylist.activo;
    clearForm(); document.querySelector('#stylistModalTitle').textContent = 'Editar estilista'; modal.show();
  }
  if (deleteButton) {
    const stylist = stylists.find((item) => item.id === Number(deleteButton.dataset.delete)); if (!stylist || !await confirmDelete(`a ${stylist.nombre}`)) return;
    try { await api.delete(`/estilistas/${stylist.id}`); showToast('Estilista eliminada correctamente.'); await loadStylists(); } catch (error) { showToast(error.message, 'error'); }
  }
});

loadStylists();