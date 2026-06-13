package com.example.templateapplication.calendar.components

import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyListState
import androidx.compose.foundation.lazy.items
import androidx.compose.runtime.Composable
import com.example.templateapplication.data.Appointment

/**
 * This Composable creates a list of all tasks
 *
 * @param listOfTheDay the list is displayed
 * @param listState the state of the list
 */
@Composable
fun DayTaskList(listOfTheDay: List<Appointment>, listState: LazyListState) {
    LazyColumn(state = listState) {
        items(listOfTheDay) { item -> DayTaskItem(item) }
    }
}
