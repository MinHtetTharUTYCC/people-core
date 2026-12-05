<script>
	export let type = 'text'; // text | email | password
	export let placeholder = '';
	export let disabled = false;
	export let id = undefined;
	export let value = '';
	let inputRef;
</script>

<input
	{type}
	{placeholder}
	{disabled}
	{id}
	bind:value
	bind:this={inputRef}
	class="focus:ring-primary focus:ring-offset-white focus:border-primary w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm transition-colors focus:ring-2 focus:outline-none"
/>


