const days = ['Domingo', 'Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'];

export function money(value) {
  return `L ${Number(value || 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
}

export function formatearDuracion(minutos) {
  const total = Number(minutos);
  if (total < 60) return `${total} min`;
  const horas = Math.floor(total / 60);
  const minutosRestantes = total % 60;
  return minutosRestantes === 0 ? `${horas} h` : `${horas} h ${minutosRestantes} min`;
}

export function formatDate(value) {
  if (!value) return '—';
  return new Intl.DateTimeFormat('es-HN', { day: '2-digit', month: 'short', year: 'numeric' }).format(new Date(`${String(value).slice(0, 10)}T12:00:00`));
}

export function weekdayNames() {
  return [...days.slice(1), days[0]];
}

export function showToast(message, type = 'success') {
  const host = document.querySelector('#toastHost');
  const toast = document.createElement('div');
  toast.className = `toast align-items-center border-0 text-bg-${type === 'error' ? 'danger' : 'success'}`;
  toast.setAttribute('role', 'status');
  toast.innerHTML = `<div class="d-flex"><div class="toast-body"></div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Cerrar"></button></div>`;
  toast.querySelector('.toast-body').textContent = message;
  host.append(toast);
  const instance = bootstrap.Toast.getOrCreateInstance(toast, { delay: 4200 });
  toast.addEventListener('hidden.bs.toast', () => toast.remove());
  instance.show();
}

export function confirmDelete(label) {
  return new Promise((resolve) => {
    const modalElement = document.querySelector('#confirmModal');
    modalElement.querySelector('[data-confirm-label]').textContent = label;
    const modal = bootstrap.Modal.getOrCreateInstance(modalElement);
    const button = modalElement.querySelector('[data-confirm-action]');
    const cleanup = (result) => {
      button.removeEventListener('click', onConfirm);
      modalElement.removeEventListener('hidden.bs.modal', onCancel);
      resolve(result);
    };
    const onConfirm = () => { modal.hide(); cleanup(true); };
    const onCancel = () => cleanup(false);
    button.addEventListener('click', onConfirm, { once: true });
    modalElement.addEventListener('hidden.bs.modal', onCancel, { once: true });
    modal.show();
  });
}

export function setLoading(container, loading) {
  container.innerHTML = loading ? '<div class="loading-state"><span class="spinner-border text-wine" role="status" aria-label="Cargando"></span><span>Cargando información...</span></div>' : '';
}

export function emptyState(message) {
  return `<div class="empty-state"><span class="empty-mark">GS</span><strong>${message}</strong><span>Cuando registres información, aparecerá aquí.</span></div>`;
}

export function clearFieldErrors(form) {
  form.querySelectorAll('.field-error').forEach((item) => { item.textContent = ''; });
  form.querySelectorAll('.is-invalid').forEach((item) => item.classList.remove('is-invalid'));
}

export function validateForm(form, rules = {}) {
  clearFieldErrors(form);
  let valid = true;
  const values = new FormData(form);
  for (const [name, checks] of Object.entries(rules)) {
    const field = form.elements.namedItem(name);
    const value = String(values.get(name) ?? '').trim();
    let message = '';
    if (checks.required && !value) message = 'Este campo es obligatorio.';
    else if (checks.email && value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) message = 'Ingresa un correo válido.';
    else if (checks.phone && value && !/^\d{8}$/.test(value)) message = 'Ingresa un teléfono de 8 dígitos.';
    else if (checks.positive && value && Number(value) <= 0) message = 'El valor debe ser mayor que 0.';
    else if (checks.integer && value && !Number.isInteger(Number(value))) message = 'Ingresa un número entero.';
    else if (checks.endAfter && value && form.elements.namedItem(checks.endAfter).value <= value) message = 'La hora fin debe ser mayor que la hora inicio.';
    else if (checks.min !== undefined && value && Number(value) < checks.min) message = `El valor mínimo es ${checks.min}.`;
    else if (checks.max !== undefined && value && Number(value) > checks.max) message = `El valor máximo es ${checks.max}.`;
    const error = form.querySelector(`[data-error-for="${name}"]`);
    if (message) {
      valid = false;
      field?.classList.add('is-invalid');
      if (error) error.textContent = message;
    }
  }
  return valid;
}

export function bindFieldValidation(form, rules) {
  form.addEventListener('input', (event) => {
    const name = event.target.name;
    if (!rules[name]) return;
    const error = form.querySelector(`[data-error-for="${name}"]`);
    if (error) error.textContent = '';
    event.target.classList.remove('is-invalid');
  });
}

export function renderShell(activePage, title, subtitle) {
  const nav = [
    ['index.html', 'Dashboard', '◫'], ['citas.html', 'Citas', '◷'], ['clientes.html', 'Clientes', '♙'],
    ['servicios.html', 'Servicios', '✳'], ['estilistas.html', 'Estilistas', '✧'],
    ['horarios.html', 'Horarios', '▦'], ['reportes.html', 'Reportes', '⌁']
  ];
  document.querySelector('#appShell').innerHTML = `
    <aside class="sidebar" id="sidebar">
      <a class="brand" href="index.html"><span class="brand-monogram">GS</span><span class="brand-copy"><strong>Glam Studio</strong><small>by Michelle Pacheco</small></span></a>
      <div class="sidebar-caption">MENÚ PRINCIPAL</div>
      <nav class="main-nav">${nav.map(([href, label, icon]) => `<a class="nav-link ${href === activePage ? 'active' : ''}" href="${href}" ${href.startsWith('#') ? 'data-unavailable' : ''}><span class="nav-icon">${icon}</span><span>${label}</span>${href.startsWith('#') ? '<span class="nav-soon">·</span>' : ''}</a>`).join('')}</nav>
      <div class="sidebar-footer"><span class="avatar">MP</span><span><strong>Michelle Pacheco</strong><small>Administradora</small></span><span class="online-dot"></span></div>
    </aside>
    <main class="main-content">
      <header class="topbar"><button class="menu-toggle" id="menuToggle" aria-label="Abrir menú"><span></span><span></span><span></span></button><div class="breadcrumb">Glam Studio <span>/</span> <strong>${title}</strong></div><div class="topbar-right"><span class="today-label" id="todayLabel"></span><span class="top-avatar">MP</span></div></header>
      <section class="page-content"><div class="page-heading"><div><p class="eyebrow">GLAM STUDIO · ADMINISTRACIÓN</p><h1>${title}</h1><p class="page-subtitle">${subtitle}</p></div><div class="heading-actions" id="headingActions"></div></div><div id="pageBody"></div></section>
    </main>
    <div class="toast-container position-fixed top-0 end-0 p-3" id="toastHost"></div>
    <div class="modal fade" id="confirmModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-dialog-centered"><div class="modal-content"><div class="modal-header"><h2 class="modal-title">Eliminar registro</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div><div class="modal-body">¿Estás segura de que deseas eliminar <strong data-confirm-label></strong>? Esta acción no se puede deshacer.</div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancelar</button><button type="button" class="btn btn-danger" data-confirm-action>Eliminar</button></div></div></div></div>`;
  document.querySelector('#todayLabel').textContent = new Intl.DateTimeFormat('es-HN', { weekday: 'long', day: 'numeric', month: 'long' }).format(new Date());
  document.querySelector('#menuToggle').addEventListener('click', () => document.querySelector('#sidebar').classList.toggle('open'));
  document.querySelectorAll('[data-unavailable]').forEach((link) => link.addEventListener('click', (event) => {
    event.preventDefault();
    showToast('Este apartado estará disponible próximamente.', 'error');
  }));
}