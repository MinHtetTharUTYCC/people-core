<script lang="ts">
	import { api } from '#lib';
	import { useAuth } from '#lib/auth.ts';
	import { goto } from '$app/navigation';
	const auth = useAuth();
	import { onMount } from 'svelte';
	import Input from '../../components/ui/Input.svelte';

	let firstName = '';
	let lastName = '';
	let email = '';
	let password = '';
	let role = 'Employee';
	let error: string | null = null;
	let isLoading = false;

	onMount(() => {
		error = null;
	});

	const register = async (event: SubmitEvent) => {
		event.preventDefault();
		isLoading = true;
		error = null;

		try {
			const resp = await api.register(firstName, lastName, email, password, role);

			if (resp.success && resp.data) {
				auth.accept(resp.data);
				await goto('/dashboard');
			} else {
				error = resp.errors?.[0]?.message || 'Registration failed';
			}
		} catch (e: any) {
			error = e.message || 'Registration failed';
		} finally {
			isLoading = false;
		}
	};
</script>

<div class="flex min-h-screen items-center justify-center bg-gray-100 p-6">
	<div class="w-full max-w-md rounded-lg bg-white p-8 shadow-xl">
		<h2 class="mb-6 text-center text-2xl font-bold">Register</h2>

		{#if error}
			<p class="mb-4 text-sm text-red-600">Error: {error}</p>
		{/if}

		{#if isLoading}
			<p class="mb-4 text-sm text-gray-500">Registering...</p>
		{:else}
			<form onsubmit={register} class="space-y-6">
				<div>
					<label for="first-name" class="mb-2 block text-sm font-medium text-gray-700">
						First Name
					</label>
					<Input id="first-name" bind:value={firstName} placeholder="John" />
				</div>

				<div>
					<label for="last-name" class="mb-2 block text-sm font-medium text-gray-700">
						Last Name
					</label>
					<Input id="last-name" bind:value={lastName} placeholder="Doe" />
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
					/>
				</div>

				<div>
					<label for="register-password" class="mb-2 block text-sm font-medium text-gray-700">
						Password
					</label>
					<Input
						id="register-password"
						type="password"
						bind:value={password}
						placeholder="••••••••"
					/>
				</div>

				<div class="flex items-center gap-4">
					<label class="flex items-center">
						<input
							type="radio"
							name="role"
							value="Employee"
							bind:group={role}
							class="focus:ring-primary h-4 w-4 rounded border-gray-300"
						/>
						Employee
					</label>
					<label class="flex items-center">
						<input
							type="radio"
							name="role"
							value="HR"
							bind:group={role}
							class="focus:ring-primary h-4 w-4 rounded border-gray-300"
						/>
						HR
					</label>
					<label class="flex items-center">
						<input
							type="radio"
							name="role"
							value="Admin"
							bind:group={role}
							class="focus:ring-primary h-4 w-4 rounded border-gray-300"
						/>
						Admin
					</label>
				</div>

				<div>
					<button type="submit" class="btn btn-primary w-full">Register</button>
				</div>
			</form>
		{/if}
	</div>
</div>
