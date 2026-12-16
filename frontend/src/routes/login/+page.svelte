<script lang="ts">
	import { api } from '#lib';
	import { onMount } from 'svelte';
	import Input from '../../components/ui/Input.svelte';

	let email = '';
	let password = '';
	let error: string | null = null;
	let isLoading = false;

	onMount(() => {
		error = null;
	});

	const login = async (event: SubmitEvent) => {
		event.preventDefault();
		isLoading = true;
		error = null;

		try {
			const resp = await api.login(email, password);

			if (resp.data?.token) {
				sessionStorage.setItem('auth_token', resp.data.token);
				sessionStorage.setItem('auth_roles', JSON.stringify(resp.data.roles ?? []));
				sessionStorage.setItem('auth_email', resp.data.email ?? email);
				window.location.href = '/dashboard';
			} else {
				error = resp.errors?.[0]?.message || 'Login failed';
			}
		} catch (e: any) {
			error = e.message || 'Login failed';
		} finally {
			isLoading = false;
		}
	};
</script>

<div class="flex min-h-screen items-center justify-center bg-gray-100 p-6">
	<div class="w-full max-w-md rounded-lg bg-white p-8 shadow-xl">
		<h2 class="mb-6 text-center text-2xl font-bold">Login</h2>

		{#if error}
			<p class="mb-4 text-sm text-red-600">Error: {error}</p>
		{/if}

		{#if isLoading}
			<p class="mb-4 text-sm text-gray-500">Logging in...</p>
		{/if}

		<form onsubmit={login} class="space-y-4">
			<div>
				<!-- svelte-ignore a11y_label_has_associated_control -->
				<label class="mb-2 block text-sm font-medium text-gray-700">Email</label>
				<Input type="email" bind:value={email} placeholder="john@example.com" />
			</div>

			<div>
				<!-- svelte-ignore a11y_label_has_associated_control -->
				<label class="mb-2 block text-sm font-medium text-gray-700">Password</label>
				<Input type="password" bind:value={password} placeholder="••••••••" />
			</div>

			<div>
				<button type="submit" class="btn btn-primary w-full">Login</button>
			</div>
		</form>
	</div>
</div>
