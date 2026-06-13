package com.example.templateapplication.calendar.components

import androidx.compose.animation.animateContentSize
import androidx.compose.animation.core.tween
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.text.ClickableText
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.ArrowBack
import androidx.compose.material.icons.filled.ArrowForward
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringArrayResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.AnnotatedString
import androidx.compose.ui.unit.dp
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.VisionDropDownMenu
import java.util.Calendar

/**
 * This Composable is a datepicker composable
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 * @param day the day that is selected.
 * @param onButtonMonthBack this function goes a month back
 * @param onButtonMonthForward this function goes a month forward
 * @param onSelectDate this function selects a day
 * @param onSelectYear this function selects a year
 * @param maxRows the rows that are displayed
 */
@Composable
fun DatePicker(
    year: Int,
    month: Int,
    day: Int,

    onButtonMonthBack: () -> Unit = {},
    onButtonMonthForward: () -> Unit = {},
    onSelectDate: (Int) -> Unit = {},
    onSelectYear: (Int) -> Unit,
    maxRows: Boolean? = null,
) {
    Column(modifier = Modifier.fillMaxWidth().padding(end = 15.dp).animateContentSize(tween(500))) {
        Header(monthName = getMonthName(month), year = year, onSelectYear, onButtonMonthBack, onButtonMonthForward)
        DateItems(year = year, month = month, day = day, onSelectDate = onSelectDate, maxRows = maxRows)
    }
}

/**
 * This Composable is the header of the datepicker Composable
 *
 * @param monthName the name of the month.
 * @param year the year that is currently selected.
 * @param onSelectYear select a year.
 * @param onButtonMonthBack this function goes a month back
 * @param onButtonMonthForward this function goes a month forward
 */
@Composable
fun Header(monthName: String, year: Int, onSelectYear: (Int) -> Unit, onButtonMonthBack: () -> Unit, onButtonMonthForward: () -> Unit) {
    var expanded by remember { mutableStateOf(false) }
    val displayText = "$monthName $year"
    val dropdownYears = (year - 2..year + 2).toList().reversed()

    Row {
        Column(modifier = Modifier.weight(1f).align(Alignment.CenterVertically)) {
            Text(text = displayText, Modifier.clickable { expanded = true })
            VisionDropDownMenu(
                list = dropdownYears,
                expanded = expanded,
                onDismissRequest = { expanded = false },
                onSelect = { onSelectYear(it as Int) },
                modifier = Modifier.height(250.dp),
            )
        }

        // VisionExposedDropdownMenuBox(list = listOf(2023, 2022, 2021, 2020, 1, 1, 1, 1), current = 0, modifier = Modifier.weight(1f), onSelect = {})
        IconButton(onClick = onButtonMonthBack) {
            Icon(
                imageVector = Icons.Filled.ArrowBack,
                contentDescription = stringResource(R.string.button_previous_description),
            )
        }
        IconButton(onClick = onButtonMonthForward) {
            Icon(
                imageVector = Icons.Filled.ArrowForward,
                contentDescription = stringResource(R.string.button_next_description),
            )
        }
    }
}

/**
 * This Composable is the date items of the DatePicker Composable
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 * @param day the day that is selected.
 * @param onSelectDate this function selects a day
 * @param maxRows the rows that are displayed
 */
