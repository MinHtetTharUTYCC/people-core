<script lang="ts">
	import { useAuth } from '../../lib/auth';
	const auth = useAuth();
	const role = $derived(
		$auth.user?.roles.includes('Admin')
			? 'Admin'
			: $auth.user?.roles.includes('HR')
				? 'HR'
				: 'Employee'
	);
	const staff = $derived(role === 'HR' || role === 'Admin');
	const modules = $derived([
		...(staff
			? [
					{
						title: 'Employees',
						href: '/employees',
						icon: 'people',
						description: 'Find a colleague and manage employee records.',
						detail: 'People directory'
					},
					{
						title: 'Departments',
						href: '/departments',
						icon: 'organization',
						description: 'Keep teams and your organization structure in order.',
						detail: 'Organization'
					}
				]
			: []),
		{
			title: 'Leave',
			href: '/leave',
			icon: 'calendar',
			description: staff
				? 'Review time-off requests and manage leave.'
				: 'Plan time away and follow your leave requests.',
			detail: 'Time off'
		},
		{
			title: 'Attendance',
			href: '/attendance',
			icon: 'clock',
			description: 'Clock in, clock out, and view attendance records.',
			detail: 'Working time'
		},
		...(staff
			? [
					{
						title: 'Payroll',
						href: '/payroll',
						icon: 'wallet',
						description: 'Access salary details and manage pay runs.',
						detail: 'Pay & benefits'
					}
				]
			: [])
	]);
	const paths: Record<string, string> = {
		overview: 'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
		people:
			'M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2 M16 4a4 4 0 0 1 0 8 M22 21v-2a4 4 0 0 0-3-3.87 M13 7a4 4 0 1 1-8 0 4 4 0 0 1 8 0',
		organization: 'M9 3h6v5H9z M3 16h6v5H3z M15 16h6v5h-6z M12 8v4 M6 16v-4h12v4',
		calendar:
			'M5 4h14a2 2 0 0 1 2 2v14a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V6a2 2 0 0 1 2-2 M16 2v4 M8 2v4 M3 10h18 M8 15h2 M14 15h2',
		clock: 'M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0 M12 6v6l4 2',
		wallet: 'M20 8V5H5a2 2 0 0 1 0-4h14 M3 3v16a2 2 0 0 0 2 2h16V8H5 M21 12h-6v5h6',
		arrow: 'M7 17 17 7 M7 7h10v10',
	};
</script>

<svelte:head>
	<title>{role} dashboard | PeopleCore</title><meta
		name="description"
		content="Your PeopleCore workspace for people, attendance, and time off."
	/>
</svelte:head>

