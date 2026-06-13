package com.example.templateapplication.states

sealed interface AppointmentApiState {
    object Error : AppointmentApiState
    object Loading : AppointmentApiState
    object Success : AppointmentApiState
}
