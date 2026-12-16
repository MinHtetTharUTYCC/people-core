<script lang="ts">
  import { api } from '#lib'
  import { onMount } from 'svelte'

  let payRuns: any[] = []
  let salaryComponents: any[] = []
  let loading = true
  let error: string | null = null

  onMount(async () => {
    try {
      const [prResp, scResp] = await Promise.all([
        api.get('/pay-runs'),
        api.get('/salary-components')
      ])
      payRuns = prResp.data || []
      salaryComponents = scResp.data || []
    } catch (e: any) {
      error = e.message
    } finally {
      loading = false
    }
  })
</script>

<div class="p-6 bg-white rounded-lg shadow-md max-w-3xl mx-auto">
  <h2 class="text-2xl font-bold text-gray-900 mb-6">Payroll Dashboard</h2>

  {#if loading}
    <p class="text-gray-600">Loading payroll data...</p>
  {:else if error}
    <p class="text-red-600">Error: {error}</p>
  {:else}
    <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
      <div class="p-4 rounded-md bg-gray-50">
        <h3 class="font-medium">Pay Runs</h3>
        <p class="text-3xl font-bold">{payRuns.length}</p>
        <p class="text-sm text-gray-500">Total pay runs</p>
      </div>
      <div class="p-4 rounded-md bg-gray-50">
        <h3 class="font-medium">Salary Components</h3>
        <p class="text-3xl font-bold">{salaryComponents.length}</p>
        <p class="text-sm text-gray-500">Total components</p>
      </div>
    </div>
    <div class="space-y-4">
      <h3 class="font-medium text-sm">Recent Pay Runs</h3>
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-gray-200">
          <thead>
            <tr class="bg-gray-50">
              <th class="py-3 px-6 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Employee ID</th>
              <th class="py-3 px-6 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Period</th>
              <th class="py-3 px-6 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Net Pay</th>
              <th class="py-3 px-6 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Status</th>
            </tr>
          </thead>
          <tbody>
            {#each payRuns as pr}
            <tr class="hover:bg-gray-50">
              <td class="py-4 px-6 text-sm font-medium text-gray-900">{pr.employeeId}</td>
              <td class="py-4 px-6 text-sm text-gray-500">{pr.periodStart} - {pr.periodEnd}</td>
              <td class="py-4 px-6 text-lg font-bold text-primary">{pr.netPay}</td>
              <td class="py-4 px-6 text-sm text-gray-500">{pr.status}</td>
            </tr>
            {/each}
          </tbody>
        </table>
      </div>
    </div>
  {/if}
</div>
