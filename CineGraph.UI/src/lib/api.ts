export type AuthUser = {
  id: string
  email: string
  displayName: string
}

export type AuthSession = {
  token: string
  user: AuthUser
}

const AUTH_KEY = 'cinegraph-auth'

export function getStoredAuth(): AuthSession | null {
  const raw = localStorage.getItem(AUTH_KEY)
  if (!raw) return null

  try {
    return JSON.parse(raw) as AuthSession
  } catch {
    localStorage.removeItem(AUTH_KEY)
    return null
  }
}

export function saveAuth(session: AuthSession) {
  localStorage.setItem(AUTH_KEY, JSON.stringify(session))
}

export function clearAuth() {
  localStorage.removeItem(AUTH_KEY)
}

const API = import.meta.env.VITE_API_URL ?? '/api'

export async function apiFetch<T>(path: string, init: RequestInit = {}): Promise<T> {
  const auth = getStoredAuth()
  const headers = new Headers(init.headers)

  if (!headers.has('Content-Type') && !(init.body instanceof FormData) && init.body != null) {
    headers.set('Content-Type', 'application/json')
  }

  if (auth?.token) {
    headers.set('Authorization', `Bearer ${auth.token}`)
  }

  const response = await fetch(`${API}${path}`, {
    ...init,
    headers,
  })

  if (response.status === 204) {
    return undefined as T
  }

  const payload = await response.json().catch(() => null)

  if (!response.ok) {
    const message = payload && typeof payload === 'object' && 'message' in payload
      ? String((payload as { message?: string }).message)
      : 'Request failed.'
    throw new Error(message)
  }

  return payload as T
}

export { API }
