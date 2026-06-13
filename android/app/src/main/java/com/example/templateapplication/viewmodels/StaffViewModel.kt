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
import com.example.templateapplication.data.StaffRepository
import com.example.templateapplication.states.StaffApiState
import kotlinx.coroutines.launch
import java.io.IOException

class StaffViewModel(
    private val staffRepository: StaffRepository,
) : ViewModel() {

    var apiState: StaffApiState by mutableStateOf(StaffApiState.Loading)
        private set
    init {
        getApiStaffs()
    }

    private fun getApiStaffs() {
        viewModelScope.launch {
            try {
                apiState = StaffApiState.Success(staffRepository.getStaffs())
            } catch (e: IOException) {
                apiState = StaffApiState.Error
            }
        }
    }
    companion object {
        val Factory: ViewModelProvider.Factory = viewModelFactory {
            initializer {
                val application = (this[APPLICATION_KEY] as VisionApplication)
                val staffRepository = application.container.staffRepository
                StaffViewModel(staffRepository)
            }
        }
    }
}
