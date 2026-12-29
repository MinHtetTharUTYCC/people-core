import type { ApiResponse, Department, ValidationError } from '../types/api';

export class ApiError extends Error {
	constructor(
		public status: number,
		message: string,
		public errors: ValidationError[] = []
	) {
		super(message);
		this.name = 'ApiError';
	}
}

function validationErrorsFrom(data: any): ValidationError[] {
	const rawErrors = data?.errors;
	if (!rawErrors) return [];

	if (Array.isArray(rawErrors)) {
		return rawErrors
			.map((error) => ({
				field: typeof error?.field === 'string' ? error.field : '',
				message:
					typeof error === 'string'
						? error
						: typeof error?.message === 'string'
							? error.message
							: ''
			}))
			.filter((error) => error.message);
	}

	if (typeof rawErrors === 'object') {
		return Object.entries(rawErrors).flatMap(([field, messages]) => {
			const values = Array.isArray(messages) ? messages : [messages];
			return values
				.filter((message): message is string => typeof message === 'string' && message.length > 0)
				.map((message) => ({ field, message }));
		});
	}

	return [];
}

class ApiService {
	private csrfToken: string | null = null;
	private csrfPending: Promise<string> | null = null;

	resetCsrf() {
		this.csrfToken = null;
		this.csrfPending = null;
	}

	private async csrf(): Promise<string> {
		if (this.csrfToken) return this.csrfToken;
		if (!this.csrfPending) {
			this.csrfPending = this.fetchJson<ApiResponse<{ requestToken: string }>>('/auth/csrf')
				.then((response) => {
					if (!response.data?.requestToken)
						throw new Error('Unable to initialize request protection');
					this.csrfToken = response.data.requestToken;
					return this.csrfToken;
				})
				.finally(() => {
					this.csrfPending = null;
				});
		}
		return this.csrfPending;
	}

	private async fetchJson<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
		const headers = new Headers(options.headers);
		if (options.body !== undefined) headers.set('Content-Type', 'application/json');
		const method = (options.method ?? 'GET').toUpperCase();
		if (!['GET', 'HEAD', 'OPTIONS'].includes(method)) {
			headers.set('X-CSRF-TOKEN', await this.csrf());
		}
		const response = await fetch(`/api${endpoint}`, {
			...options,
			credentials: 'same-origin',
			headers
		});
		const text = await response.text();
		let data: any = null;
		try {
			data = text ? JSON.parse(text) : null;
		} catch {
			/* Handle non-JSON errors below. */
		}
		if (!response.ok) {
			if (response.status === 401 && endpoint !== '/auth/login' && typeof window !== 'undefined') {
				this.resetCsrf();
				window.dispatchEvent(new Event('peoplecore:unauthorized'));
			}
			const fallback =
				response.status === 403
					? 'Access denied'
					: response.status === 401
					? 'Your session has expired. Please log in.'
					: `Request failed (${response.status})`;
			const errors = validationErrorsFrom(data);
			const message =
				data?.message ||
				(errors.length > 0 ? 'Please correct the highlighted fields.' : null) ||
				(data?.title && data.title !== 'One or more validation errors occurred.'
					? data.title
					: null) ||
				fallback;
			throw new ApiError(
				response.status,
				message,
				errors
			);
		}
		if (text && data === null) throw new Error('The server returned an unexpected response');
		return data as T;
	}

	async me() {
		return this.request<AuthResponse>('/auth/me');
	}

	async logout() {
		await this.post('/auth/logout');
		this.resetCsrf();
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
	async login(email: string, password: string, rememberMe = false) {
		const response = await this.request<AuthResponse>('/auth/login', {
			method: 'POST',
			body: JSON.stringify({ email, password, rememberMe })
		});
		this.resetCsrf();
		return response;
	}

	async register(
		firstName: string,
		lastName: string,
		email: string,
		password: string,
		role: string
	) {
		const response = await this.request<AuthResponse>('/auth/register', {
			method: 'POST',
			body: JSON.stringify({ firstName, lastName, email, password, role })
		});
		this.resetCsrf();
		return response;
	}

	// Departments
	async getDepartments() {
		return this.request<Department[]>('/departments');
	}

	async createDepartment(dept: { name: string; code: string; parentDepartmentId?: number }) {
		return this.request<Department>('/departments', {
			method: 'POST',
			body: JSON.stringify(dept)
		});
	}

	//  other API methods
}

export const api = new ApiService();

export interface AuthResponse {
	email: string;
	roles: string[];
}
