package com.example.templateapplication.tasks.components

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.DialogRow
import com.example.templateapplication.components.sharedComponents.VisionDialog
import com.example.templateapplication.data.Task
import com.example.templateapplication.extentions.getDayMonth
import com.example.templateapplication.viewmodels.TodoViewModel

/**
 * This class is a TodoItemDialog composable
 *
 * This is a dialog responsible of showing the selected 'todo'
 *
 * @param task is the selected task.
 * @param isVisible the boolean that defines whether or not the dialog is shown.
 * @param todoViewModel is the viewmodel required to display the tasks.
 * @param taskState is the current state of the tasks.
 * @param onDismissRequest is the request when dismissing the changes in the dialog.
 */

@Composable
fun TodoItemDialog(task: Task, onDismissRequest: () -> Unit) {
    var isVisible by rememberSaveable { mutableStateOf(false) }
    val todoViewModel: TodoViewModel = viewModel(factory = TodoViewModel.Factory)
    val taskState by todoViewModel.uiState.collectAsState()

    todoViewModel.setNewTaskTitle(task.title)
    todoViewModel.setNewTaskDescription(task.description)
    todoViewModel.setNewTaskForStaff(task.forStaff)
    todoViewModel.setNewTaskDatum(task.timeStamp)

    VisionDialog(onDismissRequest = onDismissRequest, title = "TODO: ${task.title}") {
        if (isVisible) {
            CreateEditDialog(
                title = taskState.titel,
                setNewTaskTitle = { todoViewModel.setNewTaskTitle(it) },
                description = taskState.description,
                setNewTaskDescription = { todoViewModel.setNewTaskDescription(it) },
                setNewTaskDatum = { todoViewModel.setNewTaskDatum(it) },
                setNewTaskForStaff = { todoViewModel.setNewTaskForStaff(it) },
                taskDatum = taskState.datum,
                todo = task,
                onConfirmRequest =
                {
                    todoViewModel.editTask(task)
                    todoViewModel.reloadTasks()
                },
                onDismissRequest =
                {
                    isVisible = false
                    todoViewModel.clearNewTask()
                },
            )
        }
        Column {
            DialogRow(key = stringResource(R.string.todo_receiverName), value = task.forStaff.toString())
            DialogRow(key = stringResource(R.string.todo_deadline), value = task.timeStamp.getDayMonth())
            // CardObject(key = stringResource(R.string.task_hour), value = task.timeStamp.getHourMins())

            Spacer(modifier = Modifier.height(10.dp))

            Column(
                modifier = Modifier
                    .fillMaxWidth()
                    .height(dimensionResource(id = R.dimen.task_dialog_description_height))
                    .verticalScroll(rememberScrollState()),
            ) {
                Text(
                    text = task.description,
                    textAlign = TextAlign.Start,
                    modifier = Modifier.fillMaxWidth().padding(10.dp),
                )
            }
            Spacer(modifier = Modifier.weight(1f))
            Row(verticalAlignment = Alignment.Bottom) {
                /* TODO bug met call eventjes eruit
                IconButton(onClick = { isVisible = true }) {
                    Icon(
                        Icons.Default.Edit,

                        contentDescription = stringResource(R.string.todo_icon_edit_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),

                    )
                }
                */

                Text(
                    text = "${stringResource(R.string.todo_makerName)} ${task.fromPerson}",
                    textAlign = TextAlign.Right,
                    maxLines = 1,
                    fontWeight = FontWeight.Light,
                    fontSize = 10.sp,
                    color = Color.Gray,
                    modifier = Modifier.fillMaxWidth(),
                )
            }
        }
    }
}
