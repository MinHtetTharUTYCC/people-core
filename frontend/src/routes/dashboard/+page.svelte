<script lang="ts">
	import { onMount } from 'svelte';

	type Role = 'Employee' | 'HR' | 'Admin';

	let role: Role = $state('Employee');
	let email = $state('');

	const roleFromStorage = (): Role => {
		try {
			const roles = JSON.parse(sessionStorage.getItem('auth_roles') ?? '[]') as string[];
			if (roles.includes('Admin')) return 'Admin';
			if (roles.includes('HR')) return 'HR';
		} catch {
			// Use the employee experience when role data is unavailable.
		}
		return 'Employee';
	};

	onMount(() => {
		if (!sessionStorage.getItem('auth_token')) {
			window.location.href = '/login';
			return;
		}
		role = roleFromStorage();
		email = sessionStorage.getItem('auth_email') ?? '';
	});

	const logout = () => {
		sessionStorage.clear();
		window.location.href = '/';
	};

	const isStaff = () => role === 'HR' || role === 'Admin';
</script>

<svelte:head><title>{role} dashboard | PeopleCore</title></svelte:head>

<div class="min-h-screen bg-slate-50 text-slate-950">
	<header class="border-b border-slate-200 bg-white">
		<div class="mx-auto flex max-w-7xl items-center justify-between px-6 py-4 lg:px-8">
			<a href="/dashboard" class="flex items-center gap-3"><span class="grid h-9 w-9 place-items-center rounded-xl bg-slate-950 font-black text-cyan-300">P</span><span class="font-semibold">PeopleCore</span></a>
			<div class="flex items-center gap-4"><div class="hidden text-right sm:block"><p class="text-sm font-medium">{email || 'Signed-in user'}</p><p class="text-xs text-slate-500">{role}</p></div><button onclick={logout} class="rounded-lg border border-slate-200 px-3 py-2 text-sm font-medium hover:bg-slate-50">Log out</button></div>
		</div>
	</header>

	<div class="mx-auto grid max-w-7xl gap-8 px-6 py-8 lg:grid-cols-[220px_1fr] lg:px-8">
		<aside class="rounded-2xl border border-slate-200 bg-white p-3 lg:h-fit">
			<nav class="space-y-1" aria-label="Dashboard navigation">
				<a href="/dashboard" class="block rounded-lg bg-slate-950 px-3 py-2 text-sm font-medium text-white">Overview</a>
				{#if isStaff()}<a href="/employees" class="block rounded-lg px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">Employees</a><a href="/departments" class="block rounded-lg px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">Departments</a>{/if}
				<a href="/leave" class="block rounded-lg px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">Leave</a>
				<a href="/attendance" class="block rounded-lg px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">Attendance</a>
				{#if isStaff()}<a href="/payroll" class="block rounded-lg px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">Payroll</a>{/if}
			</nav>
		</aside>

		<main>
			<div class="mb-8"><p class="text-sm font-medium text-cyan-700">{role} workspace</p><h1 class="mt-1 text-3xl font-semibold tracking-tight">Good morning{email ? `, ${email.split('@')[0]}` : ''}.</h1><p class="mt-2 text-slate-500">Here’s what needs your attention today.</p></div>

			<div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
				{#each (isStaff() ? [['Active employees', '—', 'Manage your team'], ['Pending leave', '—', 'Requests to review'], ['Attendance today', '—', 'Check today’s status'], ['Payroll', '—', 'View pay runs']] : [['Today’s attendance', 'Not started', 'Clock in when you begin'], ['Leave balance', '—', 'View available days'], ['My requests', '—', 'Recent leave requests'], ['Profile', '—', 'Keep your details current']]) as [label, value, hint]}
					<div class="rounded-2xl border border-slate-200 bg-white p-5"><p class="text-sm text-slate-500">{label}</p><p class="mt-3 text-2xl font-semibold">{value}</p><p class="mt-2 text-xs text-slate-500">{hint}</p></div>
				{/each}
			</div>

			<div class="mt-6 grid gap-6 xl:grid-cols-[1.3fr_0.7fr]">
				<section class="rounded-2xl border border-slate-200 bg-white p-6"><h2 class="font-semibold">Quick actions</h2><p class="mt-1 text-sm text-slate-500">Common tasks for your role.</p><div class="mt-5 flex flex-wrap gap-3">{#if role === 'Employee'}<a href="/attendance" class="rounded-xl bg-slate-950 px-4 py-3 text-sm font-semibold text-white">Open attendance</a><a href="/leave" class="rounded-xl border border-slate-200 px-4 py-3 text-sm font-semibold hover:bg-slate-50">Request leave</a>{:else}<a href="/employees" class="rounded-xl bg-slate-950 px-4 py-3 text-sm font-semibold text-white">Manage employees</a><a href="/leave" class="rounded-xl border border-slate-200 px-4 py-3 text-sm font-semibold hover:bg-slate-50">Review leave</a>{/if}</div></section>
				<section class="rounded-2xl border border-cyan-100 bg-cyan-50 p-6"><p class="text-sm font-semibold text-cyan-800">PeopleCore tip</p><p class="mt-3 text-sm leading-6 text-cyan-950">Complete your profile and keep your employment details up to date for more accurate HR records.</p></section>
			</div>
		</main>
	</div>
</div>
