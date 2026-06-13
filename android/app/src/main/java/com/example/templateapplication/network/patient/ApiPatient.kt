package com.example.templateapplication.network.patient

import com.example.templateapplication.data.Patient
import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiPatient(
    @SerialName("id") val id: Int,
    @SerialName("firstName") val firstName: String,
    @SerialName("lastName") val lastName: String,
    @SerialName("email") val email: String,
)

fun ApiPatient.asDomainObject(): Patient = Patient(
    id = id,
    firstName = firstName,
    lastName = lastName,
)
