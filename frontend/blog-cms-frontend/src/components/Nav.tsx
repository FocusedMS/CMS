import { isLoggedIn, getUser, clearAuth } from '../app/auth'

export default function Nav() {
	const u = getUser()
	return (
		<nav className="nav">
			<div className="nav-content">
				<div className="nav-brand">BlogCMS</div>
				<div className="nav-links">
					<a href='/' className="nav-link">🏠 Home</a>
					{isLoggedIn() && <a href='/dashboard' className="nav-link">📊 Dashboard</a>}
					{isLoggedIn() && <a href='/editor' className="nav-link">✍️ Editor</a>}
					{isLoggedIn() && u?.role === 'Admin' && <a href='/admin' className="nav-link">⚙️ Admin</a>}
					<span className="nav-user">
						{isLoggedIn() ? (
							<>
								{u && <span className="user-info">{u.username} <span className="user-role">({u.role})</span></span>}
								<button 
									onClick={() => { clearAuth(); location.href = '/login' }}
									className="btn-logout"
								>
									🚪 Logout
								</button>
							</>
						) : (
							<>
								<a href='/login' className="btn-login">🔑 Login</a>
								<a href='/register' className="nav-link">🆕 Register</a>
							</>
						)}
					</span>
				</div>
			</div>
		</nav>
	)
}
