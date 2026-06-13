package com.example.templateapplication.home.components

import ReloadButton
import androidx.compose.foundation.lazy.rememberLazyListState
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.ui.res.stringResource
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.templateapplication.R
import com.example.templateapplication.calendar.components.DayTaskList
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import com.example.templateapplication.states.AppointmentApiState
import com.example.templateapplication.viewmodels.AppointmentViewModel
import com.example.templateapplication.viewmodels.getTasksOfDate
import java.util.Date

/**
 * This class is a AppontmentOfTheDay composable
 *
 * This shows the appointments of the given day.
 *
 * @param appointmentViewModel is the viewmodel required to see the appointments.
 * @param taskApiState is the current state of the API for appointments.
 * @param listState is the current state of the list of appointments.
 * @param taskList is the list of appointments.
 * @param listOfDay is the list of appointments for the current day.
 *
 */
@Composable
fun AppointmentsOfTheDay(today: Date) {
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
            val listOfDay = taskList.getTasksOfDate(today.getFullYear().toInt(), today.getFullMonth().toInt() - 1, today.getFullDay().toInt())

            if (listOfDay.isEmpty()) {
                Text(text = stringResource(R.string.calendar_no_tasks))
            } else {
                DayTaskList(listOfTheDay = listOfDay, listState = listState)
            }
        }
    }
}
