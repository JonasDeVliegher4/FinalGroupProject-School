package com.example.templateapplication

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.viewModels
import androidx.compose.animation.AnimatedContentTransitionScope
import androidx.compose.animation.AnimatedVisibility
import androidx.compose.animation.core.tween
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Surface
import androidx.compose.material3.TopAppBar
import androidx.compose.material3.TopAppBarDefaults
import androidx.compose.material3.windowsizeclass.ExperimentalMaterial3WindowSizeClassApi
import androidx.compose.material3.windowsizeclass.WindowWidthSizeClass
import androidx.compose.material3.windowsizeclass.calculateWindowSizeClass
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.dimensionResource
import androidx.navigation.NavBackStackEntry
import androidx.navigation.NavHostController
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.currentBackStackEntryAsState
import androidx.navigation.compose.rememberNavController
import com.example.templateapplication.calendar.CalendarPage
import com.example.templateapplication.home.HomePage
import com.example.templateapplication.login.LoginPage
import com.example.templateapplication.tasks.TodoPage
import com.example.templateapplication.ui.theme.TemplateApplicationTheme
import com.example.templateapplication.ui.util.TaskNavigationType
import com.example.templateapplication.viewmodels.MainViewModel

class MainActivity : ComponentActivity() {
    @OptIn(ExperimentalMaterial3WindowSizeClassApi::class)
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        val mainViewModel: MainViewModel by viewModels()
        mainViewModel.setContext(this)

        setContent {
            TemplateApplicationTheme {
                // A surface container using the 'background' color from the theme
                Surface(
                    modifier = Modifier.fillMaxSize(),
                    color = MaterialTheme.colorScheme.background,

                ) {
                    if (mainViewModel.userIsAuthenticated) {
                        val windowSize = calculateWindowSizeClass(activity = this)

                        when (windowSize.widthSizeClass) {
                            WindowWidthSizeClass.Compact -> {
                                AppStructure(TaskNavigationType.BOTTOM_NAVIGATION) {
                                    mainViewModel.logout()
                                }
                            }

                            else -> {
                                AppStructure(TaskNavigationType.NAVIGATION_RAIL) {
                                    mainViewModel.logout()
                                }
                            }
                        }
                    } else {
                        LoginPage() {
                            mainViewModel.login()
                        }
                    }
                }
            }
        }
    }
}
enum class Destinations {
    Calendar,
    Home,
    Task,
}
private fun canNavigate(current: NavBackStackEntry?, destination: String): Boolean {
    val currentDest = current?.destination?.route

    return if (current != null) currentDest != destination else true
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun AppStructure(
    navigationType: TaskNavigationType,
    navController: NavHostController = rememberNavController(),
    onLogout: () -> Unit = {},
) {
    // val navController = rememberNavController()
    val currentBackStack by navController.currentBackStackEntryAsState()

    if (navigationType == TaskNavigationType.BOTTOM_NAVIGATION) {
        Scaffold(
            topBar = {
                TopAppBar(
                    colors = TopAppBarDefaults.centerAlignedTopAppBarColors(
                        containerColor = MaterialTheme.colorScheme.primaryContainer,
                        titleContentColor = MaterialTheme.colorScheme.primary,
                    ),
                    title = {
                        VisionTopBar(onLogout = onLogout)
                    },
                )
            },
            bottomBar = {
                VisionBottomAppBar(
                    showCalendarPage = { if (canNavigate(currentBackStack, Destinations.Calendar.name)) navController.navigate(Destinations.Calendar.name) },
                    showHomePage = { if (canNavigate(currentBackStack, Destinations.Home.name)) navController.navigate(Destinations.Home.name) },
                    showTaskPage = { if (canNavigate(currentBackStack, Destinations.Task.name)) navController.navigate(Destinations.Task.name) },
                )
            },
        ) { innerPadding ->

            NavHost(
                navController = navController,
                startDestination = Destinations.Home.name,
                modifier = Modifier.padding(innerPadding).padding(horizontal = dimensionResource(R.dimen.padding_screen_borders)),
            ) {
                composable(
                    Destinations.Calendar.name,
                    enterTransition = {
                        slideIntoContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                    exitTransition = {
                        slideOutOfContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                ) {
                    CalendarPage()
                }
                composable(
                    Destinations.Home.name,
                    enterTransition = {
                        slideIntoContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                    exitTransition = {
                        slideOutOfContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                ) {
                    HomePage()
                }
                composable(
                    Destinations.Task.name,
                    enterTransition = {
                        slideIntoContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                    exitTransition = {
                        slideOutOfContainer(
                            AnimatedContentTransitionScope.SlideDirection.Right,
                            animationSpec = tween(300),
                        )
                    },
                ) {
                    TodoPage()
                }
            }
        }
    } else {
        Row {
            AnimatedVisibility(visible = navigationType == TaskNavigationType.NAVIGATION_RAIL) {
                TaskNavigationRail(
                    showCalendarPage = { if (canNavigate(currentBackStack, Destinations.Calendar.name)) navController.navigate(Destinations.Calendar.name) },
                    showHomePage = { if (canNavigate(currentBackStack, Destinations.Home.name)) navController.navigate(Destinations.Home.name) },
                    showTaskPage = { if (canNavigate(currentBackStack, Destinations.Task.name)) navController.navigate(Destinations.Task.name) },
                )
            }
            Scaffold(
                topBar = {
                    TopAppBar(
                        colors = TopAppBarDefaults.centerAlignedTopAppBarColors(
                            containerColor = MaterialTheme.colorScheme.primaryContainer,
                            titleContentColor = MaterialTheme.colorScheme.primary,
                        ),
                        title = {
                            VisionTopBar(onLogout = onLogout)
                        },
                    )
                },

            ) { innerPadding ->

                NavHost(
                    navController = navController,
                    startDestination = Destinations.Home.name,
                    modifier = Modifier.padding(innerPadding).padding(horizontal = dimensionResource(R.dimen.padding_screen_borders)),
                ) {
                    composable(
                        Destinations.Calendar.name,
                        enterTransition = {
                            slideIntoContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                        exitTransition = {
                            slideOutOfContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                    ) {
                        CalendarPage()
                    }
                    composable(
                        Destinations.Home.name,
                        enterTransition = {
                            slideIntoContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                        exitTransition = {
                            slideOutOfContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                    ) {
                        HomePage()
                    }
                    composable(
                        Destinations.Task.name,
                        enterTransition = {
                            slideIntoContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                        exitTransition = {
                            slideOutOfContainer(
                                AnimatedContentTransitionScope.SlideDirection.Right,
                                animationSpec = tween(300),
                            )
                        },
                    ) {
                        TodoPage()
                    }
                }
            }
        }
    }
}

/*
@Composable
@Preview
fun AppStructurePreview() {
    AppStructure()
}
*/
