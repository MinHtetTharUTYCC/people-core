<script lang="ts">
	import { api } from '#lib';
	import { useAuth } from '#lib/auth.ts';
	import { goto } from '$app/navigation';
	const auth = useAuth();
	let rememberMe = false;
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
			const resp = await api.login(email, password, rememberMe);

			if (resp.success && resp.data) {
				auth.accept(resp.data);
				await goto('/dashboard');
			} else {
				error = resp.errors?.[0]?.message || resp.message || 'Login failed';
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
		<h2 class="mb-6 text-center text-2xl font-bold">Login to PeopleCore</h2>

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

			<label class="flex items-center gap-2 text-sm">
				<input type="checkbox" bind:checked={rememberMe} /> Remember me for seven days
			</label>

			<div>
				<button
					type="submit"
					disabled={isLoading}
					class="btn btn-primary w-full cursor-pointer rounded-lg bg-cyan-500 px-4 py-2 text-white hover:bg-cyan-600"
				>
					Login
				</button>
			</div>
		</form>
	</div>
</div>
