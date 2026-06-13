package com.example.templateapplication.tasks.components

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.material3.Checkbox
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.integerResource
import androidx.compose.ui.text.TextStyle
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextDecoration
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.templateapplication.R
import com.example.templateapplication.data.Task
import com.example.templateapplication.extentions.bottomBorder
import com.example.templateapplication.extentions.getDayMonth
import java.util.Date

/**
 * This class is a TodoListItem composable
 *
 * This is an individual task in the list of tasks
 *
 * @param task is the task.
 * @param isVisible the boolean that defines whether or not the task can be shown.
 * @param onCheckedTodo is the function required to handle the (un)checking of a task.
 * @param isPastDeadline is the request when dismissing the changes in the dialog.
 */
@Composable
fun TodoListItem(task: Task, onCheckedTodo: (Task) -> Unit) {
    var isVisible by rememberSaveable { mutableStateOf(false) }

    if (isVisible) {
        TodoItemDialog(task = task) { isVisible = false }
    }
    val isPastDeadline = Date().after(task.timeStamp)
    Row(
        verticalAlignment = Alignment.CenterVertically,
        modifier = Modifier
            .fillMaxWidth()
            .bottomBorder(1.dp, Color.LightGray)
            .padding(horizontal = dimensionResource(id = R.dimen.padding_task_item_horizontal), vertical = dimensionResource(id = R.dimen.padding_task_item_vertical))
            .clickable { isVisible = true },

    ) {
        Checkbox(checked = task.status, onCheckedChange = {
            onCheckedTodo(task)
        })
        // Spacer(modifier = Modifier.width(6.dp))

        Spacer(modifier = Modifier.width(6.dp))

        Column {
            Text(
                text = task.title,
                maxLines = 1,
                overflow = TextOverflow.Ellipsis,
                style = if (task.status)TextStyle(textDecoration = TextDecoration.LineThrough) else TextStyle(),
                fontWeight = FontWeight.SemiBold,
                color = if (isPastDeadline) Color.Red else MaterialTheme.colorScheme.onSecondary,
            )
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
            ) {
                Text(
                    text = task.timeStamp.getDayMonth(),
                    maxLines = 1,
                    fontWeight = FontWeight.Light,
                    color = if (isPastDeadline) Color.Red else Color.Gray,
                    fontSize = integerResource(id = R.integer.daytaskitem_doctorname_size).sp,
                )

                Text(
                    text = task.forStaff.toString(),
                    maxLines = 1,
                    overflow = TextOverflow.Ellipsis,
                    fontWeight = FontWeight.Light,
                    color = if (isPastDeadline) Color.Red else Color.Gray,
                    fontSize = integerResource(id = R.integer.daytaskitem_doctorname_size).sp,
                )
            }
        }
    }
}
