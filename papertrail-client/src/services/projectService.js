import { API_BASE_URL } from './apiConfig'
const API_URL = API_BASE_URL + '/api/projects'

async function projectRequest(url = '', options = {}) {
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
      message || `Project request failed (${response.status})`
    )

    error.status = response.status
    throw error
  }

  return data
}

export function getProjects() {
  return projectRequest()
}

export function getProjectById(id) {
  return projectRequest(`/${id}`)
}

export async function saveProject(project) {
  const projectData = {
    name: project.name,
    description: project.description || null,
    startDate: project.startDate,
    dueDate: project.dueDate,
    status: project.status,
    clientId: Number(project.clientId),
  }

  if (project.id !== undefined && project.id !== null) {
    await projectRequest(`/${project.id}`, {
      method: 'PUT',
      body: JSON.stringify(projectData),
    })

    return getProjectById(project.id)
  }

  return projectRequest('', {
    method: 'POST',
    body: JSON.stringify(projectData),
  })
}

export function deleteProject(id) {
  return projectRequest(`/${id}`, {
    method: 'DELETE',
  })
}
