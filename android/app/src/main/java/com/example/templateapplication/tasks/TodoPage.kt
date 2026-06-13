package com.example.templateapplication.tasks

import ReloadButton
import android.widget.Toast
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Add
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.Title
import com.example.templateapplication.states.TaskApiState
import com.example.templateapplication.tasks.components.CreateEditDialog
import com.example.templateapplication.tasks.components.TodoTaskList
import com.example.templateapplication.ui.theme.LighterGray
import com.example.templateapplication.viewmodels.TodoViewModel
import java.util.Calendar
import java.util.Date

/**
 * This class is a CreateEditDialog composable
 *
 * This is a dialog responsible for creating / editting to do's
 *
 * @param todoViewModel is the viewmodel required to display the tasks.
 * @param taskState is the Task.
 * @param isVisible the boolean that defines whether or not it can be shown.
 * @param context is the current context.
 * @param taskApiState is the state of the API for the tasks.
 */

@Composable
fun TodoPage() {
    val todoViewModel: TodoViewModel = viewModel(factory = TodoViewModel.Factory)
    val taskState by todoViewModel.uiState.collectAsState()
    var isVisible by rememberSaveable { mutableStateOf(false) }
    val context = LocalContext.current

    val taskApiState = todoViewModel.taskApiState

    if (isVisible) {
        CreateEditDialog(
            title = taskState.titel,
            setNewTaskTitle = { todoViewModel.setNewTaskTitle(it) },
            description = taskState.description,
            taskDatum = taskState.datum,
            setNewTaskDescription = { todoViewModel.setNewTaskDescription(it) },
            setNewTaskDatum = { todoViewModel.setNewTaskDatum(it) },
            setNewTaskForStaff = { todoViewModel.setNewTaskForStaff(it) },
            onConfirmRequest =
            {
                todoViewModel.persistTask()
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
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(end = 10.dp),
            horizontalArrangement = Arrangement.SpaceBetween,
        ) {
            Title(stringResource(R.string.todo_title))

            Row(horizontalArrangement = Arrangement.spacedBy(5.dp)) {
                IconButton(

                    onClick = { todoViewModel.reloadTasks() },

                    //  contentColor = MaterialTheme.colorScheme.primary,
                    modifier = Modifier
                        .clip(shape = RoundedCornerShape(10.dp))
                        .background(color = LighterGray),

                ) {
                    Icon(
                        Icons.Default.Refresh,

                        contentDescription = stringResource(R.string.todo_icon_refresh_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),

                    )
                }

                IconButton(

                    onClick = { isVisible = true },

                    //  contentColor = MaterialTheme.colorScheme.primary,
                    modifier = Modifier
                        .clip(shape = RoundedCornerShape(10.dp))
                        .background(color = LighterGray),

                ) {
                    Icon(
                        Icons.Default.Add,

                        contentDescription = stringResource(R.string.todo_icon_add_description),
                        modifier = Modifier.size(dimensionResource(id = R.dimen.icon_size)),

                    )
                }
            }
        }

        when (taskApiState) {
            is TaskApiState.Error -> {
                ReloadButton { todoViewModel.reloadTasks() }
            }

            is TaskApiState.Loading -> {
                Text(stringResource(R.string.calendar_is_loading))
            }

            is TaskApiState.Success -> {
                val taskList = todoViewModel.uiListState.collectAsState().value
//            val listOfDay =
//                taskList.getTasksOfDate(selectedDate.year, selectedDate.month, selectedDate.day)

                if (taskList.isEmpty()) { // if (taskList.isEmpty()) {
                    Text(text = stringResource(R.string.todo_noTodo))
                } else {
                    val cal: Calendar = Calendar.getInstance()
                    cal.add(Calendar.DAY_OF_MONTH, -1)
                    val result: Date = cal.getTime()
                    TodoTaskList(todoList = taskList.filter { !(result.after(it.timeStamp) && it.status) }, onCheckedTodo = {
                        if (taskApiState == TaskApiState.Success) {
                            todoViewModel.checkTodo(it)
                            todoViewModel.reloadTasks()
                        } else {
                            Toast.makeText(context, R.string.todo_no_internet, Toast.LENGTH_SHORT).show()
                        }
                    })
                }
            }
        }

//
//
//    TodoTaskList(todoList = listOf())
    }
}
