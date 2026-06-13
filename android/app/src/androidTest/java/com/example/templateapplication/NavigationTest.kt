package com.example.taskapp

import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithContentDescription
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.navigation.compose.ComposeNavigator
import androidx.navigation.testing.TestNavHostController
import com.example.templateapplication.AppStructure
import com.example.templateapplication.ui.util.TaskNavigationType
import org.junit.Before
import org.junit.Rule
import org.junit.Test

class NavigationTest {

    @get:Rule
    val composeTestRule = createComposeRule()
    lateinit var navController: TestNavHostController

    @Before
    fun setupAppNavHost() {
        composeTestRule.setContent {
            navController = TestNavHostController(LocalContext.current)
            navController.navigatorProvider.addNavigator(ComposeNavigator())
            AppStructure(navController = navController, navigationType = TaskNavigationType.BOTTOM_NAVIGATION)
        }
    }

    @Test
    fun verifyStartDestination() {
        composeTestRule
            .onNodeWithText("Home")
            .assertIsDisplayed()
    }

    @Test
    fun navigateToKalender() {
        composeTestRule
            .onNodeWithContentDescription("ga naar Kalender")
            .performClick()
        composeTestRule
            .onNodeWithText("Kalender")
            .assertIsDisplayed()
    }

    @Test
    fun navigateToTodo() {
        composeTestRule
            .onNodeWithContentDescription("ga naar Todo")
            .performClick()
        composeTestRule
            .onNodeWithText("TODO")
            .assertIsDisplayed()
    }
}
