import { getUser } from '../app/auth'
import { useEffect, useState } from 'react'
import { API_BASE, authHeaders } from '../app/api'

type Post = { id: number; title: string; slug: string; status: string; authorUsername: string }

export default function Admin() {
	const u = getUser()
	const [posts, setPosts] = useState<Post[]>([])
	const [isLoading, setIsLoading] = useState(true)
	const [users, setUsers] = useState<any[]>([])
	const [isLoadingUsers, setIsLoadingUsers] = useState(true)
	
	if (u?.role !== 'Admin') {
		return (
			<div className="container">
				<div className="page-header">
					<h1 className="page-title">Access Denied</h1>
					<p className="page-subtitle">You need admin privileges to access this page</p>
				</div>
			</div>
		)
	}
	
	async function load() {
		try {
			const res = await fetch(`${API_BASE}/moderation/posts?status=PendingReview&page=1&pageSize=50`, { headers: { ...authHeaders() } })
			const data = await res.json()
			setPosts(data.items || [])
		} catch (error) {
			console.error('Failed to load posts:', error)
		} finally {
			setIsLoading(false)
		}
	}

	async function loadUsers() {
		try {
			const res = await fetch(`${API_BASE}/api/users`, { headers: { ...authHeaders() } })
			const data = await res.json()
			setUsers(data || [])
		} catch (error) {
			console.error('Failed to load users:', error)
		} finally {
			setIsLoadingUsers(false)
		}
	}
	
	useEffect(() => { load(); loadUsers() }, [])

	async function approve(id: number) {
		try {
			await fetch(`${API_BASE}/moderation/posts/${id}/approve`, { method: 'POST', headers: { ...authHeaders() } })
			await load()
		} catch (error) {
			console.error('Failed to approve post:', error)
		}
	}

	async function reject(id: number) {
		try {
			await fetch(`${API_BASE}/moderation/posts/${id}/reject`, { method: 'POST', headers: { 'Content-Type': 'application/json', ...authHeaders() }, body: JSON.stringify({ reason: 'Not aligned with guidelines' }) })
			await load()
		} catch (error) {
			console.error('Failed to reject post:', error)
		}
	}

	async function setActive(userId: number, isActive: boolean) {
		try {
			await fetch(`${API_BASE}/api/users/${userId}/active`, { method: 'POST', headers: { 'Content-Type': 'application/json', ...authHeaders() }, body: JSON.stringify({ isActive }) })
			await loadUsers()
		} catch (error) {
			console.error('Failed to update user:', error)
		}
	}

	async function setRole(userId: number, roleName: string) {
		try {
			await fetch(`${API_BASE}/api/users/${userId}/role`, { method: 'POST', headers: { 'Content-Type': 'application/json', ...authHeaders() }, body: JSON.stringify({ roleName }) })
			await loadUsers()
		} catch (error) {
			console.error('Failed to update role:', error)
		}
	}

	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">Admin Panel</h1>
				<p className="page-subtitle">Review and manage blog posts from your community</p>
			</div>
			
			<div className="admin-content">
				<div className="admin-stats">
					<div className="stat-card card">
						<div className="stat-icon">⏳</div>
						<div className="stat-content">
							<div className="stat-number">{posts.length}</div>
							<div className="stat-label">Pending Review</div>
						</div>
					</div>
					<div className="stat-card card">
						<div className="stat-icon">👥</div>
						<div className="stat-content">
							<div className="stat-number">{new Set(posts.map(p => p.authorUsername)).size}</div>
							<div className="stat-label">Authors</div>
						</div>
					</div>
				</div>
				
				<div className="review-section">
					<div className="section-header">
						<h2>Posts Pending Review</h2>
						<p className="section-description">Review and approve or reject submitted posts</p>
					</div>
					
					{isLoading ? (
						<div className="loading-container">
							<div className="loading-spinner"></div>
							<p>Loading posts for review...</p>
						</div>
					) : posts.length > 0 ? (
						<div className="posts-table-container">
							<table className="posts-table">
								<thead>
									<tr>
										<th>Title</th>
										<th>Author</th>
										<th>Status</th>
										<th>Actions</th>
									</tr>
								</thead>
								<tbody>
									{posts.map(post => (
										<tr key={post.id} className="post-row">
											<td className="post-title-cell">
												<a href={`/posts/${post.slug}`} className="post-link">{post.title}</a>
											</td>
											<td className="author-cell">
												<span className="author-name">{post.authorUsername}</span>
											</td>
											<td>
												<span className="badge badge-pending">
													{post.status}
												</span>
											</td>
											<td className="actions-cell">
												<button 
													onClick={() => approve(post.id)}
													className="btn-approve"
													title="Approve post"
												>
													✅ Approve
												</button>
												<button 
													onClick={() => reject(post.id)}
													className="btn-reject"
													title="Reject post"
												>
													❌ Reject
												</button>
												<a href={`/posts/${post.slug}`} className="btn-view" title="View post">
													👁️ View
												</a>
											</td>
										</tr>
									))}
								</tbody>
							</table>
						</div>
					) : (
						<div className="empty-state">
							<div className="empty-icon">🎉</div>
							<h3>All caught up!</h3>
							<p>No posts are currently pending review. Great job!</p>
						</div>
					)}
				</div>

				<div className="review-section">
					<div className="section-header">
						<h2>User Management</h2>
						<p className="section-description">Manage user accounts and roles</p>
					</div>
					{isLoadingUsers ? (
						<div className="loading-container"><div className="loading-spinner"></div><p>Loading users...</p></div>
					) : (
						<div className="posts-table-container">
							<table className="posts-table">
								<thead>
									<tr>
										<th>Username</th>
										<th>Email</th>
										<th>Role</th>
										<th>Status</th>
										<th>Actions</th>
									</tr>
								</thead>
								<tbody>
									{users.map((usr) => (
										<tr key={usr.id}>
											<td>{usr.username}</td>
											<td>{usr.email}</td>
											<td>
												<select value={usr.role} onChange={e => setRole(usr.id, e.target.value)}>
													<option value="Blogger">Blogger</option>
													<option value="Admin">Admin</option>
												</select>
											</td>
											<td>{usr.isActive ? 'Active' : 'Inactive'}</td>
											<td>
												<button className="btn-approve" onClick={() => setActive(usr.id, !usr.isActive)}>
													{usr.isActive ? 'Deactivate' : 'Activate'}
												</button>
											</td>
										</tr>
									))}
								</tbody>
							</table>
						</div>
					)}
				</div>
			</div>
		</div>
	)
}
