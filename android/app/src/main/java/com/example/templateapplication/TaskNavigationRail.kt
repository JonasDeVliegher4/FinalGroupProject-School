package com.example.templateapplication

import androidx.compose.foundation.layout.size
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.DateRange
import androidx.compose.material.icons.filled.Home
import androidx.compose.material.icons.filled.List
import androidx.compose.material3.Icon
import androidx.compose.material3.NavigationRail
import androidx.compose.material3.NavigationRailItem
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource

@Composable
fun TaskNavigationRail(showCalendarPage: () -> Unit, showHomePage: () -> Unit, showTaskPage: () -> Unit) {
    NavigationRail {
        NavigationRailItem(
            selected = false,
            onClick = showCalendarPage,
            icon = {
                Icon(
                    Icons.Default.DateRange,
                    contentDescription = stringResource(R.string.appbar_icon_calendar_description),
                    modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                )
            },
        )

        NavigationRailItem(
            selected = false,
            onClick = showHomePage,
            icon = {
                Icon(
                    Icons.Default.Home,
                    contentDescription = stringResource(R.string.appbar_icon_home_description),
                    modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                )
            },
        )

        NavigationRailItem(
            selected = false,
            onClick = showTaskPage,
            icon = {
                Icon(
                    Icons.Default.List,
                    contentDescription = stringResource(R.string.appbar_icon_task_description),
                    modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                )
            },
        )
    }
}
