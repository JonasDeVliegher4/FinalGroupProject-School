package com.example.templateapplication.viewmodels

import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import androidx.lifecycle.ViewModelProvider.AndroidViewModelFactory.Companion.APPLICATION_KEY
import androidx.lifecycle.viewModelScope
import androidx.lifecycle.viewmodel.initializer
import androidx.lifecycle.viewmodel.viewModelFactory
import com.example.templateapplication.VisionApplication
import com.example.templateapplication.data.Staff
import com.example.templateapplication.data.Task
import com.example.templateapplication.data.TaskRepository
import com.example.templateapplication.states.AddTaskUiState
import com.example.templateapplication.states.TaskApiState
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.SharingStarted
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.stateIn
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.launch
import java.util.Calendar
import java.util.Date

class TodoViewModel(
    private val taskRepository: TaskRepository,
) : ViewModel() {
    lateinit var uiListState: StateFlow<List<Task>>

    private val _uiState = MutableStateFlow(AddTaskUiState(datum = Date()))
    val uiState: StateFlow<AddTaskUiState> = _uiState.asStateFlow()

    var taskApiState: TaskApiState by mutableStateOf(TaskApiState.Loading)
        private set
    init {
        getApiTasks()
    }

    fun setNewTaskTitle(titel: String) {
        _uiState.update {
            it.copy(titel = titel)
        }
    }

    fun clearNewTask() {
        _uiState.update {
            it.copy(
                titel = "",
                voor = Staff(1, "", ""),
                datum = Date(),
                description = "",

            )
        }
    }
    fun setNewTaskDatum(datum: Date) {
        _uiState.update {
            it.copy(datum = datum)
        }
    }
    fun setNewTaskForStaff(voor: Staff) {
        _uiState.update {
            it.copy(voor = voor)
        }
    }
    fun setNewTaskDescription(description: String) {
        _uiState.update {
            it.copy(description = description)
        }
    }
    fun checkTodo(task: Task) {
        task.status = !task.status
        editTask(task)
    }

    fun editTask(task: Task) {
        viewModelScope.launch {
            try {
                taskRepository.updateTask(
                    task,
                )
                taskApiState = TaskApiState.Success
                clearNewTask()
            } catch (ex: Exception) {
                taskApiState = TaskApiState.Error
            }
        }
    }

    fun reloadTasks() {
        taskApiState = TaskApiState.Loading
        viewModelScope.launch {
            taskApiState = try {
                taskRepository.refresh()
                TaskApiState.Success
            } catch (ex: Exception) {
                TaskApiState.Error
            }
        }
    }

    fun persistTask() {
        viewModelScope.launch {
            val task = Task(
                id = uiListState.value.size + 1,
                title = uiState.value.titel,
                description = uiState.value.description,
                fromPerson = Staff(1, "Ozlem", "Köse"), // TODO wanneer login
                forStaff = uiState.value.voor,
                timeStamp = uiState.value.datum,
                status = false,
            )
            taskApiState = try {
                if (validateInput()) {
                    taskRepository.insertTask(
                        task,
                    )
                    taskRepository.refresh()
                }
                TaskApiState.Success
            } catch (ex: Exception) {
                TaskApiState.Error
            }
        }
    }
    private fun validateInput(): Boolean {
        val cal: Calendar = Calendar.getInstance()
        cal.add(Calendar.DAY_OF_MONTH, -1)
        val yesterday: Date = cal.getTime()

        return with(_uiState) {
            value.titel.isNotEmpty() && value.description.isNotEmpty() && value.datum.after(yesterday)
        }
    }
    private fun getApiTasks() {
        viewModelScope.launch {
            try {
                uiListState = taskRepository.getTasks()
                    .stateIn(
                        scope = viewModelScope,
                        started = SharingStarted.WhileSubscribed(5_000L),
                        initialValue = listOf(),
                    )

                taskApiState = TaskApiState.Success
            } catch (e: Exception) {
                taskApiState = TaskApiState.Error
            }
        }
    }

    companion object {
        val Factory: ViewModelProvider.Factory = viewModelFactory {
            initializer {
                val application = (this[APPLICATION_KEY] as VisionApplication)
                val taskRepository = application.container.taskRepository
                TodoViewModel(taskRepository)
            }
        }
    }
}
