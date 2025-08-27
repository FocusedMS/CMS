import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { API_BASE } from '../app/api'

type Post = { 
	id: number
	title: string
	excerpt?: string
	contentHtml: string
	status: string
	authorUsername: string
	publishedAt?: string
	createdAt: string
}

export default function PostDetail() {
	const { slug } = useParams<{ slug: string }>()
	const [post, setPost] = useState<Post | null>(null)
	const [isLoading, setIsLoading] = useState(true)
	const [error, setError] = useState<string | null>(null)
	
	useEffect(() => {
		if (slug) {
			loadPost()
		}
	}, [slug])
	
	async function loadPost() {
		try {
			setIsLoading(true)
			setError(null)
			const res = await fetch(`${API_BASE}/api/posts/${slug}`)
			
			if (res.ok) {
				const postData = await res.json()
				setPost(postData)
			} else if (res.status === 404) {
				setError('Post not found')
			} else {
				setError('Failed to load post')
			}
		} catch (error) {
			console.error('Failed to load post:', error)
			setError('Failed to load post')
		} finally {
			setIsLoading(false)
		}
	}
	
	if (isLoading) {
		return (
			<div className="container">
				<div className="loading-container">
					<div className="loading-spinner"></div>
					<p>Loading post...</p>
				</div>
			</div>
		)
	}
	
	if (error || !post) {
		return (
			<div className="container">
				<div className="error-state">
					<div className="error-icon">⚠️</div>
					<h2>Oops!</h2>
					<p>{error || 'Something went wrong'}</p>
					<a href="/" className="btn-secondary">← Back to Home</a>
				</div>
			</div>
		)
	}
	
	if (post.status !== 'Published') {
		return (
			<div className="container">
				<div className="error-state">
					<div className="error-icon">🔒</div>
					<h2>Post Not Available</h2>
					<p>This post is not yet published or has been removed.</p>
					<a href="/" className="btn-secondary">← Back to Home</a>
				</div>
			</div>
		)
	}
	
	const formatDate = (dateString: string) => {
		return new Date(dateString).toLocaleDateString('en-US', {
			year: 'numeric',
			month: 'long',
			day: 'numeric'
		})
	}
	
	return (
		<div className="container">
			<article className="post-detail">
				<header className="post-header">
					<div className="post-meta">
						<span className="post-author">By {post.authorUsername}</span>
						<span className="post-date">
							{post.publishedAt ? formatDate(post.publishedAt) : formatDate(post.createdAt)}
						</span>
					</div>
					
					<h1 className="post-title">{post.title}</h1>
					
					{post.excerpt && (
						<p className="post-excerpt">{post.excerpt}</p>
					)}
				</header>
				
				<div className="post-content">
					<div 
						className="content-html"
						dangerouslySetInnerHTML={{ __html: post.contentHtml }}
					/>
				</div>
				
				<footer className="post-footer">
					<div className="post-actions">
						<a href="/" className="btn-secondary">← Back to Home</a>
						<button 
							onClick={() => window.print()} 
							className="btn-print"
							title="Print this post"
						>
							🖨️ Print
						</button>
					</div>
				</footer>
			</article>
		</div>
	)
}
