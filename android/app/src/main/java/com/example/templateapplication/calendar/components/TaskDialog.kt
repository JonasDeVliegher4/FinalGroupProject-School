package com.example.templateapplication.calendar.components

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.DialogRow
import com.example.templateapplication.components.sharedComponents.VisionDialog
import com.example.templateapplication.data.Appointment
import com.example.templateapplication.extentions.getHourMins

/**
 * This Composable is the dialog that is used to display detailed information about an task
 *
 * @param task the task
 * @param onDismissRequest triggers when dialog closes
 */
@Composable
fun TaskDialog(task: Appointment, onDismissRequest: () -> Unit) {
    VisionDialog(onDismissRequest = onDismissRequest, title = task.title) {
        Column() {
            DialogRow(key = stringResource(R.string.task_patient), value = task.fromPerson.toString())
            DialogRow(key = stringResource(R.string.task_doctor), value = task.forStaff.toString())
            DialogRow(key = stringResource(R.string.task_hour), value = task.timeStamp.getHourMins())

            Spacer(modifier = Modifier.height(10.dp))

            Column(
                modifier = Modifier
                    .verticalScroll(rememberScrollState())
                    .fillMaxWidth(),
            ) {
                Text(
                    task.description,
                    textAlign = TextAlign.Start,
                    modifier = Modifier.fillMaxWidth().padding(10.dp),
                )
            }
        }
    }
}
