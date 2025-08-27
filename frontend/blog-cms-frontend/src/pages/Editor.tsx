import { getUser } from '../app/auth'
import { useEffect, useRef, useState } from 'react'
import { API_BASE, authHeaders } from '../app/api'
import { useNavigate, useSearchParams } from 'react-router-dom'

// Simple, reliable textarea-based editor (temporary replacement for Quill)

type Post = { id: number; title: string; slug: string; excerpt?: string; contentHtml: string; status: string }

export default function Editor() {
	const u = getUser()
	const navigate = useNavigate()
	const [searchParams] = useSearchParams()
	const postId = searchParams.get('id')
	
	const [title, setTitle] = useState('')
	const [excerpt, setExcerpt] = useState('')
	const [content, setContent] = useState('')
	const [isLoading, setIsLoading] = useState(false)
	const [isSaving, setIsSaving] = useState(false)
	
	if (!u) {
		navigate('/login')
		return null
	}
	
	useEffect(() => {
		if (postId) {
			loadPost()
		}
	}, [postId])

	async function openFileSelectorAndUpload() {
		const input = document.createElement('input')
		input.setAttribute('type', 'file')
		input.setAttribute('accept', 'image/*')
		return new Promise<void>((resolve) => {
			input.onchange = async () => {
				const file = input.files?.[0]
				if (!file) return resolve()
				try {
					const formData = new FormData()
					formData.append('file', file)
					const res = await fetch(`${API_BASE}/api/media/upload`, {
						method: 'POST',
						headers: { ...authHeaders() },
						body: formData
					})
					if (!res.ok) throw new Error('Upload failed')
					const data = await res.json()
					setContent(prev => (prev ? prev + `\n\n<p><img src="${data.url}" /></p>` : `<p><img src="${data.url}" /></p>`))
				} catch (error) {
					console.error('Image upload failed:', error)
					alert('Failed to upload image')
				} finally {
					resolve()
				}
			}
			input.click()
		})
	}
	
	async function loadPost() {
		try {
			setIsLoading(true)
			const res = await fetch(`${API_BASE}/api/posts/${postId}`, { headers: { ...authHeaders() } })
			if (res.ok) {
				const post: Post = await res.json()
				setTitle(post.title)
				setExcerpt(post.excerpt || '')
				setContent(post.contentHtml)
			}
		} catch (error) {
			console.error('Failed to load post:', error)
		} finally {
			setIsLoading(false)
		}
	}
	
	async function save() {
		if (!title.trim()) {
			alert('Please enter a title')
			return
		}
		
		try {
			setIsSaving(true)
			const postData = {
				title: title.trim(),
				excerpt: excerpt.trim(),
				contentHtml: content,
				status: 'Draft'
			}
			
			const url = postId ? `${API_BASE}/api/posts/${postId}` : `${API_BASE}/api/posts`
			const method = postId ? 'PUT' : 'POST'
			
			const res = await fetch(url, {
				method,
				headers: { 'Content-Type': 'application/json', ...authHeaders() },
				body: JSON.stringify(postData)
			})
			
			if (res.ok) {
				const savedPost = await res.json()
				navigate(`/posts/${savedPost.slug}`)
			} else {
				if (res.status === 401) {
					alert('Your session expired. Please sign in again.')
					navigate('/login')
					return
				}
				alert('Failed to save post')
			}
		} catch (error) {
			console.error('Failed to save post:', error)
			alert('Failed to save post')
		} finally {
			setIsSaving(false)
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
	
	return (
		<div className="container">
			<div className="page-header">
				<h1 className="page-title">{postId ? 'Edit Post' : 'Create New Post'}</h1>
				<p className="page-subtitle">Share your thoughts and ideas with the world</p>
			</div>
			
			<div className="editor-container">
				<div className="editor-card card">
					<div className="editor-form">
						<div className="form-group">
							<label htmlFor="title">Title</label>
							<input
								id="title"
								type="text"
								value={title}
								onChange={e => setTitle(e.target.value)}
								placeholder="Enter your post title..."
								className="form-input title-input"
							/>
						</div>
						
						<div className="form-group">
							<label htmlFor="excerpt">Excerpt</label>
							<textarea
								id="excerpt"
								value={excerpt}
								onChange={e => setExcerpt(e.target.value)}
								placeholder="Brief summary of your post..."
								className="form-input excerpt-input"
								rows={3}
							/>
						</div>
						
						<div className="form-group">
							<label htmlFor="content">Content</label>
							<div className="editor-wrapper">
								<div style={{ display: 'flex', gap: 8, padding: '12px 12px 0' }}>
									<button type="button" className="btn-secondary" onClick={openFileSelectorAndUpload}>Insert Image</button>
								</div>
								<textarea
									id="content"
									className="form-input"
									style={{ minHeight: 300 }}
									value={content}
									onChange={e => setContent(e.target.value)}
									placeholder="Write your post content here (HTML allowed)..."
								/>
							</div>
						</div>
						
						<div className="editor-actions">
							<button 
								onClick={() => navigate('/dashboard')} 
								className="btn-secondary"
								type="button"
							>
								← Cancel
							</button>
							<button 
								onClick={save} 
								className="btn-save"
								disabled={isSaving}
							>
								{isSaving ? (
									<>
										<span className="loading-spinner"></span>
										Saving...
									</>
								) : (
									'💾 Save Draft'
								)}
							</button>
						</div>
					</div>
				</div>
			</div>
		</div>
	)
}
