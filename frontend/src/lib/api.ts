import type { ApiResponse, Department } from '../types/api';

const BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5057';

class ApiService {
	private async fetchJson<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
		const token = typeof sessionStorage !== 'undefined' ? sessionStorage.getItem('auth_token') : null;
		const headers = new Headers(options.headers);
		headers.set('Content-Type', 'application/json');
		if (token) headers.set('Authorization', `Bearer ${token}`);

		const response = await fetch(`${BASE_URL}/api${endpoint}`, {
			...options,
			headers
		});

		const data = await response.json();

		if (!response.ok) {
			if (response.status === 401 && typeof window !== 'undefined') {
				sessionStorage.clear();
				window.location.href = '/login';
			}
			throw new Error(data.errors?.[0]?.message || data.message || 'Request failed');
		}

		return data;
	}

	private request<T>(endpoint: string, options: RequestInit = {}): Promise<ApiResponse<T>> {
		return this.fetchJson<ApiResponse<T>>(endpoint, options);
	}

	get<T = any>(endpoint: string): Promise<T> {
		return this.fetchJson<T>(endpoint);
	}

	post<T = any>(endpoint: string, body?: unknown): Promise<T> {
		return this.fetchJson<T>(endpoint, {
			method: 'POST',
			body: body === undefined ? undefined : JSON.stringify(body)
		});
	}

	// Authentication
	async login(email: string, password: string) {
		return this.request<AuthResponse>('/auth/login', {
			method: 'POST',
			body: JSON.stringify({ email, password })
		});
	}

	async register(
		firstName: string,
		lastName: string,
		email: string,
		password: string,
		role: string
	) {
		return this.request<AuthResponse>('/auth/register', {
			method: 'POST',
			body: JSON.stringify({ firstName, lastName, email, password, role })
		});
	}

	// Departments
	async getDepartments() {
		return this.request<ApiResponse<Department[]>>('/departments');
	}

	async createDepartment(dept: { name: string; code: string; parentDepartmentId?: number }) {
		return this.request<ApiResponse<Department>>('/departments', {
			method: 'POST',
			body: JSON.stringify(dept)
		});
	}

	//  other API methods
}

export const api = new ApiService();

export interface AuthResponse {
	token: string;
	email: string;
	roles: string[];
}
