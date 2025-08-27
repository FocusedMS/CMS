export type UserInfo = { id: number; username: string; role: 'Blogger' | 'Admin' };

export function saveAuth(token: string, user: UserInfo) {
	localStorage.setItem('token', token);
	localStorage.setItem('user', JSON.stringify(user));
}

export function clearAuth() {
	localStorage.removeItem('token');
	localStorage.removeItem('user');
}

export function getUser(): UserInfo | null {
	const u = localStorage.getItem('user');
	return u ? JSON.parse(u) as UserInfo : null;
}

export function isLoggedIn() {
	return !!localStorage.getItem('token');
}
