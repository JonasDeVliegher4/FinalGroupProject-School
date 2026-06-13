package com.example.templateapplication.components.sharedComponents

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.size
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Done
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import com.example.templateapplication.R
import com.example.templateapplication.calendar.components.DatePicker

/**
 * This Composable displays DatePicker Composable inside of the VisionDialog Composable
 *
 * @param year the selected year
 * @param month the selected month
 * @param day the selected day
 * @param onSelectYear if year new year is selected
 * @param goMonthBack goes a month back
 * @param goMonthForward goes a month forward
 * @param selectDay select a day
 * @param onDismissRequest triggers when dialog closes
 */
@Composable
fun VisionDatePickerDialog(year: Int, month: Int, day: Int, onSelectYear: (Int) -> Unit, goMonthBack: () -> Unit, goMonthForward: () -> Unit, selectDay: (Int) -> Unit, onDismissRequest: () -> Unit) {
    VisionDialog(onDismissRequest = onDismissRequest, title = "Select Date") {
        Column() {
            DatePicker(
                year = year,
                month = month,
                day = day,
                onButtonMonthBack = goMonthBack,
                onButtonMonthForward = goMonthForward,
                onSelectDate = selectDay,
                onSelectYear = onSelectYear,
                maxRows = false,

            )
            Spacer(modifier = Modifier.weight(1f))
            Row(horizontalArrangement = Arrangement.End, modifier = Modifier.fillMaxWidth()) {
                IconButton(onClick = onDismissRequest) {
                    Icon(
                        Icons.Default.Done,
                        contentDescription = stringResource(R.string.dialog_confirm),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),
                    )
                }
            }
        }
    }
}
