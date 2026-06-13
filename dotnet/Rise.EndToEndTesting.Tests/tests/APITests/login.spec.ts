import { test, expect } from '@playwright/test';

test('should display log in link for unauthenticated user and log out button for authenticated user', async ({ page }) => {
  await page.goto('http://localhost:5000/');

  const loginLink = page.locator('a[href="authentication/login"]');
  await expect(loginLink).toBeVisible();

  await loginLink.click();

  const loginPage = page.locator('h1:has-text("Login")');
  await expect(loginPage).toBeVisible();

  const usernameField = page.locator('input[name="username"]');
  const passwordField = page.locator('input[name="password"]');
  const submitButton = page.locator('button[type="submit"]');

  await usernameField.fill('thomas.mus@student.hogent.be');
  await passwordField.fill('2jBPqnm8Np9Yp3!');
  await submitButton.click();

  const logoutButton = page.locator('button:has-text("Log out")');
  await expect(logoutButton).toBeVisible();

  await logoutButton.click();

  await expect(loginLink).toBeVisible();
});