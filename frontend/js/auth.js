const AUTH_KEY = 'glamStudioAuthenticated';

if (sessionStorage.getItem(AUTH_KEY) !== 'true') {
  document.documentElement.hidden = true;
  window.location.replace('login.html');
  window.stop();
}

document.addEventListener('DOMContentLoaded', () => {
  const actions = document.querySelector('.topbar-right');
  if (!actions || document.querySelector('#logoutButton')) return;

  const button = document.createElement('button');
  button.type = 'button';
  button.id = 'logoutButton';
  button.className = 'logout-button';
  button.textContent = 'Cerrar sesión';
  button.addEventListener('click', () => {
    sessionStorage.removeItem(AUTH_KEY);
    window.location.replace('login.html');
  });
  actions.append(button);
});
