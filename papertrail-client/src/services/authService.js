import { API_BASE_URL } from './apiConfig'
const API_URL = API_BASE_URL + '/api/auth'

async function authRequest(endpoint, options = {}) {
  const response = await fetch(`${API_URL}/${endpoint}`, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  })

  const data = await response.json().catch(() => null)

  if (!response.ok) {
    let message = data?.message || data?.title

    if (!message && Array.isArray(data?.errors)) {
      message = data.errors.join(' ')
    }

    if (!message && data?.errors && typeof data.errors === 'object') {
      message = Object.values(data.errors).flat().join(' ')
    }

    throw new Error(message || `Request failed (${response.status})`)
  }

  return data
}

export function register(userData) {
  return authRequest('register', {
    method: 'POST',
    body: JSON.stringify(userData),
  })
}

export function login(credentials) {
  return authRequest('login', {
    method: 'POST',
    body: JSON.stringify(credentials),
  })
}

export function logout() {
  return authRequest('logout', {
    method: 'POST',
  })
}

export function getCurrentUser() {
  return authRequest('me', {
    method: 'GET',
  })
}
