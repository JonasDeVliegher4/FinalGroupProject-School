package com.example.templateapplication.tasks.components

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.wrapContentHeight
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Done
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.Text
import androidx.compose.material3.TextField
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.VisionDatePickerDialog
import com.example.templateapplication.components.sharedComponents.VisionDialog
import com.example.templateapplication.components.sharedComponents.VisionExposedDropdownMenuBox
import com.example.templateapplication.data.Staff
import com.example.templateapplication.data.Task
import com.example.templateapplication.extentions.bottomBorder
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import com.example.templateapplication.states.StaffApiState
import com.example.templateapplication.ui.theme.BlueVision
import com.example.templateapplication.viewmodels.DateViewModel
import com.example.templateapplication.viewmodels.StaffViewModel
import java.util.Date

/**
 * This class is a CreateEditDialog composable
 *
 * This is a dialog responsible for creating / editting to do's
 *
 * @param todo is the Task.
 * @param title is the title of the task.
 * @param setNewTaskTitle is the new title of the task.
 * @param setNewTaskForStaff is the new member for whom this task is assigned to.
 * @param taskDatum is the deadline date for the task.
 * @param setNewTaskDatum is the new deadline date for the task.
 * @param description is the description for the task.
 * @param setNewTaskDescription is the new description for the task.
 * @param onConfirmRequest is the request when confirming the changes in the dialog.
 * @param onDismissRequest is the request when dismissing the changes in the dialog.
 * @param dateViewModel is the viewmodel required to see the dates.
 * @param dateUiState is the state of the date display.
 * @param staffViewModel is the viewmodel required to see the staff members.
 * @param uiState is the state of the display.
 * @param isDatePickerDialogVisible the boolean that defines whether or not the dialog is shown.
 *
 */
@Composable
fun CreateEditDialog(
    todo: Task? = null,
    title: String,
    setNewTaskTitle: (String) -> Unit,
    setNewTaskForStaff: (Staff) -> Unit,
    taskDatum: Date,
    setNewTaskDatum: (Date) -> Unit,
    description: String,
    setNewTaskDescription: (String) -> Unit,
    onConfirmRequest: () -> Unit,
    onDismissRequest: () -> Unit,
) {
    val dateViewModel: DateViewModel = viewModel()
    val dateUiState by dateViewModel.dateState.collectAsState()
    dateViewModel.selectDate(taskDatum.getFullDay().toInt(), taskDatum.getFullMonth().toInt() - 1, taskDatum.getFullYear().toInt())

    val staffViewModel: StaffViewModel = viewModel(factory = StaffViewModel.Factory)
    val uiState = staffViewModel.apiState

    var isDatePickerDialogVisible by rememberSaveable { mutableStateOf(false) }

    VisionDialog(onDismissRequest = onDismissRequest, title = stringResource(id = if (todo == null)R.string.create_title else R.string.edit_title)) {
        if (isDatePickerDialogVisible) {
            VisionDatePickerDialog(
                year = dateUiState.year,
                month = dateUiState.month,
                day = dateUiState.day,
                goMonthBack = { dateViewModel.goMonthBack() },
                goMonthForward = { dateViewModel.goMonthForward() },
                onSelectYear = { year -> dateViewModel.selectYear(year) },
                selectDay = { day ->
                    dateViewModel.selectDay(day)
                },
            ) {
                isDatePickerDialogVisible = false
            }
        }

        when (uiState) {
            is StaffApiState.Success -> {
                Column(modifier = Modifier.fillMaxSize()) {
                    LazyColumn() {
                        item {
                            DialogTextBox(
                                key = stringResource(id = R.string.create_edit_titel),
                                value = title,
                                singleLine = false,
                                onValueChange = { setNewTaskTitle(it) },
                            )
                        }
                        item {
                            Column(modifier = Modifier.padding(start = 9.dp)) {
                                VisionExposedDropdownMenuBox(uiState.staffs, current = todo?.forStaff?.id, onSelect = { setNewTaskForStaff(it as Staff) }, modifier = Modifier.fillMaxWidth())
                            }
                        }
                        // DialogTextBox(key = stringResource(id = R.string.create_edit_voor_staff), value = taskState.voor, onValueChange = { todoViewModel.setNewTaskForStaff(it) }) }
                        item {
                            DialogTextButton(
                                key = "Datum",
                                value = dateUiState.toString(),
                                onClick = { isDatePickerDialogVisible = true },
                            )
                        }
                        item {
                            DialogTextBox(
                                key = stringResource(id = R.string.create_edit_beschrijving),
                                value = description,
                                singleLine = false,
                                onValueChange = { setNewTaskDescription(it) },
                            )
                        }
                        item {
                            Row(
                                horizontalArrangement = Arrangement.End,
                                modifier = Modifier.fillMaxWidth(),
                            ) {
                                IconButton(onClick = {
                                    setNewTaskDatum(dateUiState.toDate())
                                    onConfirmRequest()
                                    onDismissRequest()
                                }) {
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
            }
            else -> {
                OfflineNotification()
            }
        }
    }
}

@Composable
private fun OfflineNotification() {
    Text(text = stringResource(id = R.string.todo_offline_notification))
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
private fun DialogTextBox(key: String, value: String, singleLine: Boolean = true, onValueChange: (String) -> Unit) {
    Row(

        modifier = Modifier
            .fillMaxWidth()
            .padding(start = 10.dp),
    ) {
        TextField(value = value, onValueChange = onValueChange, singleLine = singleLine, label = { Text(key) }, modifier = Modifier.wrapContentHeight())
    }
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
private fun DialogTextButton(key: String, value: String, onClick: () -> Unit = {}) {
    Row(
        modifier = Modifier
            .fillMaxWidth()
            .padding(start = 9.dp)
            .clickable { onClick() }
            .bottomBorder(1.dp, BlueVision)
            .padding(horizontal = 15.dp, vertical = 20.dp),

        verticalAlignment = Alignment.CenterVertically,
    ) {
        Text(
            text = value,

        )
    }
}
