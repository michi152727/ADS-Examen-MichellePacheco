import { api } from './api.js';
import { renderShell, formatDate, showToast, confirmDelete, setLoading, emptyState, validateForm, bindFieldValidation } from './ui.js';

renderShell('clientes.html', 'Clientes', 'Administra la información y el historial de tus clientas.');
const body = document.querySelector('#pageBody');
document.querySelector('#headingActions').innerHTML = '<button class="btn btn-wine" id="newClient"><span aria-hidden="true">＋</span> Nuevo cliente</button>';
body.innerHTML = `
  <section class="panel table-panel"><div class="table-toolbar"><div class="toolbar-note">Directorio de clientes</div><div class="search-wrap"><input class="form-control" id="clientSearch" type="search" placeholder="Buscar por nombre o teléfono" aria-label="Buscar clientes"></div></div><div id="clientTable"><div class="loading-state"><span class="spinner-border text-wine" role="status"></span><span>Cargando clientes...</span></div></div><div class="table-footer" id="clientCount"></div></section>
  <div class="modal fade" id="clientModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered modal-dialog-scrollable"><div class="modal-content"><form id="clientForm" novalidate><div class="modal-header"><h2 class="modal-title" id="clientModalTitle">Nuevo cliente</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body"><input type="hidden" name="id"><div class="form-grid"><div class="form-span"><label class="form-label" for="clientName">Nombre completo</label><input class="form-control" id="clientName" name="nombre" maxlength="150" autocomplete="name"><small class="field-error" data-error-for="nombre"></small></div><div><label class="form-label" for="clientPhone">Teléfono</label><input class="form-control" id="clientPhone" name="telefono" inputmode="numeric" maxlength="8" placeholder="99999999"><small class="field-error" data-error-for="telefono"></small></div><div><label class="form-label" for="clientEmail">Correo electrónico</label><input class="form-control" id="clientEmail" name="correo" type="email" maxlength="150" autocomplete="email"><small class="field-error" data-error-for="correo"></small></div><div><label class="form-label" for="clientBirthday">Fecha de nacimiento</label><input class="form-control" id="clientBirthday" name="fechaNacimiento" type="date"><small class="field-error" data-error-for="fechaNacimiento"></small></div><div class="form-span"><label class="form-label" for="clientNotes">Notas</label><textarea class="form-control" id="clientNotes" name="notas" rows="3" maxlength="500" placeholder="Preferencias o detalles importantes"></textarea><small class="field-error" data-error-for="notas"></small></div></div></div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="submit" class="btn btn-wine" id="saveClient">Guardar cliente</button></div></form></div></div></div>`;

const form = document.querySelector('#clientForm');
const modal = bootstrap.Modal.getOrCreateInstance(document.querySelector('#clientModal'));
const rules = { nombre: { required: true }, telefono: { required: true, phone: true }, correo: { required: true, email: true }, fechaNacimiento: { required: true } };
bindFieldValidation(form, rules);
let clients = [];
let searchTimer;
let requestSequence = 0;

