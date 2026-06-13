import { test, expect } from '@playwright/test';

test.describe('Registration Page', () => {
  test('should display registration form', async ({ page }) => {
    await page.goto('https://localhost:5001/registratie');

    // Check if the registration form and its elements are visible
    const formTitle = page.locator('h2:text("Maak een nieuw account")');
    await expect(formTitle).toBeVisible();

    const emailField = page.locator('input#email');
    await expect(emailField).toBeVisible();

    const passwordField = page.locator('input#password');
    await expect(passwordField).toBeVisible();

    const confirmPasswordField = page.locator('input#confirm-password');
    await expect(confirmPasswordField).toBeVisible();

    const cinemaDropdown = page.locator('select#cinema');
    await expect(cinemaDropdown).toBeVisible();

    const submitButton = page.locator('button:has-text("Maak account")');
    await expect(submitButton).toBeVisible();
  });

  test('should show validation errors for invalid input', async ({ page }) => {
    await page.goto('https://localhost:5001/registratie');

    // Submit the form without filling out any fields
    const submitButton = page.locator('button:has-text("Maak account")');
    await submitButton.click();

    // Check for validation error messages
    const emailError = page.locator('text=Geef een geldig emailadres op!');
    await expect(emailError).toBeVisible();

    const passwordError = page.locator(
      'text=Het wachtwoord moet minimaal 1 speciaal teken, 1 hoofdletter, 1 kleine letter en 1 cijfer bevatten.'
    );
    await expect(passwordError).toBeVisible();

    const cinemaError = page.locator('text=Kies een cinema.');
    await expect(cinemaError).toBeVisible();
  });

  test('should show a mismatch password error', async ({ page }) => {
    await page.goto('https://localhost:5001/registratie');

    // Fill out valid email and password
    const emailField = page.locator('input#email');
    await emailField.fill('test@example.com');

    const passwordField = page.locator('input#password');
    await passwordField.fill('Hadigirselcee!2734');

    const confirmPasswordField = page.locator('input#confirm-password');
    await confirmPasswordField.fill('Password1234!'); // Mismatch password

    // Submit the form
    const submitButton = page.locator('button:has-text("Maak account")');
    await submitButton.click();

    // Check for password mismatch error
    const passwordMismatchError = page.locator(
      'text=Wachtwoorden komen niet overeen!'
    );
    await expect(passwordMismatchError).toBeVisible();
  });

  test('should successfully submit registration form', async ({ page }) => {
    await page.goto('https://localhost:5001/registratie');

    // Fill out the registration form with valid data
    const emailField = page.locator('input#email');
    await emailField.fill('test@example.com');

    const passwordField = page.locator('input#password');
    await passwordField.fill('Hadigirselcee!2734');

    const confirmPasswordField = page.locator('input#confirm-password');
    await confirmPasswordField.fill('Hadigirselcee!2734'); // Passwords match

    const cinemaDropdown = page.locator('select#cinema');
    await cinemaDropdown.selectOption({ index: 0 }); // Select the first cinema option

    // Submit the form
    const submitButton = page.locator('button:has-text("Maak account")');
    await submitButton.click();

    // Ensure the page navigates to the login page after successful registration
    await page.waitForURL('https://localhost:5001/authentication/login');
  });

  test('should show available cinema options', async ({ page }) => {
    await page.goto('https://localhost:5001/registratie');

    // Wait for the cinema dropdown to populate
    const cinemaDropdown = page.locator('select#cinema');
    await expect(cinemaDropdown).toHaveCountGreaterThan(1); // At least one cinema option should be available
  });

  test('should redirect to login page when already authenticated', async ({
    page,
  }) => {
    // Mocking an authenticated state
    await page.context().addCookies([
      {
        name: 'auth_token',
        value: 'valid_token',
        domain: 'localhost',
        path: '/',
        httpOnly: true,
      },
    ]);

    await page.goto('https://localhost:5001/registratie');

    // Ensure the page redirects to the login page if the user is already authenticated
    await page.waitForURL('https://localhost:5001/authentication/login');
  });
});
