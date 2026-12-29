<script lang="ts">
	import { api, ApiError } from '#lib';
	import { useAuth } from '#lib/auth.ts';
	import { goto } from '$app/navigation';
	const auth = useAuth();
	let rememberMe = false;
	import { onMount } from 'svelte';
	import Input from '../../components/ui/Input.svelte';
	import Button from '../../components/ui/Button.svelte';
	import FormError from '../../components/ui/FormError.svelte';
	import { firstFieldError } from '../../lib/forms';
	import type { ValidationError } from '../../types/api';

	let email = '';
	let password = '';
	let error: string | null = null;
	let validationErrors: ValidationError[] = [];
	let isLoading = false;

	onMount(() => {
		error = null;
		validationErrors = [];
	});

	const login = async (event: SubmitEvent) => {
		event.preventDefault();
		isLoading = true;
		error = null;
		validationErrors = [];

		try {
			const resp = await api.login(email, password, rememberMe);

			if (resp.success && resp.data) {
				auth.accept(resp.data);
				await goto('/dashboard');
			} else {
				error = resp.message || 'Login failed';
				validationErrors = resp.errors ?? [];
			}
		} catch (e) {
			if (e instanceof ApiError) {
				error = e.message;
				validationErrors = e.errors;
			} else {
				error = e instanceof Error ? e.message : 'Login failed';
			}
		} finally {
			isLoading = false;
		}
	};
</script>

<div class="flex min-h-screen items-center justify-center bg-gray-100 p-6">
	<div class="w-full max-w-md rounded-lg bg-white p-8 shadow-xl">
		<h2 class="mb-6 text-center text-2xl font-bold">Login to PeopleCore</h2>

		{#if error || validationErrors.length > 0}
			<div class="mb-4"><FormError message={error} errors={validationErrors} /></div>
		{/if}

		{#if isLoading}
			<p class="mb-4 text-sm text-gray-500">Logging in...</p>
		{/if}

		<form onsubmit={login} class="space-y-4">
			<div>
				<label for="login-email" class="mb-2 block text-sm font-medium text-gray-700">Email</label>
				<Input
					id="login-email"
					type="email"
					bind:value={email}
					placeholder="john@example.com"
					ariaInvalid={!!firstFieldError(validationErrors, 'email')}
					ariaDescribedby={firstFieldError(validationErrors, 'email') ? 'login-email-error' : undefined}
				/>
				{#if firstFieldError(validationErrors, 'email')}<p id="login-email-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'email')}</p>{/if}
			</div>

			<div>
				<label for="login-password" class="mb-2 block text-sm font-medium text-gray-700">Password</label>
				<Input
					id="login-password"
					type="password"
					bind:value={password}
					placeholder="Password"
					ariaInvalid={!!firstFieldError(validationErrors, 'password')}
					ariaDescribedby={firstFieldError(validationErrors, 'password') ? 'login-password-error' : undefined}
				/>
				{#if firstFieldError(validationErrors, 'password')}<p id="login-password-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'password')}</p>{/if}
			</div>

			<label class="flex items-center gap-2 text-sm">
				<input type="checkbox" bind:checked={rememberMe} /> Remember me for seven days
			</label>

			<div>
				<Button type="submit" fullWidth loading={isLoading} loadingLabel="Signing in">
					Sign in
				</Button>
			</div>
		</form>
	</div>
</div>
