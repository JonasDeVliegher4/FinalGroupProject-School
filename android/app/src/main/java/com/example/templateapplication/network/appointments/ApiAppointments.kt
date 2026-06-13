package com.example.templateapplication.network.appointments

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiAppointments(
    @SerialName("appointments") val appointments: List<ApiAppointment>,
    @SerialName("totalAmount") val totalAmount: Int,
)
