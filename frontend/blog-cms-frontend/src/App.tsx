import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import Home from './pages/Home'
import Login from './pages/Login'
import Register from './pages/Register'
import Dashboard from './pages/Dashboard'
import Editor from './pages/Editor'
import PostDetail from './pages/PostDetail'
import Admin from './pages/Admin'
import { isLoggedIn, getUser } from './app/auth'
import type { ReactElement } from 'react'
import Nav from './components/Nav'

function RequireAuth({ children }: { children: ReactElement }) {
	if (!isLoggedIn()) return <Navigate to="/login" replace />
	return children
}

function RequireAdmin({ children }: { children: ReactElement }) {
	const u = getUser()
	if (!isLoggedIn() || !u || u.role !== 'Admin') return <Navigate to="/login" replace />
	return children
}

export default function App() {
	return (
		<BrowserRouter>
			<Nav />
			<Routes>
				<Route path="/" element={<Home />} />
				<Route path="/login" element={<Login />} />
				<Route path="/register" element={<Register />} />
				<Route path="/dashboard" element={<RequireAuth><Dashboard /></RequireAuth>} />
				<Route path="/editor" element={<RequireAuth><Editor /></RequireAuth>} />
				<Route path="/admin" element={<RequireAdmin><Admin /></RequireAdmin>} />
				<Route path="/posts/:slug" element={<PostDetail />} />
			</Routes>
		</BrowserRouter>
	)
}
