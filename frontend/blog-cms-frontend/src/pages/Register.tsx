import { useState } from 'react'
import { API_BASE } from '../app/api'
import { saveAuth } from '../app/auth'

export default function Register() {
	const [email, setEmail] = useState('')
	const [username, setUsername] = useState('')
	const [password, setPassword] = useState('')
	const [error, setError] = useState('')
	const [isLoading, setIsLoading] = useState(false)

	async function handleSubmit(e: React.FormEvent) {
		e.preventDefault()
		setError('')
		setIsLoading(true)
		try {
			const res = await fetch(`${API_BASE}/auth/register`, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({ email, username, password })
			})
			if (!res.ok) throw new Error('Registration failed')
			const data = await res.json()
			saveAuth(data.token, data.user)
			location.href = '/dashboard'
		} catch (err: any) {
			setError(err.message || 'Registration failed')
		} finally {
			setIsLoading(false)
		}
	}

	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">Create Account</h1>
				<p className="page-subtitle">Join and start writing today</p>
			</div>
			<div className="login-container">
				<div className="card login-card">
					<div className="login-header">
						<h2 className="gradient-text">🆕 Register</h2>
						<p>Sign up to create and manage your posts</p>
					</div>
					<form onSubmit={handleSubmit} className="login-form">
						<div className="form-group">
							<label htmlFor="email">Email</label>
							<input id="email" type="email" value={email} onChange={e => setEmail(e.target.value)} placeholder="you@example.com" required className="form-input" />
						</div>
						<div className="form-group">
							<label htmlFor="username">Username</label>
							<input id="username" type="text" value={username} onChange={e => setUsername(e.target.value)} placeholder="Choose a username" required className="form-input" />
						</div>
						<div className="form-group">
							<label htmlFor="password">Password</label>
							<input id="password" type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="Create a password" required className="form-input" />
						</div>
						{error && <div className="error-message"><span className="error-icon">⚠️</span>{error}</div>}
						<button type="submit" className="login-button" disabled={isLoading}>
							{isLoading ? (<><span className="loading-spinner"></span>Creating...</>) : '✨ Create Account'}
						</button>
					</form>
					<div className="login-footer">
						<p>Already have an account? <a href="/login">Sign in</a></p>
					</div>
				</div>
			</div>
		</div>
	)
}
