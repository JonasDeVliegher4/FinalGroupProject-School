package com.example.templateapplication

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.size
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.DateRange
import androidx.compose.material.icons.filled.Home
import androidx.compose.material.icons.filled.List
import androidx.compose.material3.BottomAppBar
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Shadow
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp

@Composable
fun VisionBottomAppBar(showCalendarPage: () -> Unit, showHomePage: () -> Unit, showTaskPage: () -> Unit) {
    Surface(
        shadowElevation = 24.dp,
    ) {
        BottomAppBar(
            containerColor = MaterialTheme.colorScheme.primaryContainer,
            contentColor = MaterialTheme.colorScheme.primary,

        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceAround,
            ) {
                Shadow()
                IconButton(onClick = showCalendarPage) {
                    Icon(
                        Icons.Default.DateRange,
                        contentDescription = stringResource(R.string.appbar_icon_calendar_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                    )
                }

                IconButton(onClick = showHomePage) {
                    Icon(
                        Icons.Default.Home,
                        contentDescription = stringResource(R.string.appbar_icon_home_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                    )
                }

                IconButton(onClick = showTaskPage) {
                    Icon(
                        Icons.Default.List,
                        contentDescription = stringResource(R.string.appbar_icon_task_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                    )
                }
            }
        }
    }
}
