import { test, expect } from "@playwright/test";

test.describe('Home Page', () => {

    test('should display loader initially', async ({ page }) => {
        await page.goto('https://localhost:5001/');

        const loader = page.locator('text=Authorizing...');
        await expect(loader).toBeVisible();
    });

    test('should navigate between posters', async ({ page }) => {
        await page.goto('https://localhost:5001/');

        const poster = page.locator('#posterRotator');
        await expect(poster).toBeVisible();

        const nextButton = page.locator('.arrow-buttons button').nth(1);
        await nextButton.click();

        const posterSrc = await poster.getAttribute('src');
        await expect(posterSrc).not.toBeNull();

        const previousButton = page.locator('.arrow-buttons button').nth(0);
        await previousButton.click();

        const newPosterSrc = await poster.getAttribute('src');
        await expect(newPosterSrc).not.toEqual(posterSrc);
    });

    test("should link to the correct film info page", async({page}) => {
        await page.goto('https://localhost:5001/');

        const posterLink = page.locator('.bg-white > a').first();

        const href = await posterLink.getAttribute('href');

        await expect(href).not.toBeNull();
        await expect(href).toContain('/film-info/');
    });
});
