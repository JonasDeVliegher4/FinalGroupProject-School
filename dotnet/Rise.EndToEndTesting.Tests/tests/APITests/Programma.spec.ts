import { test, expect } from '@playwright/test';

test.describe('Programma test', () => {

test('should display available dates and filter movies on date selection', async ({ page }) => {
  await page.goto('https://localhost:5001/programmas');

  const title = await page.locator('.ProgrammaTitle h1');
  await expect(title).toHaveText("Programma's");

  const dateButtons = page.locator('.date-button');
  await expect(dateButtons).toHaveCount(6);

  const firstDateButton = dateButtons.nth(0);
  await expect(firstDateButton).toHaveClass(/active/);

  await dateButtons.nth(1).click();

  const activeButton = await page.locator('.date-button.active');
  await expect(activeButton).toHaveText('Fri 13 Dec');
});

test('should navigate to the booking page when a showtime is selected', async ({ page }) => {
  await page.goto('https://localhost:5001/programmas');

  const firstMovieCard = page.locator('.movie-card').first();
  await firstMovieCard.click();

  const firstShowtimeButton = firstMovieCard.locator('button');
  await firstShowtimeButton.click();

  await expect(page).toHaveURL(/\/film-info\/\d+/);
});

test('should navigate to booking page on showtime selection', async ({ page }) => {
  await page.goto('https://localhost:5001/programmas');

  const movieCard = page.locator('.movie-card').first();
  const showtimeButton = movieCard.locator('button');
  
  await showtimeButton.click();

  await expect(page).toHaveURL(/\/film-info\/\d+/);
});

})