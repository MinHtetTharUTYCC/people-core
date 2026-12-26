<script lang="ts">
  import { api } from '#lib'
  import { onMount } from 'svelte'

  let leaveRequests: any[] = []
  let loading = true
  let error: string | null = null

  onMount(async () => {
    try {
      const resp = await api.get('/leave')
      leaveRequests = resp.data || []
    } catch (e: any) {
      error = e.message
    } finally {
      loading = false
    }
  })
</script>

<div class="module-page">
	<div class="module-content module-card">
	<h1 class="module-title">Leave requests</h1>
	<p class="module-subtitle">Review time away and help your team plan ahead.</p>

  {#if loading}
    <p class="text-gray-600">Loading leave requests...</p>
  {:else if error}
    <p class="module-error">Error: {error}</p>
  {:else}
    <div class="module-list">
      {#each leaveRequests as leave}
        <div class="module-row">
          <h3 class="font-medium">Leave #{leave.id}</h3>
          <p class="text-sm text-gray-500">Employee ID: {leave.employeeId}</p>
          <p class="text-sm text-gray-500">Type ID: {leave.leaveTypeId}</p>
          <p class="text-sm text-gray-500">Status: {leave.status}</p>
          <p class="text-sm text-gray-500">Reason: {leave.reason || '—'}</p>
        </div>
      {/each}
    </div>
  {/if}
	</div>
</div>
