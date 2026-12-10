const AUTH_KEY = 'glamStudioAuthenticated';
const DEMO_USER = 'michelle';
const DEMO_PASSWORD = 'Fercho2025';

if (sessionStorage.getItem(AUTH_KEY) === 'true') {
  window.location.replace('index.html');
}

const form = document.querySelector('#loginForm');
const userField = document.querySelector('#loginUser');
const passwordField = document.querySelector('#loginPassword');
const userError = document.querySelector('#userError');
const passwordError = document.querySelector('#passwordError');

form.addEventListener('submit', (event) => {
  event.preventDefault();

  const user = userField.value.trim();
  const password = passwordField.value;
  userError.textContent = '';
  passwordError.textContent = '';
  userField.classList.remove('is-invalid');
  passwordField.classList.remove('is-invalid');

  let valid = true;
  if (!user) {
    userError.textContent = 'El usuario es obligatorio.';
    userField.classList.add('is-invalid');
    valid = false;
  } else if (user !== DEMO_USER) {
    userError.textContent = 'Usuario de demostración: michelle.';
    userField.classList.add('is-invalid');
    valid = false;
  }

  if (!password) {
    passwordError.textContent = 'La contraseña es obligatoria.';
    passwordField.classList.add('is-invalid');
    valid = false;
  } else if (password !== DEMO_PASSWORD) {
    passwordError.textContent = 'La contraseña no es correcta.';
    passwordField.classList.add('is-invalid');
    valid = false;
  }

  if (!valid) return;

  sessionStorage.setItem(AUTH_KEY, 'true');
  window.location.replace('index.html');
});
