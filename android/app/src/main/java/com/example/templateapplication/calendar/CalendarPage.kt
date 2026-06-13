package com.example.templateapplication.calendar

import ReloadButton
import android.content.res.Configuration
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.rememberLazyListState
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.KeyboardArrowDown
import androidx.compose.material.icons.filled.KeyboardArrowUp
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.Text
import androidx.compose.material3.windowsizeclass.ExperimentalMaterial3WindowSizeClassApi
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalConfiguration
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.templateapplication.R
import com.example.templateapplication.calendar.components.DatePicker
import com.example.templateapplication.calendar.components.DayTaskList
import com.example.templateapplication.components.sharedComponents.Title
import com.example.templateapplication.data.MyDate
import com.example.templateapplication.extentions.bottomBorder
import com.example.templateapplication.states.AppointmentApiState
import com.example.templateapplication.ui.theme.BlueVision
import com.example.templateapplication.viewmodels.AppointmentViewModel
import com.example.templateapplication.viewmodels.DateViewModel
import com.example.templateapplication.viewmodels.getTasksOfDate

/**
 * This Composable is the page that displays the calendar en it's tasks
 */
@Composable
@OptIn(ExperimentalMaterial3Api::class, ExperimentalMaterial3WindowSizeClassApi::class)
fun CalendarPage() {
    val configuration = LocalConfiguration.current
    when (configuration.orientation) {
        Configuration.ORIENTATION_LANDSCAPE -> {
            Row {
                Scherm(modifier = Modifier.fillMaxWidth(0.4f).fillMaxHeight(0.9f), configuration)
            }
        }
        else -> {
            Column {
                Scherm(modifier = Modifier.fillMaxWidth().bottomBorder(3.dp, BlueVision).padding(bottom = 5.dp), configuration)
            }
        }
    }
}

/**
 * This Composable is main screen of the calendar page
 *
 * @param modifier the modifier
 * @param configuration the orientation of the device
 */
@Composable
fun Scherm(modifier: Modifier, configuration: Configuration) {
    val dateViewModel: DateViewModel = viewModel()
    val dateUiState by dateViewModel.dateState.collectAsState()
    var isOpen by rememberSaveable { mutableStateOf(true) }

    Column(modifier = modifier) {
        if (configuration.orientation == Configuration.ORIENTATION_PORTRAIT) {
            Title(stringResource(R.string.calendar_title))
        }
        DatePicker(
            year = dateUiState.year,
            month = dateUiState.month,
            day = dateUiState.day,
            onButtonMonthBack = { if (isOpen) dateViewModel.goMonthBack() else dateViewModel.goWeekBack() },
            onButtonMonthForward = { if (isOpen) dateViewModel.goMonthForward() else dateViewModel.goWeekForward() },
            onSelectDate = { day -> dateViewModel.selectDay(day) },
            onSelectYear = { year -> dateViewModel.selectYear(year) },
            maxRows = !isOpen,
        )
    }

    Column(modifier = Modifier.fillMaxWidth()) { // .fillMaxWidth()?
        if (configuration.orientation == Configuration.ORIENTATION_PORTRAIT) {
            SelectedDateInfo(selectedDate = dateUiState, onOpenChange = { isOpen = !isOpen }, isOpen = isOpen)
        }

        CalendarPageTaskArea(dateUiState)
    }
}

/**
 * This Composable displays the selected date information
 *
 * @param selectedDate the selected date
 * @param onOpenChange if the open or close button is pressed
 * @param isOpen if open or not
 */
@Composable
private fun SelectedDateInfo(selectedDate: MyDate, onOpenChange: () -> Unit, isOpen: Boolean) {
    Row() {
        Text(
            modifier = Modifier.padding(top = 10.dp),
            text = " ${selectedDate.day}/${selectedDate.month + 1}/${selectedDate.year}",
            fontWeight = FontWeight.Light,
        )
        Spacer(modifier = Modifier.weight(1f))
        IconButton(onClick = onOpenChange) {
            Icon(
                if (isOpen) Icons.Default.KeyboardArrowUp else Icons.Default.KeyboardArrowDown,
                contentDescription = if (isOpen) {
                    stringResource(R.string.calendar_icon_up_description)
                } else {
                    stringResource(
                        R.string.calendar_icon_down_description,
                    )
                },
                modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
            )
        }
    }
}

/**
 * This Composable displays the tasks of the selected date
 *
 * @param selectedDate the selected date
 */
@Composable
private fun CalendarPageTaskArea(selectedDate: MyDate) {
    val appointmentViewModel: AppointmentViewModel = viewModel(factory = AppointmentViewModel.Factory)
    val taskApiState = appointmentViewModel.appointmentApiState
    val listState = rememberLazyListState()

    when (taskApiState) {
        is AppointmentApiState.Error -> {
            ReloadButton { appointmentViewModel.reloadTasks() }
        }
        is AppointmentApiState.Loading -> {
            Text(stringResource(R.string.calendar_is_loading))
        }
        is AppointmentApiState.Success -> {
            val taskList = appointmentViewModel.uiListState.collectAsState().value
            val listOfDay = taskList.getTasksOfDate(selectedDate.year, selectedDate.month, selectedDate.day)

            if (listOfDay.isEmpty()) {
                Text(text = stringResource(R.string.calendar_no_tasks))
            } else {
                DayTaskList(listOfTheDay = listOfDay, listState = listState)
            }
        }
    }
}

//    Column {
//        Column(modifier = Modifier.fillMaxWidth().bottomBorder(3.dp, BlueVision).padding(bottom = 5.dp)) {
//            Title(stringResource(R.string.calendar_title))
//            DatePicker(
//                year = dateUiState.year,
//                month = dateUiState.month,
//                day = dateUiState.day,
//                onButtonMonthBack = { if (isOpen) dateViewModel.goMonthBack() else dateViewModel.goWeekBack() },
//                onButtonMonthForward = { if (isOpen) dateViewModel.goMonthForward() else dateViewModel.goWeekForward() },
//                onSelectDate = { day -> dateViewModel.selectDay(day) },
//                onSelectYear = { year -> dateViewModel.selectYear(year) },
//                maxRows = !isOpen,
//            )
//        }
//
//        Column(modifier = Modifier) {
//            SelectedDateInfo(selectedDate = dateUiState, onOpenChange = { isOpen = !isOpen }, isOpen = isOpen)
//            CalendarPageTaskArea(dateUiState)
//        }
//    }