@Composable
fun DateItems(year: Int, month: Int, day: Int, onSelectDate: (Int) -> Unit, maxRows: Boolean? = null) {
    val list = listOf(
        Pair(stringArrayResource(R.array.date_day_names)[0], Calendar.MONDAY),
        Pair(stringArrayResource(R.array.date_day_names)[1], Calendar.TUESDAY),
        Pair(stringArrayResource(R.array.date_day_names)[2], Calendar.WEDNESDAY),
        Pair(stringArrayResource(R.array.date_day_names)[3], Calendar.THURSDAY),
        Pair(stringArrayResource(R.array.date_day_names)[4], Calendar.FRIDAY),
        Pair(stringArrayResource(R.array.date_day_names)[5], Calendar.SATURDAY),
        Pair(stringArrayResource(R.array.date_day_names)[6], Calendar.SUNDAY),
    )

    val daysInMonth = getDaysInMonth(year = year, month = month)
    val currentWeek = getCurrentWeek(year, month, day)
    val startDate = startDay(year = year, month = month)

    var isStartedDate = false

    LazyRow(horizontalArrangement = Arrangement.SpaceBetween, modifier = Modifier.fillMaxWidth()) {
        items(list) { date ->
            var dateCol = getDateColumn(daysInMonth = daysInMonth, year = year, month = month, dayOfWeek = date.second)

            Column(verticalArrangement = Arrangement.spacedBy(10.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                Text(text = date.first)
                if (startDate == date.first || isStartedDate) {
                    isStartedDate = true
                } else {
                    dateCol = listOf("") + dateCol
                }

                dateCol.forEachIndexed { index, date ->
                    if ((maxRows == null || maxRows == false) || (0 == index - (currentWeek - 1))) {
                        DateItem(date = date, isSelected = day.toString() == date, onSelectDate)
                    }
                }
            }
        }
    }
}

/**
 * This function returns
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 * @param dayOfWeek the day of the week.
 * @param daysInMonth all the days in given month
 *
 * @return the days in a column
 */
fun getDateColumn(daysInMonth: List<Int>, year: Int, month: Int, dayOfWeek: Int): List<String> {
    val filteredDays = mutableListOf<String>()

    for (day in daysInMonth) {
        val calendar = Calendar.getInstance().apply {
            set(Calendar.YEAR, year)
            set(Calendar.MONTH, month)
            set(Calendar.DAY_OF_MONTH, day)
        }

        if (calendar.get(Calendar.DAY_OF_WEEK) == dayOfWeek) {
            filteredDays.add(day.toString())
        }
    }

    return filteredDays
}

/**
 * This function returns the current week based on the parameters given
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 * @param day the day that is selected.
 *
 * @return the week of the month
 */
fun getCurrentWeek(year: Int, month: Int, day: Int): Int {
    val calendar = Calendar.getInstance()

    calendar.set(Calendar.YEAR, year)
    calendar.set(Calendar.MONTH, month)
    calendar.set(Calendar.DAY_OF_MONTH, day)

    val dayOfMonth = calendar.get(Calendar.DAY_OF_MONTH)
    val weekOfMonth = (dayOfMonth - 1 + (startDayAsInt(year, month) - 1)) / 7 + 1

    return weekOfMonth
}

/**
 * This function calculates the startDay of a week as an integer
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 *
 * @return the startday of a week in a month as an integer
 */
fun startDayAsInt(year: Int, month: Int): Int {
    val calendar = Calendar.getInstance()
    calendar.set(Calendar.YEAR, year)
    calendar.set(
        Calendar.MONTH,
        month,

    )
    calendar.set(Calendar.DAY_OF_MONTH, 1)

    val dayOfWeek = calendar.get(Calendar.DAY_OF_WEEK) - 1

    return if (dayOfWeek == 0) 7 else dayOfWeek
}

/**
 * This function returns the startDay as a string
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 */
@Composable
fun startDay(year: Int, month: Int): String {
    val days = stringArrayResource(R.array.date_day_names)
    val startDayString = days[startDayAsInt(year, month) - 1]

    return startDayString
}

/**
 * This function returns the name of the currently selected month
 *
 * @param month the month that is selected.
 */
@Composable
fun getMonthName(month: Int): String {
    val monthNames = stringArrayResource(R.array.date_month_names)

    return if (month in 0 until monthNames.size) {
        monthNames[month]
    } else {
        stringResource(R.string.date_month_invalid)
    }
}

/**
 * This function returns all days of a month in an list of integers
 *
 * @param year the year that is selected.
 * @param month the month that is selected.
 */
fun getDaysInMonth(year: Int, month: Int): List<Int> {
    val calendar = Calendar.getInstance()
    calendar.set(Calendar.YEAR, year)
    calendar.set(Calendar.MONTH, month)
    val daysInMonth = calendar.getActualMaximum(Calendar.DAY_OF_MONTH)

    val daysList = mutableListOf<Int>()
    for (day in 1..daysInMonth) {
        daysList.add(day)
    }

    return daysList
}

/**
 * This Composable is the item that is used to display a date in the Datepicker composable
 *
 * @param date the day to be displayed
 * @param isSelected if this date is selected
 * @param onSelectDate if clicked on this date
 */
@Composable
fun DateItem(date: String, isSelected: Boolean = false, onSelectDate: (Int) -> Unit) {
    Column(
        modifier = Modifier.size(dimensionResource(id = R.dimen.calender_date_size)).clip(CircleShape).background(if (isSelected) MaterialTheme.colorScheme.primary else Color.Transparent),
        verticalArrangement = Arrangement.Center,

    ) {
        ClickableText(
            onClick = { if (date != "")onSelectDate(date.toInt()) },
            text = AnnotatedString(date),
            modifier = Modifier.align(Alignment.CenterHorizontally),
            style = MaterialTheme.typography.bodySmall.copy(color = if (isSelected) MaterialTheme.colorScheme.onPrimary else MaterialTheme.colorScheme.onBackground),

        )
    }
}
