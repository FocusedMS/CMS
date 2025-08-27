export const API_BASE = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5205';

export const getAuthToken = () => localStorage.getItem('token') || '';

export const authHeaders = (): HeadersInit => {
	const t = getAuthToken();
	return t ? { Authorization: `Bearer ${t}` } : {};
};
