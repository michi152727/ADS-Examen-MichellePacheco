import { api } from './api.js';
import { renderShell, money, formatearDuracion, showToast, confirmDelete, setLoading, emptyState, validateForm, bindFieldValidation } from './ui.js';

renderShell('servicios.html', 'Servicios', 'Cuida tu catálogo: tratamientos, duración y precios.');
const body = document.querySelector('#pageBody');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="newService"><span aria-hidden="true">＋</span> Nuevo servicio</button>';
body.innerHTML = `
  <section class="panel table-panel"><div class="table-toolbar"><div class="toolbar-note">Catálogo de tratamientos</div><select class="form-select filter-select" id="categoryFilter" aria-label="Filtrar por categoría"><option value="">Todas las categorías</option></select></div><div id="serviceTable"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando servicios...</span></div></div><div class="table-footer" id="serviceCount"></div></section>
  <div class="modal fade" id="serviceModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="serviceForm" novalidate><div class="modal-header"><h2 class="modal-title" id="serviceModalTitle">Nuevo servicio</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="id"><div class="form-grid"><div class="form-span"><label class="form-label" for="serviceName">Nombre</label><input class="form-control" id="serviceName" name="nombre" maxlength="150"><small class="field-error" data-error-for="nombre"></small></div><div class="form-span"><label class="form-label" for="serviceDescription">Descripción</label><textarea class="form-control" id="serviceDescription" name="descripcion" maxlength="500" rows="2"></textarea><small class="field-error" data-error-for="descripcion"></small></div><div><label class="form-label" for="serviceCategory">Categoría</label><select class="form-select" id="serviceCategory" name="categoriaServicioId"><option value="">Selecciona una categoría</option></select><small class="field-error" data-error-for="categoriaServicioId"></small></div><div><label class="form-label" for="serviceDuration">Duración (minutos)</label><input class="form-control" id="serviceDuration" name="duracionMinutos" type="number" min="1" max="1440" step="1"><small class="field-error" data-error-for="duracionMinutos"></small></div><div><label class="form-label" for="servicePrice">Precio (L)</label><input class="form-control" id="servicePrice" name="precio" type="number" min="0.01" step="0.01"><small class="field-error" data-error-for="precio"></small></div><div class="d-flex align-items-center pt-3"><div class="form-check form-switch"><input class="form-check-input" type="checkbox" role="switch" id="serviceActive" name="activo" checked><label class="form-check-label form-label mb-0" for="serviceActive">Servicio activo</label></div></div></div></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="saveService">Guardar servicio</button></div></form></div></div></div>`;

const form = document.querySelector('#serviceForm');
const modal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#serviceModal'));
const rules = { nombre: { required: true }, categoriaServicioId: { required: true }, duracionMinutos: { required: true, min: 1, max: 1440, integer: true }, precio: { required: true, positive: true } };
bindFieldValidation(form, rules);
let services = [];
let categories = [];

function escapeHtml(value = '') { return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]); }

function renderServices() {
  const selectedCategory = document.querySelector('#categoryFilter').value;
  const visible = selectedCategory ? services.filter((service) => String(service.categoriaServicioId) === selectedCategory) : services;
  const container = document.querySelector('#serviceTable');
  if (!visible.length) {
    container.innerHTML = emptyState(services.length ? 'No hay servicios en esta categoría' : 'Aún no hay servicios registrados');
    document.querySelector('#serviceCount').textContent = '0 servicios';
    return;
  }
  container.innerHTML = `<div class="table-responsive"><table class="table"><thead><tr><th>SERVICIO</th><th>CATEGORÍA</th><th>DURACIÓN</th><th>PRECIO</th><th>ESTADO</th><th></th></tr></thead><tbody>${visible.map((service) => `<tr><td><div class="person-cell"><span class="person-avatar">✳</span><div><strong>${escapeHtml(service.nombre)}</strong><small>${escapeHtml(service.descripcion || 'Sin descripción')}</small></div></div></td><td>${escapeHtml(service.categoriaServicio || categories.find((category) => category.id === service.categoriaServicioId)?.nombre || '—')}</td><td>${formatearDuracion(service.duracionMinutos)}</td><td><strong>${money(service.precio)}</strong></td><td><span class="status-pill ${service.activo ? 'status-active' : 'status-inactive'}">${service.activo ? 'Activo' : 'Inactivo'}</span></td><td><div class="table-actions"><button class="icon-btn" data-edit="${service.id}" title="Editar" aria-label="Editar ${escapeHtml(service.nombre)}">✎</button><button class="icon-btn delete" data-delete="${service.id}" title="Eliminar" aria-label="Eliminar ${escapeHtml(service.nombre)}">×</button></div></td></tr>`).join('')}</tbody></table></div>`;
  document.querySelector('#serviceCount').textContent = `${visible.length} ${visible.length === 1 ? 'servicio' : 'servicios'}`;
}

