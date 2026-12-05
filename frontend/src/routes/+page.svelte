<script lang="ts">
	import { api } from '#lib';
	import { onMount } from 'svelte';

	let authStatus: { status: string } | null = $state(null);
	let isLoading = $state(true);
	let error = $state<string | null>(null);

	onMount(async () => {
		try {
			authStatus = await api.get<{ status: string }>('/health/auth');
		} catch (e: any) {
			error = e.message;
		} finally {
			isLoading = false;
		}
	});
</script>

<header class="flex h-20 items-center justify-center gap-4 bg-blue-200">
	<h1 class="text-xl font-bold">People Core HRIS Dashboard</h1>
	{#if error}
		<p class="error">Error: {error}</p>
	{:else if isLoading}
		<p>...</p>
	{:else if authStatus}
		<p>{authStatus.status}</p>
	{/if}
</header>
<main>
	<!-- Dashboard content -->
</main>
