import { test, expect, Page } from '@playwright/test';

test.describe('Event Page Tests', () => {

  test.beforeEach(async ({ page }) => {
    await page.goto('http://localhost:5000/events'); // Navigate to the EventPage
  });

  test('should display events correctly', async ({ page }) => {
    // Check if the event cards appear once events are loaded
    const eventCards = page.locator('div.bg-white.shadow-lg.border-gray-300'); // Adjusted selector for event card

    // Check event title
    const eventTitle = eventCards.locator('h3.text-xl.font-semibold'); // Adjusted selector for event title
    await expect(eventTitle.nth(0)).toHaveText('Ladies Night');
    await expect(eventTitle.nth(1)).toHaveText('Kids at the Movies');

    // Check event date
    const eventDate = eventCards.locator('p:text("Datum:")'); // Adjusted to check date
    await expect(eventDate.nth(0)).toHaveText('Datum: 15-12-2024');
    await expect(eventDate.nth(1)).toHaveText('Datum: 20-12-2024');

    // Check event location
    const eventLocation = eventCards.locator('p:text("Locatie:")'); // Adjusted to check location
    await expect(eventLocation.nth(0)).toHaveText('Locatie: Lumiere Brugge');
    await expect(eventLocation.nth(1)).toHaveText('Locatie: Lumiere Antwerpen');

    // Check event price
    const eventPrice = eventCards.locator('p:text("Prijs:")'); // Adjusted to check price
    await expect(eventPrice.nth(0)).toHaveText('Prijs: € 25');
    await expect(eventPrice.nth(1)).toHaveText('Prijs: € 10');
    
    // Verify the 'Meer info' text and button for expanding information
    const moreInfoText = eventCards.locator('p.text-gray-500'); // Adjusted selector for the "Meer info" text
    await expect(moreInfoText.nth(0)).toHaveText('Meer info');
    await expect(moreInfoText.nth(1)).toHaveText('Meer info');

    const expandButton = eventCards.locator('button.text-gray-500'); // Adjusted selector for the "expand" button
    await expect(expandButton.nth(0)).toBeVisible();
    await expect(expandButton.nth(1)).toBeVisible();
  });

});
