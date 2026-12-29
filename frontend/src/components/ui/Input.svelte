<script lang="ts">
	let {
		type = 'text',
		placeholder = '',
		disabled = false,
		id,
		name,
		ariaInvalid,
		ariaDescribedby,
		value = $bindable('')
	}: {
		type?: string;
		placeholder?: string;
		disabled?: boolean;
		id?: string;
		name?: string;
		ariaInvalid?: boolean;
		ariaDescribedby?: string;
		value?: string;
	} = $props();
</script>

<input
	{type}
	{placeholder}
	{disabled}
	{id}
	{name}
	aria-invalid={ariaInvalid}
	aria-describedby={ariaDescribedby}
	bind:value
	class="focus:ring-primary focus:border-primary w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm transition-colors focus:ring-2 focus:ring-offset-white focus:outline-none"
/>