{#snippet icon(name: string, size = 20)}
	<svg
		width={size}
		height={size}
		viewBox="0 0 24 24"
		fill="none"
		stroke="currentColor"
		stroke-width="1.65"
		stroke-linecap="round"
		stroke-linejoin="round"
		aria-hidden="true"
	>
		<path d={paths[name]} />
	</svg>
{/snippet}

	<div class="workspace">
		<main id="main" tabindex="-1">
			<div class="page-heading">
				<div>
					<h1>A little clarity. <br />A better workday.</h1>
					<p>
						{staff
							? 'Your people, teams, and everyday HR tasks. All in one place.'
							: 'Your working day and time away. All in one place.'}
					</p>
				</div>
				<a class="button secondary" href="/leave">
					{@render icon('calendar', 18)}{staff ? 'Review leave' : 'Request leave'}
				</a>
			</div>
			<section class="focus-panel" aria-labelledby="focus-title">
				<div class="focus-copy">
					<span class="focus-label">
						{staff ? 'People come first' : 'Make room for your workday'}
					</span>
					<h2 id="focus-title">
						{staff ? 'Good work starts with your people.' : 'Start your day on the right foot.'}
					</h2>
					<p>
						{staff
							? 'Keep employee details organized and give your team the support they need, from their first day onward.'
							: 'Head to attendance to clock in, check your records, or wrap up your working day.'}
					</p>
					<a class="button primary" href={staff ? '/employees' : '/attendance'}>
						{staff ? 'Open employee directory' : 'Open attendance'}{@render icon('arrow', 18)}
					</a>
				</div>
				<div class="people-art" aria-hidden="true">
					<div class="orbit"></div>
					<div class="person person-back"><span></span><i></i></div>
					<div class="person person-left"><span></span><i></i></div>
					<div class="person person-front"><span></span><i></i></div>
					<div class="art-caption">People at the core.</div>
				</div>
			</section>
			<section class="tools-section" aria-labelledby="tools-title">
				<div class="section-heading">
					<h2 id="tools-title">{staff ? 'Your workspace' : 'Your essentials'}</h2>
					<p>Go straight to what you need.</p>
				</div>
				<div class="module-grid">
					{#each modules as item}<a class="module" href={item.href}>
							<div class="module-top">
								<span class="module-icon">{@render icon(item.icon, 22)}</span><span
									class="module-arrow"
								>
									{@render icon('arrow', 18)}
								</span>
							</div>
							<h3>{item.title}</h3>
							<p>{item.description}</p>
							<span class="module-detail">{item.detail}</span>
						</a>{/each}
				</div>
			</section>
			<footer>PeopleCore<span>A place for your people.</span></footer>
		</main>
	</div>

<style>
	.workspace {
		--ink: #203c58;
		--muted: #586b7c;
		--teal: #176b68;
		--line: #dce5ed;
		color: var(--ink);
		background: #f5f8fb;
		min-height: 100vh;
		font-family: 'Segoe UI', 'Helvetica Neue', sans-serif;
		display: grid;
		display: block;
	}
	main {
		max-width: 1320px;
		margin: auto;
		padding: 40px 42px 20px;
	}
	main:focus {
		outline: none;
	}
	.page-heading {
		display: flex;
		justify-content: space-between;
		align-items: center;
		gap: 24px;
		margin-bottom: 30px;
	}
	h1 {
		font-size: clamp(30px, 3vw, 43px);
		font-weight: 650;
		line-height: 1.14;
		letter-spacing: -1.5px;
	}
	h1 br {
		display: none;
	}
	.page-heading p {
		color: var(--muted);
		font-size: 14px;
		margin-top: 12px;
		line-height: 1.6;
	}
	.button {
		display: inline-flex;
		justify-content: center;
		align-items: center;
		gap: 12px;
		padding: 12px 17px;
		font-size: 13px;
		font-weight: 600;
		border-radius: 6px;
		flex-shrink: 0;
	}
	.secondary {
		background: white;
		border: 1px solid #cbd8e2;
	}
	.secondary:hover {
		background: #eaf1f7;
	}
	.primary {
		background: var(--teal);
		color: white;
	}
	.primary:hover {
		background: #105552;
	}
	.focus-panel {
		display: grid;
		grid-template-columns: 1.4fr 1fr;
		background: #eaf1f7;
		border-left: 4px solid var(--teal);
		overflow: hidden;
		min-height: 270px;
	}
	.focus-copy {
		padding: 34px 36px;
		position: relative;
		z-index: 1;
	}
	.focus-label {
		font-size: 12px;
		color: #476780;
		font-weight: 600;
	}
	.focus-copy h2 {
		font-size: clamp(24px, 2.3vw, 31px);
		font-weight: 600;
		line-height: 1.2;
		letter-spacing: -0.8px;
		max-width: 380px;
		margin: 12px 0;
	}
	.focus-copy p {
		font-size: 13px;
		color: #4c6579;
		line-height: 1.7;
		max-width: 420px;
		margin-bottom: 23px;
	}
	.people-art {
		position: relative;
		min-height: 280px;
		overflow: hidden;
	}
	.orbit {
		position: absolute;
		width: 245px;
		height: 245px;
		border: 1px solid #c2d6e3;
		border-radius: 50%;
		top: 28px;
		left: 50%;
		transform: translateX(-50%);
	}
	.orbit::after {
		content: '';
		position: absolute;
		inset: 22px;
		border: 1px solid #c2d6e3;
		border-radius: 50%;
	}
	.person {
		position: absolute;
		width: 100px;
		height: 180px;
		bottom: 44px;
		left: 50%;
	}
	.person span {
		position: absolute;
		width: 49px;
		height: 53px;
		border-radius: 48% 48% 43% 43%;
		background: #c99776;
		top: 0;
		left: 25px;
		border-top: 12px solid #203c58;
	}
	.person i {
		position: absolute;
		bottom: 0;
		width: 100%;
		height: 119px;
		border-radius: 50px 50px 8px 8px;
		background: #749aae;
	}
	.person-back {
		transform: translateX(-24px) scale(0.88);
		bottom: 91px;
	}
	.person-back i {
		background: #94b7bf;
	}
	.person-left {
		transform: translateX(-114px) rotate(-8deg);
	}
	.person-left i {
		background: #426883;
	}
	.person-left span {
		background: #d9b299;
		border-color: #34495a;
	}
	.person-front {
		transform: translateX(7px) rotate(7deg);
		bottom: 29px;
	}
	.person-front i {
		background: #247a74;
	}
	.person-front span {
		background: #a97354;
		border-color: #28434b;
	}
	.art-caption {
		position: absolute;
		bottom: 12px;
		width: 100%;
		text-align: center;
		font-size: 11px;
		color: #49687d;
	}
	.tools-section {
		margin-top: 34px;
	}
	.section-heading {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		gap: 12px;
		margin-bottom: 17px;
	}
	.section-heading h2 {
		font-size: 19px;
		font-weight: 650;
		letter-spacing: -0.4px;
	}
	.section-heading p {
		font-size: 12px;
		color: var(--muted);
	}
	.module-grid {
		display: grid;
		grid-template-columns: repeat(3, minmax(0, 1fr));
		border-top: 1px solid var(--line);
	}
	.module {
		border-bottom: 1px solid var(--line);
		padding: 20px 16px 24px;
		display: flex;
		flex-direction: column;
	}
	.module:hover {
		background: #eaf1f7;
	}
	.module-top {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-bottom: 18px;
	}
	.module-icon {
		color: var(--teal);
	}
	.module-arrow {
		color: #688296;
	}
	.module h3 {
		font-size: 16px;
		font-weight: 650;
		margin-bottom: 7px;
	}
	.module p {
		font-size: 13px;
		line-height: 1.65;
		color: var(--muted);
		max-width: 32ch;
	}
	.module-detail {
		font-size: 11px;
		color: #597085;
		padding-top: 20px;
		margin-top: auto;
	}
	footer {
		display: flex;
		justify-content: space-between;
		padding-top: 22px;
		color: var(--muted);
		font-size: 11px;
	}
	@media (min-width: 1500px) {
		main {
			padding-top: 55px;
		}
		.focus-panel {
			min-height: 310px;
		}
		.focus-copy {
			padding: 40px;
		}
	}
	@media (max-width: 1150px) {
		main {
			padding: 30px 26px 20px;
		}
		h1 br {
			display: block;
		}
		.focus-copy {
			padding: 28px;
		}
		.module-grid {
			grid-template-columns: repeat(2, minmax(0, 1fr));
		}
	}
	@media (max-width: 760px) {
		main {
			padding: 28px 20px 20px;
		}
		.page-heading {
			align-items: flex-start;
			flex-direction: column;
			gap: 18px;
		}
		h1 {
			font-size: 34px;
		}
		h1 br {
			display: none;
		}
		.page-heading p {
			max-width: 40ch;
		}
		.focus-panel {
			grid-template-columns: 1fr;
		}
		.focus-copy {
			padding: 27px;
		}
		.people-art {
			display: none;
		}
		.section-heading {
			align-items: flex-start;
			flex-direction: column;
			gap: 3px;
		}
		.module {
			padding: 20px;
		}
	}
	@media (max-width: 400px) {
		.module-grid {
			grid-template-columns: 1fr;
		}
		.module-top {
			margin-bottom: 12px;
		}
		.module-detail {
			padding-top: 14px;
		}
	}
</style>
