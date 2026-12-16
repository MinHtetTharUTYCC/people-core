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

<div class="p-6 bg-white rounded-lg shadow-md max-w-2xl mx-auto">
  <h2 class="text-2xl font-bold text-gray-900 mb-6">Department Management</h2>

  {#if loading}
    <p class="text-gray-600">Loading departments...</p>
  {:else if error}
    <p class="text-red-600">Error: {error}</p>
  {:else}
    <div class="space-y-4">
      {#each departments as dept}
        <div class="p-4 border rounded-md hover:bg-gray-50">
          <h3 class="font-medium">{dept.code} - {dept.name}</h3>
          <p class="text-sm text-gray-500">Parent ID: {dept.parentDepartmentId || '—'}</p>
        </div>
      {/each}
    </div>
  {/if}
</div>
