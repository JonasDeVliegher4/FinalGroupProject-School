import { test, expect } from "@playwright/test";

test.describe('Wishlist Page', () => {

    test('should display loader initially', async ({ page }) => {
        await page.goto('http://localhost:5000/wishlist');

        const loader = page.locator('text=Loading your wishlist...');
        await expect(loader).toBeVisible();
    });

    test('should display wishlist items after loading', async ({ page }) => {
        await page.goto('http://localhost:5000/wishlist');

        const wishlistItems = page.locator('.wishlist-item');
        await expect(wishlistItems).toBeVisible();

        const itemCount = await wishlistItems.count();
        await expect(itemCount).toBeGreaterThan(0);
    });

    test('should remove wishlist item when remove button is clicked', async ({ page }) => {
        await page.goto('http://localhost:5000/wishlist');

        const wishlistItems = page.locator('.wishlist-item');
        await expect(wishlistItems).toBeVisible();

        const removeButton = wishlistItems.locator('button').first();
        await removeButton.click();

        await page.waitForSelector('.wishlist-item', { state: 'detached' });

        const updatedItemCount = await wishlistItems.count();
        await expect(updatedItemCount).toBeLessThan(await wishlistItems.count());
    });

    test('should link to the correct film info page', async ({ page }) => {
        await page.goto('http://localhost:5000/wishlist');

        const filmLink = page.locator('.wishlist-button').first();

        const href = await filmLink.getAttribute('href');

        await expect(href).not.toBeNull();
        await expect(href).toContain('/film-info/');
    });
});