function escapeHtml(value = '') {
  return String(value).replace(/[&<>"']/g, (char) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]);
}

function initials(name = '') {
  return name.trim().split(/\s+/).slice(0, 2).map((part) => part[0] || '').join('').toUpperCase() || 'GS';
}

function renderClients() {
  const container = document.querySelector('#clientTable');
  if (!clients.length) {
    container.innerHTML = emptyState(document.querySelector('#clientSearch').value ? 'No encontramos clientes' : 'Aún no hay clientes registrados');
    document.querySelector('#clientCount').textContent = '0 clientes';
    return;
  }
  container.innerHTML = `<div class="table-responsive"><table class="table"><thead><tr><th>CLIENTE</th><th>TELÉFONO</th><th>CORREO</th><th>CUMPLEAÑOS</th><th></th></tr></thead><tbody>${clients.map((client) => `<tr><td><div class="person-cell"><span class="person-avatar">${initials(client.nombre)}</span><div><strong>${escapeHtml(client.nombre)}</strong><small>Cliente #${client.id}</small></div></div></td><td>${escapeHtml(client.telefono)}</td><td>${escapeHtml(client.correo)}</td><td>${formatDate(client.fechaNacimiento)}</td><td><div class="table-actions"><button class="icon-btn" data-edit="${client.id}" title="Editar" aria-label="Editar ${escapeHtml(client.nombre)}">✎</button><button class="icon-btn delete" data-delete="${client.id}" title="Eliminar" aria-label="Eliminar ${escapeHtml(client.nombre)}">×</button></div></td></tr>`).join('')}</tbody></table></div>`;
  document.querySelector('#clientCount').textContent = `${clients.length} ${clients.length === 1 ? 'cliente' : 'clientes'}`;
}

async function loadClients(query = '') {
  const sequence = ++requestSequence;
  const container = document.querySelector('#clientTable');
  setLoading(container, true);
  try {
    const url = query.trim() ? `/clientes?busqueda=${encodeURIComponent(query.trim())}` : '/clientes';
    const result = await api.get(url);
    if (sequence !== requestSequence) return;
    clients = result;
    renderClients();
  } catch (error) {
    if (sequence !== requestSequence) return;
    container.innerHTML = emptyState('No se pudieron cargar los clientes');
    showToast(error.message, 'error');
  }
}

document.querySelector('#clientSearch').addEventListener('input', (event) => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => loadClients(event.target.value), 260);
});

document.querySelector('#newClient').addEventListener('click', () => {
  form.reset(); form.elements.namedItem('id').value = ''; clearForm();
  document.querySelector('#clientModalTitle').textContent = 'Nuevo cliente'; modal.show();
});

function clearForm() { form.querySelectorAll('.field-error').forEach((item) => { item.textContent = ''; }); form.querySelectorAll('.is-invalid').forEach((item) => item.classList.remove('is-invalid')); }

form.addEventListener('submit', async (event) => {
  event.preventDefault();
  if (!validateForm(form, rules)) return;
  const data = Object.fromEntries(new FormData(form));
  const id = data.id;
  const payload = { nombre: data.nombre.trim(), telefono: data.telefono.trim(), correo: data.correo.trim(), fechaNacimiento: data.fechaNacimiento, notas: data.notas.trim() || null };
  const saveButton = document.querySelector('#saveClient'); saveButton.disabled = true;
  try {
    if (id) await api.put(`/clientes/${id}`, payload); else await api.post('/clientes', payload);
    modal.hide(); showToast(id ? 'Cliente actualizado correctamente.' : 'Cliente registrado correctamente.'); await loadClients(document.querySelector('#clientSearch').value);
  } catch (error) { showToast(error.message, 'error'); }
  finally { saveButton.disabled = false; }
});

document.querySelector('#clientTable').addEventListener('click', async (event) => {
  const editButton = event.target.closest('[data-edit]');
  const deleteButton = event.target.closest('[data-delete]');
  if (editButton) {
    const client = clients.find((item) => item.id === Number(editButton.dataset.edit));
    if (!client) return;
    form.elements.namedItem('id').value = client.id;
    form.elements.namedItem('nombre').value = client.nombre;
    form.elements.namedItem('telefono').value = client.telefono;
    form.elements.namedItem('correo').value = client.correo;
    form.elements.namedItem('fechaNacimiento').value = String(client.fechaNacimiento).slice(0, 10);
    form.elements.namedItem('notas').value = client.notas || '';
    clearForm(); document.querySelector('#clientModalTitle').textContent = 'Editar cliente'; modal.show();
  }
  if (deleteButton) {
    const client = clients.find((item) => item.id === Number(deleteButton.dataset.delete));
    if (!client || !await confirmDelete(`a ${client.nombre}`)) return;
    try { await api.delete(`/clientes/${client.id}`); showToast('Cliente eliminado correctamente.'); await loadClients(document.querySelector('#clientSearch').value); }
    catch (error) { showToast(error.message, 'error'); }
  }
});

loadClients();