import { useEffect, useState } from 'react'
import { API_BASE } from '../app/api'

type Post = { id: number; title: string; slug: string; excerpt?: string }

export default function Home() {
	const [posts, setPosts] = useState<Post[]>([])
	const [isLoading, setIsLoading] = useState(true)
	
	useEffect(() => {
		fetch(`${API_BASE}/api/posts?status=Published&page=1&pageSize=10`)
			.then(r => r.json())
			.then(r => {
				setPosts(r.items || [])
				setIsLoading(false)
			})
			.catch(() => {
				setPosts([])
				setIsLoading(false)
			})
	}, [])
	
	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">Welcome to BlogCMS</h1>
				<p className="page-subtitle">Discover amazing stories, insights, and knowledge from our community of writers</p>
			</div>
			
			{isLoading ? (
				<div className="loading-container">
					<div className="loading-spinner"></div>
					<p>Loading amazing content...</p>
				</div>
			) : posts.length > 0 ? (
				<div className="posts-grid">
					{posts.map((post, index) => (
						<article key={post.id} className="post-card card animate-fade-in" style={{ animationDelay: `${index * 0.1}s` }}>
							<div className="post-header">
								<h3 className="post-title">
									<a href={`/posts/${post.slug}`}>{post.title}</a>
								</h3>
							</div>
							{post.excerpt && (
								<p className="post-excerpt">{post.excerpt}</p>
							)}
							<div className="post-footer">
								<a href={`/posts/${post.slug}`} className="read-more">
									📖 Read More →
								</a>
							</div>
						</article>
					))}
				</div>
			) : (
				<div className="empty-state">
					<div className="empty-icon">📝</div>
					<h3>No posts yet</h3>
					<p>Be the first to create amazing content!</p>
					<a href="/login" className="btn-login">Get Started</a>
				</div>
			)}
		</div>
	)
}
