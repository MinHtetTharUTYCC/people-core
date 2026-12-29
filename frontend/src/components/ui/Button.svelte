<script lang="ts">
	import type { Snippet } from 'svelte';

	type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'ghost';
	type ButtonSize = 'sm' | 'md' | 'lg';

	let {
		variant = 'primary',
		type = 'button',
		size = 'md',
		disabled = false,
		loading = false,
		loadingLabel = 'Processing…',
		href = '',
		fullWidth = false,
		className = '',
		onclick,
		children
	}: {
		variant?: ButtonVariant;
		type?: 'button' | 'submit' | 'reset';
		size?: ButtonSize;
		disabled?: boolean;
		loading?: boolean;
		loadingLabel?: string;
		href?: string;
		fullWidth?: boolean;
		className?: string;
		onclick?: (event: MouseEvent) => void;
		children?: Snippet;
	} = $props();
</script>

{#if href}
	<a
		class="btn btn-{variant} btn-{size} {fullWidth ? 'btn-full' : ''} {className}"
		href={disabled ? undefined : href}
		aria-disabled={disabled ? 'true' : undefined}
		tabindex={disabled ? -1 : undefined}
		onclick={disabled ? (event) => event.preventDefault() : onclick}
	>
		{#if children}{@render children()}{/if}
	</a>
{:else}
	<button
		{type}
		class="btn btn-{variant} btn-{size} {fullWidth ? 'btn-full' : ''} {className}"
		disabled={disabled || loading}
		aria-busy={loading ? 'true' : undefined}
		onclick={onclick}
	>
		{#if loading}
			<span class="btn-spinner" aria-hidden="true"></span>
			<span>{loadingLabel}</span>
		{:else}
			{#if children}{@render children()}{/if}
		{/if}
	</button>
{/if}

<style>
	.btn {
		box-sizing: border-box;
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: 0.55rem;
		border: 1px solid transparent;
		border-radius: 7px;
		font-family: inherit;
		font-weight: 650;
		cursor: pointer;
		font-size: 0.8125rem;
		line-height: 1.2;
		flex-shrink: 0;
		white-space: nowrap;
		text-decoration: none;
		transition:
			background-color 160ms ease,
			border-color 160ms ease,
			color 160ms ease,
			box-shadow 160ms ease,
			transform 160ms ease;
	}
	.btn-sm {
		min-height: 34px;
		padding: 0.5rem 0.75rem;
	}
	.btn-md {
		min-height: 42px;
		padding: 0.7rem 1rem;
	}
	.btn-lg {
		min-height: 48px;
		padding: 0.8rem 1.25rem;
		font-size: 0.875rem;
	}
	.btn-full {
		width: 100%;
	}
	.btn-primary {
		background: #176b68;
		border-color: #176b68;
		color: white;
	}
	.btn-primary:hover {
		background: #105552;
		border-color: #105552;
	}
	.btn-secondary {
		background: white;
		border-color: #cbd8e2;
		color: #203c58;
	}
	.btn-secondary:hover {
		background: #eaf1f7;
		border-color: #b9c9d5;
	}
	.btn-danger {
		background: #a33a3a;
		border-color: #a33a3a;
		color: white;
	}
	.btn-danger:hover {
		background: #842f32;
		border-color: #842f32;
	}
	.btn-ghost {
		background: transparent;
		border-color: transparent;
		color: #586b7c;
	}
	.btn-ghost:hover {
		background: #eaf1f7;
		color: #176b68;
	}
	.btn:focus-visible {
		outline: 3px solid rgb(23 107 104 / 28%);
		outline-offset: 3px;
	}
	.btn:active:not(:disabled) {
		transform: translateY(1px);
	}
	.btn:disabled,
	.btn[aria-disabled='true'] {
		opacity: 0.56;
		cursor: not-allowed;
	}
	.btn-spinner {
		display: inline-block;
		width: 0.9rem;
		height: 0.9rem;
		border: 2px solid currentColor;
		border-radius: 50%;
		border-top-color: transparent;
		animation: button-spin 0.75s linear infinite;
	}
	@keyframes button-spin {
		to {
			transform: rotate(360deg);
		}
	}
	@media (prefers-reduced-motion: reduce) {
		.btn,
		.btn-spinner {
			transition: none;
			animation: none;
		}
	}
</style>
