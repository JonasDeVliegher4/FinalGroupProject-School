package com.example.templateapplication.states

import com.example.templateapplication.data.Staff
import java.util.Date

data class AddTaskUiState(
    val titel: String = "",
    val voor: Staff = Staff(id = 1, "", ""),
    val datum: Date,
    val description: String = "",
)
