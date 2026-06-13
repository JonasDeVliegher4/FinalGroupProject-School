package com.example.templateapplication.data

data class Patient(
    val id: Int,
    val firstName: String,
    val lastName: String,
) {
    override fun toString() = "$firstName $lastName"
}