async function loadData() {
  const container = document.querySelector('#serviceTable');
  setLoading(container, true);
  try {
    const categoryFilter = document.querySelector('#categoryFilter');
    const categorySelect = document.querySelector('#serviceCategory');
    const selectedCategory = categoryFilter.value;
    [services, categories] = await Promise.all([api.get('/servicios'), api.get('/categorias-servicio')]);
    const categoryOptions = categories.map((category) => `<option value="${category.id}">${escapeHtml(category.nombre)}</option>`).join('');
    categoryFilter.innerHTML = `<option value="">Todas las categorías</option>${categoryOptions}`;
    categorySelect.innerHTML = `<option value="">Selecciona una categoría</option>${categoryOptions}`;
    categoryFilter.value = selectedCategory;
    renderServices();
  } catch (error) { container.innerHTML = emptyState('No se pudo cargar el catálogo'); showToast(error.message, 'error'); }
}

function clearForm() { form.querySelectorAll('.field-error').forEach((item) => { item.textContent = ''; }); form.querySelectorAll('.is-invalid').forEach((item) => item.classList.remove('is-invalid')); }
document.querySelector('#categoryFilter').addEventListener('change', renderServices);
document.querySelector('#newService').addEventListener('click', () => { form.reset(); form.elements.namedItem('id').value = ''; document.querySelector('#serviceActive').checked = true; clearForm(); document.querySelector('#serviceModalTitle').textContent = 'Nuevo servicio'; modal.show(); });

form.addEventListener('submit', async (event) => {
  event.preventDefault();
  if (!validateForm(form, rules)) return;
  const data = Object.fromEntries(new FormData(form));
  const id = data.id;
  const payload = { nombre: data.nombre.trim(), descripcion: data.descripcion.trim() || null, duracionMinutos: Number(data.duracionMinutos), precio: Number(data.precio), activo: document.querySelector('#serviceActive').checked, categoriaServicioId: Number(data.categoriaServicioId) };
  const button = document.querySelector('#saveService'); button.disabled = true;
  try { if (id) await api.put(`/servicios/${id}`, payload); else await api.post('/servicios', payload); modal.hide(); showToast(id ? 'Servicio actualizado correctamente.' : 'Servicio creado correctamente.'); await loadData(); }
  catch (error) { showToast(error.message, 'error'); }
  finally { button.disabled = false; }
});

document.querySelector('#serviceTable').addEventListener('click', async (event) => {
  const editButton = event.target.closest('[data-edit]'); const deleteButton = event.target.closest('[data-delete]');
  if (editButton) {
    const service = services.find((item) => item.id === Number(editButton.dataset.edit)); if (!service) return;
    form.elements.namedItem('id').value = service.id; form.elements.namedItem('nombre').value = service.nombre; form.elements.namedItem('descripcion').value = service.descripcion || '';
    form.elements.namedItem('categoriaServicioId').value = service.categoriaServicioId; form.elements.namedItem('duracionMinutos').value = service.duracionMinutos; form.elements.namedItem('precio').value = service.precio; document.querySelector('#serviceActive').checked = service.activo;
    clearForm(); document.querySelector('#serviceModalTitle').textContent = 'Editar servicio'; modal.show();
  }
  if (deleteButton) {
    const service = services.find((item) => item.id === Number(deleteButton.dataset.delete)); if (!service || !await confirmDelete(`el servicio ${service.nombre}`)) return;
    try { await api.delete(`/servicios/${service.id}`); showToast('Servicio eliminado correctamente.'); await loadData(); } catch (error) { showToast(error.message, 'error'); }
  }
});

loadData();