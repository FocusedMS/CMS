import { useState } from 'react'
import { API_BASE } from '../app/api'
import { saveAuth } from '../app/auth'

export default function Login() {
	const [usernameOrEmail, setUsernameOrEmail] = useState('')
	const [password, setPassword] = useState('')
	const [error, setError] = useState('')
	const [isLoading, setIsLoading] = useState(false)

	async function handleSubmit(e: React.FormEvent) {
		e.preventDefault()
		setError('')
		setIsLoading(true)
		
		try {
			const res = await fetch(`${API_BASE}/auth/login`, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({ usernameOrEmail, password })
			})
			if (!res.ok) throw new Error('Invalid credentials')
			const data = await res.json()
			saveAuth(data.token, data.user)
			location.href = '/'
		} catch (err: any) {
			setError(err.message || 'Login failed')
		} finally {
			setIsLoading(false)
		}
	}

	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">Welcome Back</h1>
				<p className="page-subtitle">Sign in to your BlogCMS account to continue creating amazing content</p>
			</div>
			
			<div className="login-container">
				<div className="card login-card">
					<div className="login-header">
						<h2 className="gradient-text">🔑 Sign In</h2>
						<p>Enter your credentials to access your dashboard</p>
					</div>
					
					<form onSubmit={handleSubmit} className="login-form">
						<div className="form-group">
							<label htmlFor="username">Username or Email</label>
							<input
								id="username"
								type="text"
								value={usernameOrEmail}
								onChange={e => setUsernameOrEmail(e.target.value)}
								placeholder="Enter your username or email"
								required
								className="form-input"
							/>
						</div>
						
						<div className="form-group">
							<label htmlFor="password">Password</label>
							<input
								id="password"
								type="password"
								value={password}
								onChange={e => setPassword(e.target.value)}
								placeholder="Enter your password"
								required
								className="form-input"
							/>
						</div>
						
						{error && (
							<div className="error-message">
								<span className="error-icon">⚠️</span>
								{error}
							</div>
						)}
						
						<button 
							type="submit" 
							className="login-button"
							disabled={isLoading}
						>
							{isLoading ? (
								<>
									<span className="loading-spinner"></span>
									Signing In...
								</>
							) : (
								'🚀 Sign In'
							)}
						</button>
					</form>
					
					<div className="login-footer">
						<p>Default admin account:</p>
						<div className="demo-credentials">
							<code>admin</code> / <code>Admin@123</code>
						</div>
					</div>
				</div>
			</div>
		</div>
	)
}
