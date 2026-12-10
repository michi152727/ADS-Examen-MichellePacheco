import { API_URL } from './config.js';

async function request(path, options = {}) {
  let response;
  try {
    response = await fetch(`${API_URL}${path}`, {
      ...options,
      headers: {
        ...(options.body ? { 'Content-Type': 'application/json' } : {}),
        ...options.headers
      }
    });
  } catch {
    throw new Error('No se pudo conectar con la API. Verifica que el backend esté iniciado.');
  }

  if (!response.ok) {
    let message = `Error ${response.status}: no se pudo completar la solicitud.`;
    try {
      const body = await response.json();
      message = body.error || body.title || message;
    } catch {
      // Algunas respuestas de error no incluyen un cuerpo JSON.
    }
    throw new Error(message);
  }

  if (response.status === 204) return null;
  return response.json();
}

export const api = {
  get: (path) => request(path),
  post: (path, data) => request(path, { method: 'POST', body: JSON.stringify(data) }),
  put: (path, data) => request(path, { method: 'PUT', body: JSON.stringify(data) }),
  delete: (path) => request(path, { method: 'DELETE' })
};