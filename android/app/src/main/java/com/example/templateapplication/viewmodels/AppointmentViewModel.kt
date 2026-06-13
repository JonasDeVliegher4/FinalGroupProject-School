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
import com.example.templateapplication.data.Appointment
import com.example.templateapplication.data.AppointmentRepository
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import com.example.templateapplication.states.AppointmentApiState
import kotlinx.coroutines.flow.SharingStarted
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.stateIn
import kotlinx.coroutines.launch

class AppointmentViewModel(
    private val appointmentRepository: AppointmentRepository,
) : ViewModel() {
    lateinit var uiListState: StateFlow<List<Appointment>>

    var appointmentApiState: AppointmentApiState by mutableStateOf(AppointmentApiState.Loading)
        private set
    init {
        getApiTasks()
    }

    fun reloadTasks() {
        appointmentApiState = AppointmentApiState.Loading
        getApiTasks()
    }
    private fun getApiTasks() {
        viewModelScope.launch {
            try {
                uiListState = appointmentRepository.getAppointment()
                    .stateIn(
                        scope = viewModelScope,
                        started = SharingStarted.WhileSubscribed(5_000L),
                        initialValue = listOf(),
                    )
                val list = uiListState.value
                appointmentApiState = AppointmentApiState.Success
            } catch (e: Exception) {
                appointmentApiState = AppointmentApiState.Error
            }
        }
    }
    companion object {
        val Factory: ViewModelProvider.Factory = viewModelFactory {
            initializer {
                val application = (this[APPLICATION_KEY] as VisionApplication)
                val appointmentRepository = application.container.appointmentRepository
                AppointmentViewModel(appointmentRepository)
            }
        }
    }
}
fun List<Appointment>.getTasksOfDate(year: Int, month: Int, day: Int) = filter {
    val thisYear = it.timeStamp.getFullYear().toInt()
    val thisMonth = it.timeStamp.getFullMonth().toInt() - 1
    val thisDay = it.timeStamp.getFullDay().toInt()

    (thisDay == day) && (thisMonth == month) && (thisYear == year)
}
