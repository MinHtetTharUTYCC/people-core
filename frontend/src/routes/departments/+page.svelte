<script lang="ts">
  import { api } from '#lib'
  import { onMount } from 'svelte'

  let departments: any[] = []
  let loading = true
  let error: string | null = null

  onMount(async () => {
    try {
      const resp = await api.get('/departments')
      departments = resp.data || []
    } catch (e: any) {
      error = e.message
    } finally {
      loading = false
    }
  })
</script>

<div class="module-page">
	<div class="module-content module-card">
	<h1 class="module-title">Department management</h1>
	<p class="module-subtitle">Keep teams and your organization structure in order.</p>

  {#if loading}
    <p class="text-gray-600">Loading departments...</p>
  {:else if error}
    <p class="module-error">Error: {error}</p>
  {:else}
    <div class="module-list">
      {#each departments as dept}
        <div class="module-row">
          <h3 class="font-medium">{dept.code} - {dept.name}</h3>
          <p class="text-sm text-gray-500">Parent ID: {dept.parentDepartmentId || '—'}</p>
        </div>
      {/each}
    </div>
  {/if}
	</div>
</div>
