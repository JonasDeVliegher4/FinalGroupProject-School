package com.example.templateapplication.network.appointments

import com.example.templateapplication.data.Appointment
import com.example.templateapplication.network.patient.ApiPatient
import com.example.templateapplication.network.patient.asDomainObject
import com.example.templateapplication.network.staffs.ApiStaff
import com.example.templateapplication.network.staffs.asDomainObject
import kotlinx.datetime.LocalDateTime
import kotlinx.datetime.toJavaLocalDateTime
import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable
import java.time.ZoneOffset
import java.util.Date

@Serializable
data class ApiAppointment(
    @SerialName("id") val id: Int,
    @SerialName("staff") val staff: ApiStaff,
    @SerialName("patient") val patient: ApiPatient,
    @SerialName("dateTimeAppointment") val dateTimeAppointment: LocalDateTime,
    @SerialName("description") val description: String,
    @SerialName("status") val status: String,
    @SerialName("isBlock") val isBlock: Boolean,
)

fun List<ApiAppointment>.asDomainObjects(): List<Appointment> = map {
    Appointment(
        id = it.id,
        title = "Afspraak " + it.patient.firstName,
        description = it.description,
        fromPerson = it.patient.asDomainObject(),
        forStaff = it.staff.asDomainObject(),
        timeStamp = Date.from(it.dateTimeAppointment.toJavaLocalDateTime().toInstant(ZoneOffset.ofHours(1))),
    )
}
