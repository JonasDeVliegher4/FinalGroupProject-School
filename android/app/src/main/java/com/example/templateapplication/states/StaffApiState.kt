package com.example.templateapplication.states

import com.example.templateapplication.data.Staff

sealed interface StaffApiState {
    object Error : StaffApiState
    object Loading : StaffApiState
    data class Success(val staffs: List<Staff>) : StaffApiState
}
