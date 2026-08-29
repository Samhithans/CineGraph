import { useState } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { apiFetch, type AuthSession } from '../lib/api'
import { useAuth } from '../auth/AuthContext'

const INITIAL = { email: '', password: '' }

type Mode = 'login' | 'register'

export function AuthPage() {
  const { isAuthenticated, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [mode, setMode] = useState<Mode>('login')
  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState(INITIAL.email)
  const [password, setPassword] = useState(INITIAL.password)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  if (isAuthenticated) {
    const from = (location.state as { from?: { pathname?: string } } | null)?.from?.pathname ?? '/'
    return <Navigate to={from} replace />
  }

  const submit = async () => {
    setLoading(true)
    setError('')

    try {
      const endpoint = mode === 'login' ? '/auth/login' : '/auth/register'
      const payload = mode === 'login'
        ? { email, password }
        : { email, password, displayName }

      const result = await apiFetch<AuthSession>(endpoint, {
        method: 'POST',
        body: JSON.stringify(payload),
      })

      login(result)
      navigate('/')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Authentication failed.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="auth-shell">
      <div className="auth-panel">
        <p className="eyebrow">ACCESS</p>
        <h1>{mode === 'login' ? 'Welcome back' : 'Create your account'}</h1>

        {mode === 'register' && (
          <label>
            <span>Display name</span>
            <input value={displayName} onChange={(e) => setDisplayName(e.target.value)} placeholder="Your name" />
          </label>
        )}

        <label>
          <span>Email</span>
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} placeholder="Email address" />
        </label>

        <label>
          <span>Password</span>
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Password" />
        </label>

        {error && <p className="auth-error">{error}</p>}

        <button className="primary-btn" onClick={submit} disabled={loading}>
          {loading ? 'Please wait...' : mode === 'login' ? 'Log in' : 'Register'}
        </button>

        <button className="text-link auth-toggle" onClick={() => setMode((current) => current === 'login' ? 'register' : 'login')}>
          {mode === 'login' ? 'Need an account? Register' : 'Already have an account? Log in'}
        </button>
      </div>
    </div>
  )
}
