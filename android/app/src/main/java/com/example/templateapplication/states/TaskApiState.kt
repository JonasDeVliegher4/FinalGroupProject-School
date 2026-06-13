package com.example.templateapplication.states

sealed interface TaskApiState {
    object Error : TaskApiState
    object Loading : TaskApiState
    object Success : TaskApiState
}
