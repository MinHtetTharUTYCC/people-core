<svelte:head>
	<title>PeopleCore | Modern HR management</title>
	<meta
		name="description"
		content="PeopleCore brings employee management, leave, attendance, and payroll together in one place."
	/>
</svelte:head>

<div class="min-h-screen bg-slate-950 text-white">
	<header class="mx-auto flex max-w-7xl items-center justify-between px-6 py-6 lg:px-8">
		<a href="/" class="flex items-center gap-3" aria-label="PeopleCore home">
			<span
				class="grid h-10 w-10 place-items-center rounded-xl bg-cyan-400 font-black text-slate-950"
			>
				P
			</span>
			<span class="text-lg font-semibold tracking-tight">PeopleCore</span>
		</a>
		<nav class="flex items-center gap-3" aria-label="Main navigation">
			<a
				href="/login"
				class="rounded-lg bg-white/10 px-4 py-2 text-sm font-medium text-slate-300 hover:bg-white/20 hover:text-white"
			>
				Log in
			</a>
			<a
				href="/register"
				class="rounded-lg bg-cyan-400 px-4 py-2 text-sm font-semibold text-slate-950 hover:bg-cyan-300"
			>
				Get started
			</a>
		</nav>
	</header>

	<main>
		<section
			class="mx-auto grid max-w-7xl gap-16 px-6 pt-16 pb-24 lg:grid-cols-[1.1fr_0.9fr] lg:items-center lg:px-8 lg:pt-24"
		>
			<div>
				<h1 class="max-w-3xl text-5xl leading-tight font-semibold tracking-tight sm:text-6xl">
					A clearer way to take care of your people.
				</h1>
				<p class="mt-6 max-w-2xl text-lg leading-8 text-slate-300">
					PeopleCore gives teams one reliable place to manage employees, time off, attendance, and
					payroll — with the right experience for every role.
				</p>
				<div class="mt-9 flex flex-wrap gap-4">
					<a
						href="/register"
						class="rounded-xl bg-cyan-400 px-5 py-3 font-semibold text-slate-950 hover:bg-cyan-300"
					>
						Create your workspace
					</a>
					<a
						href="#features"
						class="rounded-xl border border-white/20 px-5 py-3 font-semibold text-white hover:bg-white/10"
					>
						Explore features
					</a>
				</div>
			</div>

			<div
				class="rounded-3xl border border-white/10 bg-white/6 p-5 shadow-2xl shadow-cyan-950/30 backdrop-blur"
			>
				<div class="rounded-2xl bg-slate-900 p-5">
					<div class="mb-8 flex items-center justify-between">
						<div>
							<p class="text-sm text-slate-400">Good morning, Alex</p>
							<h2 class="mt-1 text-xl font-semibold">Your people overview</h2>
						</div>
						<span
							class="rounded-full bg-emerald-400/15 px-3 py-1 text-xs font-medium text-emerald-300"
						>
							All systems healthy
						</span>
					</div>
					<div class="grid grid-cols-2 gap-3">
						<div class="rounded-xl bg-white/5 p-4">
							<p class="text-xs text-slate-400">Active employees</p>
							<p class="mt-2 text-2xl font-semibold">248</p>
						</div>
						<div class="rounded-xl bg-white/5 p-4">
							<p class="text-xs text-slate-400">Pending leave</p>
							<p class="mt-2 text-2xl font-semibold">12</p>
						</div>
						<div class="col-span-2 rounded-xl bg-cyan-400 p-4 text-slate-950">
							<p class="text-xs font-medium text-slate-800">Today’s attendance</p>
							<p class="mt-2 text-3xl font-semibold">94.6%</p>
							<div class="mt-3 h-2 rounded-full bg-slate-950/15">
								<div class="h-2 w-[94.6%] rounded-full bg-slate-950"></div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</section>

		<section id="features" class="border-t border-white/10 bg-slate-900/70">
			<div class="mx-auto max-w-7xl px-6 py-20 lg:px-8">
				<div class="max-w-2xl">
					<h2 class="mt-3 text-3xl font-semibold tracking-tight sm:text-4xl">
						Everything your team needs to run well.
					</h2>
				</div>
				<div class="mt-12 grid gap-5 md:grid-cols-2 lg:grid-cols-4">
					{#each [['01', 'Employee records', 'Keep personal and employment information accurate and easy to find.'], ['02', 'Leave and attendance', 'Make requests, approvals, and daily time tracking simple.'], ['03', 'Payroll basics', 'Bring salary components and pay runs into one controlled workflow.'], ['04', 'Role-aware access', 'Give employees, HR, and admins the tools they actually need.']] as [number, title, description]}
						<article class="rounded-2xl border border-white/10 bg-white/4 p-6">
							<!-- <p class="text-sm font-semibold text-cyan-300">{number}</p> -->
							<h3 class="text-lg font-semibold">{title}</h3>
							<p class="mt-3 text-sm leading-6 text-slate-400">{description}</p>
						</article>
					{/each}
				</div>
			</div>
		</section>
	</main>

	<footer
		class="mx-auto flex max-w-7xl flex-col gap-3 px-6 py-8 text-sm text-slate-500 sm:flex-row sm:items-center sm:justify-between lg:px-8"
	>
		<p>© {new Date().getFullYear()} PeopleCore</p>
		<p>Built for better people operations.</p>
	</footer>
</div>
