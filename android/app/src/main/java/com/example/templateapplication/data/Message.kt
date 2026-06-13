package com.example.templateapplication.data

data class Message(
    val text: String,
    val staff: Staff,
) {
    val isFromMe: Boolean
        get() = staff.id == 1
}
