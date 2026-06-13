package com.example.templateapplication

import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithContentDescription
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.navigation.compose.ComposeNavigator
import androidx.navigation.testing.TestNavHostController
import com.example.templateapplication.ui.util.TaskNavigationType
import org.junit.Before
import org.junit.Rule
import org.junit.Test

class AddTodoTest {

    private val someTaskName: String = "some task name"

    @get:Rule
    val composeTestRule = createComposeRule()
    lateinit var navController: TestNavHostController

    @Before
    fun setupAppNavHost() {
        composeTestRule.setContent {
            navController = TestNavHostController(LocalContext.current)
            navController.navigatorProvider.addNavigator(ComposeNavigator())
            AppStructure(
                navController = navController,
                navigationType = TaskNavigationType.BOTTOM_NAVIGATION,
            )
        }
    }

    @Test
    fun verifyStartDestination() {
        composeTestRule
            .onNodeWithText("Home")
            .assertIsDisplayed()
    }

    private fun navigateToTodo() {
        composeTestRule
            .onNodeWithContentDescription("ga naar Todo")
            .performClick()
        composeTestRule
            .onNodeWithText("TODO")
            .assertIsDisplayed()
    }

    @Test
    fun clickAddTodo() {
        navigateToTodo()
        composeTestRule
            .onNodeWithContentDescription("Todo Aanmaken")
            .performClick()
        composeTestRule
            .onNodeWithText("Add TODO")
            .assertIsDisplayed()
    }
}
