<script lang="ts">
	import { useAuth } from '#lib/auth.ts';
	import { api } from '#lib';
	import { goto } from '$app/navigation';
	import { page } from '$app/state';

	const auth = useAuth();
	const role = $derived(
		$auth.user?.roles.includes('Admin')
			? 'Admin'
			: $auth.user?.roles.includes('HR')
				? 'HR'
				: 'Employee'
	);
	const email = $derived($auth.user?.email ?? '');
	const staff = $derived(role === 'HR' || role === 'Admin');
	const initials = $derived((email.slice(0, 2) || 'PC').toUpperCase());
	let loggingOut = $state(false);
	let logoutError = $state('');

	const modules = $derived([
		...(staff
			? [
					{ title: 'Employees', href: '/employees', icon: 'people' },
					{ title: 'Departments', href: '/departments', icon: 'organization' }
				]
			: []),
		{ title: 'Leave', href: '/leave', icon: 'calendar' },
		{ title: 'Attendance', href: '/attendance', icon: 'clock' },
		...(staff ? [{ title: 'Payroll', href: '/payroll', icon: 'wallet' }] : [])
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
		logout: 'M9 21H4V3h5 M9 12h12 M17 8l4 4-4 4'
	};
	const logout = async () => {
		loggingOut = true;
		logoutError = '';
		try {
			await api.logout();
			auth.clear();
			await goto('/');
		} catch (error) {
			logoutError = error instanceof Error ? error.message : 'Unable to log out';
		} finally {
			loggingOut = false;
		}
	};
</script>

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

<aside class="sidebar">
	<a href="/dashboard" class="brand" aria-label="PeopleCore home">
		<span class="brand-mark">p<span></span></span>PeopleCore<span class="brand-dot">.</span>
	</a>
	<nav aria-label="Dashboard navigation">
		<a
			href="/dashboard"
			class={page.url.pathname === '/dashboard' ? 'nav-link active' : 'nav-link'}
		>
			{@render icon('overview')}<span>Overview</span>
		</a>
		{#each modules as item}<a
				href={item.href}
				class={page.url.pathname === item.href ? 'nav-link active' : 'nav-link'}
			>
				<span class="nav-icon">{@render icon(item.icon)}</span><span>{item.title}</span>
			</a>{/each}
	</nav>
	<div class="sidebar-bottom">
		<div class="account">
			<span class="avatar">{initials}</span>
			<div class="account-details">
				<strong title={email}>{email || 'Signed-in user'}</strong><span>{role}</span>
			</div>
		</div>
		<button class="logout" disabled={loggingOut} onclick={logout}>
			{@render icon('logout', 18)}{loggingOut ? 'Logging out…' : 'Log out'}
		</button>
		{#if logoutError}<p class="logout-error" role="alert">{logoutError}</p>{/if}
	</div>
</aside>

<style>
	.sidebar {
		--ink: #203c58;
		--muted: #586b7c;
		--teal: #176b68;
		background: white;
		border-right: 1px solid #dce5ed;
		padding: 34px 22px 24px;
		display: flex;
		flex-direction: column;
		position: sticky;
		top: 0;
		height: 100dvh;
		color: var(--ink);
		font-family: 'Segoe UI', 'Helvetica Neue', sans-serif;
	}
	.sidebar :global(a:focus-visible),
	.logout:focus-visible {
		outline: 3px solid #208581;
		outline-offset: 4px;
	}
	.brand {
		display: flex;
		align-items: center;
		font-size: 23px;
		font-weight: 700;
		letter-spacing: -1px;
	}
	.brand-dot {
		color: var(--teal);
	}
	.brand-mark {
		background: var(--teal);
		color: white;
		width: 33px;
		height: 36px;
		border-radius: 12px 12px 12px 3px;
		display: grid;
		place-items: center;
		margin-right: 9px;
		font-size: 29px;
		line-height: 1;
		padding-bottom: 5px;
		position: relative;
	}
	.brand-mark span {
		position: absolute;
		width: 6px;
		height: 6px;
		background: #a9d5cf;
		border-radius: 50%;
		right: 5px;
		top: 7px;
	}
	nav {
		display: grid;
		gap: 7px;
		margin-top: 32px;
	}
	.nav-link {
		display: flex;
		gap: 13px;
		align-items: center;
		padding: 12px 14px;
		font-size: 14px;
		color: var(--muted);
		border-radius: 7px;
	}
	.nav-link:hover {
		background: #f1f5f8;
		color: var(--ink);
	}
	.nav-link.active {
		color: var(--teal);
		background: #e7f2ef;
		font-weight: 650;
	}
	.nav-link :global(svg) {
		flex: 0 0 auto;
	}
	.sidebar-bottom {
		margin-top: auto;
		padding-top: 32px;
	}
	.account {
		display: flex;
		gap: 10px;
		align-items: center;
		border-top: 1px solid #dce5ed;
		padding-top: 22px;
	}
	.avatar {
		flex-shrink: 0;
		width: 36px;
		height: 36px;
		border-radius: 50%;
		background: #eaf1f7;
		display: grid;
		place-items: center;
		font-size: 12px;
		font-weight: 650;
	}
	.account-details {
		min-width: 0;
	}
	.account-details strong {
		display: block;
		font-size: 12px;
		white-space: nowrap;
		overflow: hidden;
		text-overflow: ellipsis;
	}
	.account-details > span {
		font-size: 12px;
		color: var(--muted);
	}
	.logout {
		margin-top: 17px;
		display: flex;
		align-items: center;
		gap: 10px;
		color: var(--muted);
		font-size: 13px;
		padding: 8px;
		cursor: pointer;
	}
	.logout:hover {
		color: var(--teal);
	}
	.logout:disabled {
		opacity: 0.6;
		cursor: wait;
	}
	.logout-error {
		color: #9b2424;
		font-size: 11px;
		margin-top: 8px;
	}
	@media (max-width: 760px) {
		.sidebar {
			position: static;
			height: auto;
			padding: 18px 20px 12px;
			border-right: 0;
			border-bottom: 1px solid #dce5ed;
		}
		.brand {
			font-size: 21px;
		}
		nav {
			display: flex;
			overflow-x: auto;
			margin-top: 18px;
			gap: 5px;
			padding-bottom: 5px;
		}
		.nav-link {
			padding: 10px 12px;
			white-space: nowrap;
			gap: 8px;
			font-size: 12px;
		}
		.sidebar-bottom {
			padding-top: 0;
			position: absolute;
			right: 20px;
			top: 16px;
		}
		.account {
			display: none;
		}
		.logout {
			margin: 0;
		}
	}
</style>
