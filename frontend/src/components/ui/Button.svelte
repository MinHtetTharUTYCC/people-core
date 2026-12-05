<script>
	export let variant = 'primary'; // primary | secondary | danger
	export let disabled = false;
	export let loading = false;
</script>

<button class="btn btn-primary disabled:opacity-50 {loading && 'spinner spinner-inline'}" disabled={disabled || loading}>
	{#if loading}
		<span> Processing</span>
	{:else}
		<slot></slot>
	{/if}
</button>

<style>
	.btn {
		padding: 0.75rem 1.5rem;
		border-radius: 6px;
		font-weight: 500;
		cursor: pointer;
		border: none;
		transition: opacity 0.2s;
		font-size: 0.875rem;
	}
	.btn-primary {
		background: #3b82f6;
		color: white;
	}
	.btn-primary:hover {
		opacity: 0.9;
	}
	.btn-secondary {
		background: #6b7280;
		color: white;
	}
	.btn-danger {
		background: #ef4444;
		color: white;
	}
	.disabled {
		opacity: 0.5;
		cursor: not-allowed;
	}
	.spinner {
		display: inline-block;
		width: 16px;
		height: 16px;
		border: 2px solid currentColor;
		border-radius: 50%;
		border-top-color: transparent;
		animation: spin 1s linear infinite;
	}
	@keyframes spin {
		to {
			transform: rotate(360deg);
		}
	}
</style>
