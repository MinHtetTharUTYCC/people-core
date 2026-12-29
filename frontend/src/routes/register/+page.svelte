<script lang="ts">
	import { api, ApiError } from '#lib';
	import { useAuth } from '#lib/auth.ts';
	import { goto } from '$app/navigation';
	const auth = useAuth();
	import { onMount } from 'svelte';
	import Input from '../../components/ui/Input.svelte';
	import Button from '../../components/ui/Button.svelte';
	import FormError from '../../components/ui/FormError.svelte';
	import { firstFieldError } from '../../lib/forms';
	import type { ValidationError } from '../../types/api';

	let firstName = '';
	let lastName = '';
	let email = '';
	let password = '';
	let role = 'Employee';
	let error: string | null = null;
	let validationErrors: ValidationError[] = [];
	let isLoading = false;

	onMount(() => {
		error = null;
		validationErrors = [];
	});

	const register = async (event: SubmitEvent) => {
		event.preventDefault();
		isLoading = true;
		error = null;
		validationErrors = [];

		try {
			const resp = await api.register(firstName, lastName, email, password, role);

			if (resp.success && resp.data) {
				auth.accept(resp.data);
				await goto('/dashboard');
			} else {
				error = resp.message || 'Registration failed';
				validationErrors = resp.errors ?? [];
			}
		} catch (e) {
			if (e instanceof ApiError) {
				error = e.message;
				validationErrors = e.errors;
			} else {
				error = e instanceof Error ? e.message : 'Registration failed';
			}
		} finally {
			isLoading = false;
		}
	};
</script>

<div class="flex min-h-screen items-center justify-center bg-gray-100 p-6">
	<div class="w-full max-w-md rounded-lg bg-white p-8 shadow-xl">
		<h2 class="mb-6 text-center text-2xl font-bold">Register</h2>

		{#if error || validationErrors.length > 0}
			<div class="mb-4"><FormError message={error} errors={validationErrors} /></div>
		{/if}

		<form onsubmit={register} class="space-y-6">
				<div>
					<label for="first-name" class="mb-2 block text-sm font-medium text-gray-700">
						First Name
					</label>
					<Input
						id="first-name"
						bind:value={firstName}
						placeholder="John"
						ariaInvalid={!!firstFieldError(validationErrors, 'firstName')}
						ariaDescribedby={firstFieldError(validationErrors, 'firstName') ? 'first-name-error' : undefined}
					/>
					{#if firstFieldError(validationErrors, 'firstName')}<p id="first-name-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'firstName')}</p>{/if}
				</div>

				<div>
					<label for="last-name" class="mb-2 block text-sm font-medium text-gray-700">
						Last Name
					</label>
					<Input
						id="last-name"
						bind:value={lastName}
						placeholder="Doe"
						ariaInvalid={!!firstFieldError(validationErrors, 'lastName')}
						ariaDescribedby={firstFieldError(validationErrors, 'lastName') ? 'last-name-error' : undefined}
					/>
					{#if firstFieldError(validationErrors, 'lastName')}<p id="last-name-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'lastName')}</p>{/if}
				</div>

				<div>
					<label for="register-email" class="mb-2 block text-sm font-medium text-gray-700">
						Email
					</label>
					<Input
						id="register-email"
						type="email"
						bind:value={email}
						placeholder="john@example.com"
						ariaInvalid={!!firstFieldError(validationErrors, 'email')}
						ariaDescribedby={firstFieldError(validationErrors, 'email') ? 'register-email-error' : undefined}
					/>
					{#if firstFieldError(validationErrors, 'email')}<p id="register-email-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'email')}</p>{/if}
				</div>

				<div>
					<label for="register-password" class="mb-2 block text-sm font-medium text-gray-700">
						Password
					</label>
					<Input
						id="register-password"
						type="password"
						bind:value={password}
						ariaInvalid={!!firstFieldError(validationErrors, 'password')}
						ariaDescribedby={firstFieldError(validationErrors, 'password') ? 'register-password-error' : undefined}
						placeholder="••••••••"
					/>
					{#if firstFieldError(validationErrors, 'password')}<p id="register-password-error" class="mt-1 text-sm text-red-700">{firstFieldError(validationErrors, 'password')}</p>{/if}
				</div>

				<p class="text-sm text-gray-500">New accounts are registered as employees. HR and admin accounts are created by an administrator.</p>

				<div>
					<Button type="submit" fullWidth loading={isLoading} loadingLabel="Creating account">
						Create account
					</Button>
				</div>
			</form>
	</div>
</div>
