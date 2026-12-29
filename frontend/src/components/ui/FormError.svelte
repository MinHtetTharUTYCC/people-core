<script lang="ts">
	import type { ValidationError } from '../../types/api';

	let { message = null, errors = [] }: { message?: string | null; errors?: ValidationError[] } =
		$props();
	let visibleErrors = $derived(errors.filter((error) => error.message));
</script>

{#if message || visibleErrors.length > 0}
	<div
		class="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800"
		role="alert"
		aria-live="polite"
	>
		{#if message}<p class="font-medium">{message}</p>{/if}
		{#if visibleErrors.length > 0}
			<ul class={message ? 'mt-2 list-disc space-y-1 pl-5' : 'list-disc space-y-1 pl-5'}>
				{#each visibleErrors as error}
					<li>{error.message}</li>
				{/each}
			</ul>
		{/if}
	</div>
{/if}
