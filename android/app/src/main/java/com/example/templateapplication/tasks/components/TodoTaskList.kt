package com.example.templateapplication.tasks.components

import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.runtime.Composable
import com.example.templateapplication.data.Task

/**
 * This class is a TodoTaskList composable
 *
 * This is the list of tasks
 *
 * @param todoList is a list of tasks.
 * @param onCheckedTodo is the function required to handle the (un)checking of a task.
 */
@Composable
fun TodoTaskList(todoList: List<Task>, onCheckedTodo: (Task) -> Unit) {
    LazyColumn() {
        items(todoList) { item -> TodoListItem(item, onCheckedTodo) }
    }
}
