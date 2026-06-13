import { test, expect } from "@playwright/test";

test.describe('Movie Details Page', () => {

    test('should display movie details correctly', async ({ page }) => {
        await page.goto('http://localhost:5000/film-info/1');

        const title = page.locator('#titel');
        await expect(title).toBeVisible();
        await expect(title).toHaveText('Julie Zwijgt');

        const poster = page.locator('#poster');
        await expect(poster).toBeVisible();

        const synopsis = page.locator('#synopsis');
        await expect(synopsis).toBeVisible();
        await expect(synopsis).toHaveText('Als grote tennisbelofte bij een prestigieuze club staat alles in Julies leven in het teken van tennis. Wanneer de coach die haar naar de top kan brengen plotseling geschorst wordt en er een onderzoek wordt gestart, worden alle spelers van de club aangemoedigd om hun verhaal te vertellen. Maar Julie beslist te zwijgen.');

        const trailerButton = page.locator('#trailerKnop');
        await expect(trailerButton).toBeVisible();

        const directors = page.locator('#directors');
        await expect(directors).toBeVisible();
        await expect(directors).toHaveText('Leonardo Van Dijl');

        const duration = page.locator('#duration');
        await expect(duration).toBeVisible();
        await expect(duration).toHaveText('120 min');

        const language = page.locator('#language');
        await expect(language).toBeVisible();
        await expect(language).toHaveText('Nederlands');

        const subtitles = page.locator('#subtitles');
        await expect(subtitles).toBeVisible();
        await expect(subtitles).toHaveText('Nederlands');

        const releaseDate = page.locator('#releaseDate');
        await expect(releaseDate).toBeVisible();
        await expect(releaseDate).toHaveText('12 December, 2023');
    });

    test('should allow selecting a cinema from dropdown', async ({ page }) => {
        await page.goto('http://localhost:5000/film-info/1');

        const cinemaSelect = page.locator('#cinemaSelect');
        await expect(cinemaSelect).toBeVisible();

        await cinemaSelect.selectOption({ value: '1' });

        const selectedOption = page.locator('#cinemaSelect option[selected]');
        await expect(selectedOption).toHaveText('Lumiere Brugge');
    });

    test('should display movie price', async ({ page }) => {
        await page.goto('http://localhost:5000/film-info/1');

        const price = page.locator('#price');
        await expect(price).toBeVisible();
        await expect(price).toHaveText('Prijs: 10.99 €');
    });
});
