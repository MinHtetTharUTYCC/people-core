<script lang="ts">
	import { onMount } from 'svelte';
	import { api } from '#lib';

	type AttendanceRecord = {
		id: number;
		date: string;
		clockIn?: string;
		clockOut?: string;
		status: string;
	};

	let records: AttendanceRecord[] = $state([]);
	let loading = $state(true);
	let working = $state(false);
	let error = $state<string | null>(null);

	onMount(async () => {
		try {
			const response = await api.get<{ data?: AttendanceRecord[] }>('/attendance');
			records = response.data ?? [];
		} catch (e) {
			error = e instanceof Error ? e.message : 'Unable to load attendance';
		} finally {
			loading = false;
		}
	});

	const clock = async (action: 'clock-in' | 'clock-out') => {
		working = true;
		error = null;
		try {
			await api.post(`/attendance/${action}`);
			window.location.reload();
		} catch (e) {
			error = e instanceof Error ? e.message : 'Attendance update failed';
			working = false;
		}
	};
</script>

<svelte:head><title>Attendance | PeopleCore</title></svelte:head>

<div class="min-h-screen bg-slate-50 p-6 text-slate-950 lg:p-10">
	<div class="mx-auto max-w-5xl">
		<a href="/dashboard" class="text-sm font-medium text-cyan-700 hover:text-cyan-800">← Back to dashboard</a>
		<div class="mt-6 flex flex-col justify-between gap-4 sm:flex-row sm:items-end"><div><p class="text-sm font-medium text-cyan-700">Time tracking</p><h1 class="mt-1 text-3xl font-semibold tracking-tight">Attendance</h1><p class="mt-2 text-slate-500">Record your workday and review recent attendance.</p></div><div class="flex gap-3"><button disabled={working} onclick={() => clock('clock-in')} class="rounded-xl bg-slate-950 px-4 py-3 text-sm font-semibold text-white disabled:opacity-50">Clock in</button><button disabled={working} onclick={() => clock('clock-out')} class="rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm font-semibold disabled:opacity-50">Clock out</button></div></div>

		{#if error}<p class="mt-6 rounded-xl bg-red-50 p-4 text-sm text-red-700">{error}</p>{/if}
		<section class="mt-8 overflow-hidden rounded-2xl border border-slate-200 bg-white"><div class="border-b border-slate-200 px-6 py-4"><h2 class="font-semibold">Recent records</h2></div>{#if loading}<p class="p-6 text-sm text-slate-500">Loading attendance...</p>{:else if records.length === 0}<p class="p-6 text-sm text-slate-500">No attendance records yet.</p>{:else}<div class="overflow-x-auto"><table class="min-w-full divide-y divide-slate-200 text-left text-sm"><thead class="bg-slate-50 text-xs uppercase tracking-wide text-slate-500"><tr><th class="px-6 py-3">Date</th><th class="px-6 py-3">Clock in</th><th class="px-6 py-3">Clock out</th><th class="px-6 py-3">Status</th></tr></thead><tbody class="divide-y divide-slate-100">{#each records as record}<tr><td class="px-6 py-4">{new Date(record.date).toLocaleDateString()}</td><td class="px-6 py-4">{record.clockIn ? new Date(record.clockIn).toLocaleTimeString() : '—'}</td><td class="px-6 py-4">{record.clockOut ? new Date(record.clockOut).toLocaleTimeString() : '—'}</td><td class="px-6 py-4 font-medium">{record.status}</td></tr>{/each}</tbody></table></div>{/if}</section>
	</div>
</div>
