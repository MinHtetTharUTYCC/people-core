<script>
  export let status = 'active'; // active | inactive | terminated | pending | approved | rejected

  $: classes = {
    'status-badge': true,
    'status-active': status === 'active',
    'status-inactive': status === 'inactive',
    'status-terminated': status === 'terminated',
    'status-pending': status === 'pending',
    'status-approved': status === 'approved',
    'status-rejected': status === 'rejected'
  };
</script>

<span class={classes}>

  {#if status === 'active'}
    Active
  {:else if status === 'inactive'}
    Inactive
  {:else if status === 'terminated'}
    Terminated
  {:else if status === 'pending'}
    Pending
  {:else if status === 'approved'}
    Approved
  {:else if status === 'rejected'}
    Rejected
  {/if}
</span>

<style>
  .status-badge {
    padding: 0.25rem 0.75rem;
    border-radius: 4px;
    font-size: 0.75rem;
    font-weight: 500;
    text-transform: capitalize;
  }
  .status-active { background: #d1fae5; color: #059669; }
  .status-inactive { background: #f3f4f6; color: #6b7280; }
  .status-terminated { background: #fee2e2; color: #dc2626; }
  .status-pending { background: #fef3c7; color: #d97706; }
  .status-approved { background: #d1fae5; color: #059669; }
  .status-rejected { background: #fee2e2; color: #dc2626; }
</style>