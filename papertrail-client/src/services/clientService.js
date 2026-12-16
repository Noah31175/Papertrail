import { API_BASE_URL } from './apiConfig'
const API_URL = API_BASE_URL + '/api/clients'

async function clientRequest(url = '', options = {}) {
  const response = await fetch(`${API_URL}${url}`, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  })

  let data = null

  if (response.status !== 204) {
    const responseText = await response.text()

    if (responseText) {
      try {
        data = JSON.parse(responseText)
      } catch {
        data = { message: responseText }
      }
    }
  }

  if (!response.ok) {
    let message = data?.message || data?.title

    if (!message && data?.errors) {
      if (Array.isArray(data.errors)) {
        message = data.errors.join(' ')
      } else {
        message = Object.values(data.errors).flat().join(' ')
      }
    }

    const error = new Error(
      message || `Client request failed (${response.status})`
    )

    error.status = response.status
    throw error
  }

  return data
}

export function getClients() {
  return clientRequest()
}

export function getClientById(id) {
  return clientRequest(`/${id}`)
}

export async function saveClient(client) {
  const clientData = {
    name: client.name,
    company: client.company || null,
    email: client.email,
    phone: client.phone || null,
    address: client.address || null,
    city: client.city || null,
    state: client.state || null,
    postalCode: client.postalCode || null,
  }

  if (client.id !== undefined && client.id !== null) {
    await clientRequest(`/${client.id}`, {
      method: 'PUT',
      body: JSON.stringify(clientData),
    })

    return getClientById(client.id)
  }

  return clientRequest('', {
    method: 'POST',
    body: JSON.stringify(clientData),
  })
}

export function deleteClient(id) {
  return clientRequest(`/${id}`, {
    method: 'DELETE',
  })
}
