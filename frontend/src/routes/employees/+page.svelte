<script lang="ts">
  import { api } from '#lib'
  import { onMount } from 'svelte'

  let employees: any[] = []
  let loading = true
  let error: string | null = null

  onMount(async () => {
    try {
      const resp = await api.get('/employees')
      employees = resp.data?.items || []
    } catch (e: any) {
      error = e.message
    } finally {
      loading = false
    }
  })
</script>

<div class="module-page">
	<div class="module-content module-card">
	<h1 class="module-title">Employee management</h1>
	<p class="module-subtitle">Keep employee records organized and easy to find.</p>

  {#if loading}
    <p class="text-gray-600">Loading employees...</p>
  {:else if error}
    <p class="module-error">Error: {error}</p>
  {:else}
    <div class="module-list">
      {#each employees as emp}
        <div class="module-row">
          <h3 class="font-medium">{emp.firstName} {emp.lastName}</h3>
          <p class="text-sm text-gray-500">Email: {emp.email}</p>
          <p class="text-sm text-gray-500">Department ID: {emp.departmentId}</p>
        </div>
      {/each}
    </div>
  {/if}
	</div>
</div>
