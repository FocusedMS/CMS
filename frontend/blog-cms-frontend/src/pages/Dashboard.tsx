import { getUser } from '../app/auth'
import { useEffect, useState } from 'react'
import { API_BASE, authHeaders } from '../app/api'

type Post = { id: number; title: string; slug: string; status: string }

export default function Dashboard() {
	const u = getUser()
	const [posts, setPosts] = useState<Post[]>([])
	const [isLoading, setIsLoading] = useState(true)
	
	async function load() {
		try {
			const res = await fetch(`${API_BASE}/api/posts/me`, { headers: { ...authHeaders() } })
			const data = await res.json()
			setPosts(data.items || [])
		} catch (error) {
			console.error('Failed to load posts:', error)
		} finally {
			setIsLoading(false)
		}
	}
	
	useEffect(() => { load() }, [])

	async function submit(id: number) {
		try {
			await fetch(`${API_BASE}/api/posts/${id}/submit`, { method: 'POST', headers: { ...authHeaders() } })
			await load()
		} catch (error) {
			console.error('Failed to submit post:', error)
		}
	}

	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">Dashboard</h1>
				<p className="page-subtitle">Manage your blog posts and track their status</p>
			</div>
			
			<div className="dashboard-content">
				<div className="user-info-card card">
					<div className="user-avatar">👤</div>
					<div className="user-details">
						<h3>{u?.username}</h3>
						<span className="user-role-badge">{u?.role}</span>
					</div>
				</div>
				
				<div className="stats-grid">
					<div className="stat-card card">
						<div className="stat-icon">📝</div>
						<div className="stat-content">
							<div className="stat-number">{posts.length}</div>
							<div className="stat-label">Total Posts</div>
						</div>
					</div>
					<div className="stat-card card">
						<div className="stat-icon">📊</div>
						<div className="stat-content">
							<div className="stat-number">{posts.filter(p => p.status === 'Published').length}</div>
							<div className="stat-label">Published</div>
						</div>
					</div>
					<div className="stat-card card">
						<div className="stat-icon">⏳</div>
						<div className="stat-content">
							<div className="stat-number">{posts.filter(p => p.status === 'PendingReview').length}</div>
							<div className="stat-label">Pending Review</div>
						</div>
					</div>
				</div>
				
				<div className="posts-section">
					<div className="section-header">
						<h2>Your Posts</h2>
						<a href="/editor" className="btn-new-post">✍️ New Post</a>
					</div>
					
					{isLoading ? (
						<div className="loading-container">
							<div className="loading-spinner"></div>
							<p>Loading your posts...</p>
						</div>
					) : posts.length > 0 ? (
						<div className="posts-table-container">
							<table className="posts-table">
								<thead>
									<tr>
										<th>Title</th>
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
											<td>
												<span className={`badge badge-${post.status.toLowerCase()}`}>
													{post.status}
												</span>
											</td>
											<td className="actions-cell">
												{post.status === 'Draft' && (
													<button 
														onClick={() => submit(post.id)}
														className="btn-submit"
														title="Submit for review"
													>
														📤 Submit
													</button>
												)}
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
							<div className="empty-icon">📝</div>
							<h3>No posts yet</h3>
							<p>Start creating amazing content for your blog!</p>
							<a href="/editor" className="btn-new-post">Create Your First Post</a>
						</div>
					)}
				</div>
			</div>
		</div>
	)
}
