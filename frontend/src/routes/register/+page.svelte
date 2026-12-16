<script lang="ts">
  import { api } from '#lib'
  import { onMount } from 'svelte'
	import Input from '../../components/ui/Input.svelte';

  let firstName = ''
  let lastName = ''
  let email = ''
  let password = ''
  let role = 'Employee'
  let error: string | null = null
  let isLoading = false

  onMount(() => {
    error = null
  })

  const register = async (event: SubmitEvent) => {
    event.preventDefault()
    isLoading = true
    error = null
     
    try {
      const resp = await api.register(firstName, lastName, email, password, role)
       
      if (resp.data?.token) {
        sessionStorage.setItem('auth_token', resp.data.token)
        sessionStorage.setItem('auth_roles', JSON.stringify(resp.data.roles ?? []))
        sessionStorage.setItem('auth_email', resp.data.email ?? email)
        window.location.href = '/dashboard'
      } else {
        error = resp.errors?.[0]?.message || 'Registration failed'
      }
    } catch (e: any) {
      error = e.message || 'Registration failed'
    } finally {
      isLoading = false
    }
  }
</script>

<div class="min-h-screen bg-gray-100 p-6 flex items-center justify-center">
  <div class="max-w-md w-full bg-white rounded-lg shadow-xl p-8">
    <h2 class="text-2xl font-bold text-center mb-6">Register</h2>
     
    {#if error}
      <p class="text-red-600 text-sm mb-4">Error: {error}</p>
    {/if}
     
    {#if isLoading}
      <p class="text-gray-500 text-sm mb-4">Registering...</p>
    {:else}
    
    <form onsubmit={register} class="space-y-6">
      <div>
        <label for="first-name" class="block text-sm font-medium text-gray-700 mb-2">First Name</label>
        <Input id="first-name" bind:value={firstName} placeholder="John" />
      </div>
      
      <div>
        <label for="last-name" class="block text-sm font-medium text-gray-700 mb-2">Last Name</label>
        <Input id="last-name" bind:value={lastName} placeholder="Doe" />
      </div>
      
      <div>
        <label for="register-email" class="block text-sm font-medium text-gray-700 mb-2">Email</label>
        <Input id="register-email" type="email" bind:value={email} placeholder="john@example.com" />
      </div>
      
      <div>
        <label for="register-password" class="block text-sm font-medium text-gray-700 mb-2">Password</label>
        <Input id="register-password" type="password" bind:value={password} placeholder="••••••••" />
      </div>
      
      <div class="flex items-center gap-4">
        <label class="flex items-center">
          <input type="radio" name="role" value="Employee" bind:group={role} class="rounded border-gray-300 w-4 h-4 focus:ring-primary" />
          Employee
        </label>
        <label class="flex items-center">
          <input type="radio" name="role" value="HR" bind:group={role} class="rounded border-gray-300 w-4 h-4 focus:ring-primary" />
          HR
        </label>
        <label class="flex items-center">
          <input type="radio" name="role" value="Admin" bind:group={role} class="rounded border-gray-300 w-4 h-4 focus:ring-primary" />
          Admin
        </label>
      </div>
      
      <div>
        <button type="submit" class="btn btn-primary w-full">Register</button>
      </div>
    </form>
    {/if}
  </div>
</div>
