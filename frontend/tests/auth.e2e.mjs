// Launched by BrowserTests against a real API with isolated SQLite, never Azure SQL.
import assert from 'node:assert/strict';
import { chromium } from 'playwright';

const backend = process.argv[2];
assert(backend, 'Run this through the backend BrowserTests fixture');
const frontend = process.env.PEOPLECORE_FRONTEND_URL ?? 'http://localhost:5173';
const browser = await chromium.launch({
	headless: true,
	...(process.env.PLAYWRIGHT_CHANNEL ? { channel: process.env.PLAYWRIGHT_CHANNEL } : {})
});
const runtimeErrors = [];
async function contextFor(storageState) {
	const context = await browser.newContext({ storageState });
	context.on('page', (page) => page.on('pageerror', (error) => runtimeErrors.push(error.message)));
	// Proxy to the disposable test server instead of the developer's running API.
	await context.route('**/api/**', async (route) => {
		const url = new URL(route.request().url());
		const response = await route.fetch({ url: new URL(url.pathname + url.search, backend).href });
		await route.fulfill({ response });
	});
	return context;
}
async function login(page, rememberMe) {
	await page.goto(`${frontend}/login`);
	await page.waitForLoadState('networkidle');
	await page.locator('input[type=email]').fill('hr@peoplecore.com');
	await page.locator('input[type=password]').fill('Hr@12345');
	assert.equal(await page.getByRole('checkbox').isChecked(), false);
	if (rememberMe) await page.getByRole('checkbox').check();
	await page.locator('button[type=submit]').click();
	try {
		await page.waitForURL('**/dashboard', { timeout: 15000 });
	} catch (error) {
		console.log('Login state:', await page.locator('body').innerText(), runtimeErrors);
		throw error;
	}
	await page.getByText('hr@peoplecore.com', { exact: true }).first().waitFor();
}
try {
	const session = await contextFor();
	const page = await session.newPage();
	await page.goto(`${frontend}/login`);
	await page.evaluate(() => {
		sessionStorage.setItem('auth_token', 'legacy');
		sessionStorage.setItem('unrelated', 'keep');
	});
	await login(page, false);
	assert.equal(await page.evaluate(() => sessionStorage.getItem('auth_token')), null);
	assert.equal(await page.evaluate(() => sessionStorage.getItem('unrelated')), 'keep');
	assert.equal((await session.cookies()).find((c) => c.name === 'PeopleCore.Auth').expires, -1);
	assert(!(await page.evaluate(() => document.cookie)).includes('PeopleCore.Auth'));
	for (const path of ['employees', 'departments', 'leave', 'attendance', 'payroll']) {
		console.log('Checking navigation:', path);
		await page.goto(`${frontend}/dashboard`);
		await page.locator(`a[href="/${path}"]`).first().click();
		await page.waitForURL(`**/${path}`);
		try {
			await page.locator('h1, h2').first().waitFor({ timeout: 10000 });
		} catch (error) {
			console.log('Page state:', page.url(), await page.locator('body').innerText(), runtimeErrors);
			throw error;
		}
		assert(!(await page.locator('body').innerText()).includes('Internal Error'));
		await page.reload();
		await page.locator('h1, h2').first().waitFor();
	}
	const secondTab = await session.newPage();
	await secondTab.goto(`${frontend}/dashboard`);
	await secondTab.getByText('hr@peoplecore.com', { exact: true }).first().waitFor();
	await page.close();
	await secondTab.reload();
	await secondTab.getByText('hr@peoplecore.com', { exact: true }).first().waitFor();
	await secondTab.getByRole('button', { name: /log out/i }).click();
	await secondTab.waitForURL(frontend + '/');
	assert(!(await session.cookies()).some((c) => c.name === 'PeopleCore.Auth'));
	await secondTab.goto(`${frontend}/dashboard`);
	await secondTab.waitForURL('**/login');
	await session.close();

	const remembered = await contextFor();
	const rememberedPage = await remembered.newPage();
	await login(rememberedPage, true);
	const authCookie = (await remembered.cookies()).find((c) => c.name === 'PeopleCore.Auth');
	assert(authCookie.expires > Date.now() / 1000 + 6 * 86400);
	const saved = await remembered.storageState();
	saved.cookies = saved.cookies.filter((c) => c.expires > Date.now() / 1000);
	await remembered.close();
	const reopened = await contextFor(saved);
	const restored = await reopened.newPage();
	await restored.goto(`${frontend}/dashboard`);
	await restored.getByText('hr@peoplecore.com', { exact: true }).first().waitFor();

	// A server/network failure must not be treated as an expired session.
	await restored.route('**/api/auth/me', (route) =>
		route.fulfill({ status: 503, contentType: 'text/html', body: '<h1>Unavailable</h1>' })
	);
	await restored.reload();
	await restored.getByRole('button', { name: 'Try again' }).waitFor();
	assert(restored.url().endsWith('/dashboard'));
	assert((await reopened.cookies()).some((c) => c.name === 'PeopleCore.Auth'));
	await restored.unroute('**/api/auth/me');
	await restored.getByRole('button', { name: 'Try again' }).click();
	await restored.getByText('hr@peoplecore.com', { exact: true }).first().waitFor();

	await restored.route('**/api/departments', (route) => route.fulfill({ status: 403, body: '' }));
	await restored.locator('a[href="/departments"]').first().click();
	await restored.getByText('Error: Access denied', { exact: true }).waitFor();
	assert(restored.url().endsWith('/departments'));
	await restored.unroute('**/api/departments');
	await reopened.clearCookies();
	await restored.goto(`${frontend}/dashboard`);
	await restored.waitForURL('**/login');
	await reopened.close();
	assert.deepEqual(runtimeErrors, []);
	console.log(
		'PASS: cookie login, CSRF, navigation, refresh, new tabs, persistence, logout, expiration, 403 and non-JSON failures'
	);
} finally {
	await browser.close();
}
