import { getContext } from 'svelte';
import { writable } from 'svelte/store';
import { api, ApiError, type AuthResponse } from './api';

export const AUTH_CONTEXT = Symbol('auth');

// Created by the layout, never shared between server-rendered requests.
export function createAuth() {
	const state = writable<{ user: AuthResponse | null; loading: boolean; error: string | null }>({
		user: null,
		loading: true,
		error: null
	});
	let pending: Promise<void> | null = null;
	let sessionKnown = false;
	return {
		subscribe: state.subscribe,
		accept(user: AuthResponse) {
			sessionKnown = true;
			state.set({ user, loading: false, error: null });
		},
		clear() {
			sessionKnown = false;
			state.set({ user: null, loading: false, error: null });
		},
		restore() {
			if (pending) return pending;
			// Revalidate quietly after the first successful check so route changes do not
			// replace the current page with a full-screen loading state.
			const silent = sessionKnown;
			state.update((s) => ({ ...s, loading: !silent, error: null }));
			pending = api
				.me()
				.then((response) => {
					if (!response.data) throw new Error('Unable to load your session');
					sessionKnown = true;
					state.set({ user: response.data, loading: false, error: null });
				})
				.catch((error) => {
					if (error instanceof ApiError && error.status === 401) {
						sessionKnown = false;
						state.set({ user: null, loading: false, error: null });
					} else {
						state.update((s) => ({
							...s,
							loading: false,
							error: silent && sessionKnown ? null : error instanceof Error ? error.message : 'Unable to load your session'
						}));
					}
				})
				.finally(() => {
					pending = null;
				});
			return pending;
		}
	};
}

export function useAuth() {
	return getContext<ReturnType<typeof createAuth>>(AUTH_CONTEXT);
}
