package com.example.templateapplication.data

import android.content.Context
import android.util.Log
import androidx.work.Constraints
import androidx.work.NetworkType
import com.example.templateapplication.data.database.TaskDao
import com.example.templateapplication.data.database.asDbTask
import com.example.templateapplication.data.database.asDbTasks
import com.example.templateapplication.data.database.asDomainTasks
import com.example.templateapplication.network.task.TaskApiService
import com.example.templateapplication.network.task.asApiCreateTask
import com.example.templateapplication.network.task.asDomainObjects
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.map
import kotlinx.coroutines.flow.onEach
interface TaskRepository {
    fun getTasks(): Flow<List<Task>>

    suspend fun insertTask(task: Task)
    suspend fun updateTask(task: Task)
    suspend fun refresh()
}

/*
class ApiTaskRepository(private val taskApiService: TaskApiService) : TaskRepository {
    override suspend fun getTasks(): List<Task> {
        return taskApiService.getTasks().tasks.asDomainObjects()
    }
}
*/

class CashingTaskRepository(private val taskDao: TaskDao, private val taskApiService: TaskApiService, context: Context) : TaskRepository {
    override fun getTasks() = taskDao.getAll().map { it.asDomainTasks() }
        .onEach { if (it.isEmpty()) refresh() }
    override suspend fun insertTask(task: Task) {
        taskApiService.createTask(task.asApiCreateTask())
    }

    override suspend fun updateTask(task: Task) {
        taskDao.update(task.asDbTask())
        taskApiService.updateTask(task.id, task.asApiCreateTask())
    }

    override suspend fun refresh() {
    /*
        flow {
            emit(taskApiService.getTasks().tasks)
        }

     */
        val constraints = Constraints.Builder().setRequiredNetworkType(NetworkType.CONNECTED).build()

        // note the actual api request still uses coroutines
        try {
            taskApiService.getTasks().tasks.asDomainObjects().asDbTasks().forEach {
                taskDao.refreshTask(it)
            }
        } catch (e: Exception) {
            // log something
            Log.e("TaskRepository", e.message.toString())
        }
    }
}
