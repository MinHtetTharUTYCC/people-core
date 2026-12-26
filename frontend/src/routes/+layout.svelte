<script lang="ts">
	import './layout.css';
	import favicon from '#lib/assets/favicon.svg';
	import type { LayoutProps } from './$types';
	import { onMount, setContext } from 'svelte';
	import { page } from '$app/state';
	import { goto } from '$app/navigation';
	import { AUTH_CONTEXT, createAuth } from '#lib/auth.ts';
	import DashboardSidebar from '../components/DashboardSidebar.svelte';

	let { children }: LayoutProps = $props();
	const auth = createAuth();
	setContext(AUTH_CONTEXT, auth);
	let mounted = $state(false);
	const protectedPage = $derived(!['/', '/login', '/register'].includes(page.url.pathname));
	onMount(() => {
		// Remove only credentials left by the previous JWT implementation.
		try {
			for (const key of ['auth_token', 'auth_roles', 'auth_email']) sessionStorage.removeItem(key);
		} catch {
			/* Storage may be disabled. */
		}
		mounted = true;
		const unauthorized = () => auth.clear();
		window.addEventListener('peoplecore:unauthorized', unauthorized);
		return () => window.removeEventListener('peoplecore:unauthorized', unauthorized);
	});
	$effect(() => {
		const path = page.url.pathname;
		if (mounted && !['/', '/login', '/register'].includes(path)) void auth.restore();
	});
	$effect(() => {
		if (mounted && protectedPage && !$auth.loading && !$auth.error && !$auth.user) {
			void goto('/login', { replaceState: true });
		}
	});
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
</svelte:head>

{#if !protectedPage}
	{@render children()}
{:else if $auth.loading}
	<div class="auth-gate" role="status" aria-live="polite">
		<div class="auth-gate-rail" aria-hidden="true"><span class="auth-gate-mark">PC</span></div>
		<div class="auth-gate-body">
			<div class="auth-gate-copy">
				<p class="auth-gate-kicker">PeopleCore workspace</p>
				<h1>Opening your workspace</h1>
				<p>Checking your access so we can bring you to the right place.</p>
				<div class="auth-gate-progress" aria-hidden="true"><span></span></div>
			</div>
		</div>
	</div>
{:else if $auth.error}
	<div class="auth-gate auth-gate-error" role="alert">
		<div class="auth-gate-rail" aria-hidden="true"><span class="auth-gate-mark">PC</span></div>
		<div class="auth-gate-body">
			<div class="auth-gate-copy">
				<p class="auth-gate-kicker">PeopleCore workspace</p>
				<h1>We couldn’t open your workspace</h1>
				<p>{$auth.error}</p>
				<button class="auth-gate-action" onclick={() => auth.restore()}>Try again</button>
			</div>
		</div>
	</div>
{:else if $auth.user}
	<div class="app-shell">
		<DashboardSidebar />
		<div class="app-content">
			<a class="skip-link" href="#main">Skip to main content</a>
			<header class="app-topbar"><div>Workspace <span>/</span> <strong>{page.url.pathname.slice(1).replace('-', ' ')}</strong></div><span class="access-badge">{$auth.user.roles[0] ?? 'Employee'} workspace</span></header>
			{@render children()}
		</div>
	</div>
{/if}

<style>
	.app-shell { min-height: 100vh; display: grid; grid-template-columns: 246px minmax(0, 1fr); background: #f5f8fb; }
	.app-content { min-width: 0; min-height: 100vh; background: #f5f8fb; }
	.skip-link { position: fixed; top: -80px; left: 20px; z-index: 10; background: white; padding: 12px 20px; border: 2px solid #176b68; color: #203c58; font: 14px 'Segoe UI', 'Helvetica Neue', sans-serif; }
	.skip-link:focus { top: 16px; }
	.app-topbar { height: 78px; border-bottom: 1px solid #dce5ed; display: flex; align-items: center; justify-content: space-between; gap: 15px; padding: 0 42px; font: 12px 'Segoe UI', 'Helvetica Neue', sans-serif; color: #586b7c; background: white; }
	.app-topbar div > span { margin: 0 12px; color: #8798a6; }
	.app-topbar strong { color: #203c58; font-weight: 600; text-transform: capitalize; }
	.access-badge { border: 1px solid #dce5ed; border-radius: 20px; padding: 6px 12px; font-size: 11px; }
	.auth-gate { min-height: 100vh; display: grid; grid-template-columns: 84px minmax(0, 1fr); background: #f5f8fb; color: #203c58; }
	.auth-gate-rail { display: flex; justify-content: center; padding-top: 32px; background: #203c58; }
	.auth-gate-mark { display: grid; width: 36px; height: 36px; place-items: center; border: 1px solid rgb(255 255 255 / 45%); color: #fff; font: 650 12px/1 'Segoe UI', 'Helvetica Neue', sans-serif; letter-spacing: .08em; }
	.auth-gate-body { display: flex; align-items: center; padding: 48px clamp(28px, 8vw, 120px); }
	.auth-gate-copy { width: min(100%, 500px); }
	.auth-gate-kicker { margin: 0 0 20px; color: #176b68; font: 600 11px/1.2 'Segoe UI', 'Helvetica Neue', sans-serif; letter-spacing: .14em; text-transform: uppercase; }
	.auth-gate h1 { max-width: 460px; margin: 0; color: #203c58; font: 650 clamp(30px, 5vw, 54px)/1.05 'Segoe UI', 'Helvetica Neue', sans-serif; letter-spacing: -.045em; }
	.auth-gate-copy > p:not(.auth-gate-kicker) { max-width: 420px; margin: 18px 0 0; color: #586b7c; font: 15px/1.65 'Segoe UI', 'Helvetica Neue', sans-serif; }
	.auth-gate-progress { width: min(100%, 360px); height: 2px; margin-top: 38px; overflow: hidden; background: #dce5ed; }
	.auth-gate-progress span { display: block; width: 42%; height: 100%; background: #176b68; animation: auth-progress 1.4s ease-in-out infinite; }
	.auth-gate-action { margin-top: 30px; padding: 12px 18px; border: 1px solid #203c58; background: #203c58; color: #fff; font: 600 13px 'Segoe UI', 'Helvetica Neue', sans-serif; cursor: pointer; }
	.auth-gate-action:hover { background: #176b68; border-color: #176b68; }
	.auth-gate-action:focus-visible { outline: 3px solid rgb(23 107 104 / 35%); outline-offset: 3px; }
	@keyframes auth-progress { 0% { transform: translateX(-120%); } 100% { transform: translateX(260%); } }
	@media (prefers-reduced-motion: reduce) { .auth-gate-progress span { animation: none; width: 100%; } }
	@media (max-width: 760px) { .app-shell { display: block; } .app-topbar { height: 56px; padding-inline: 20px; } .auth-gate { grid-template-columns: 12px minmax(0, 1fr); } .auth-gate-rail { padding-top: 24px; } .auth-gate-mark { display: none; } .auth-gate-body { padding: 32px 24px; } .auth-gate h1 { font-size: 36px; } }
</style>
