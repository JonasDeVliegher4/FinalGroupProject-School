package com.example.templateapplication.data.database

import androidx.room.ColumnInfo
import androidx.room.Embedded
import androidx.room.Entity
import androidx.room.PrimaryKey
import com.example.templateapplication.data.Appointment
import java.util.Date

@Entity
data class DbAppointment(
    @PrimaryKey val uid: Int,
    @ColumnInfo(name = "title") val title: String,
    @ColumnInfo(name = "description") val description: String,
    @Embedded(prefix = "patient_") val patient: DbPatient,
    @Embedded(prefix = "staff_") val forStaff: DbStaff,
    @ColumnInfo(name = "date") val date: String,
)

fun Appointment.asDbAppointment() = DbAppointment(uid = id, title = title, description = description, patient = fromPerson.asDbPatient(), forStaff = forStaff.asDbStaff(), date = timeStamp.toString())

fun DbAppointment.asDomainAppointment() = Appointment(id = uid, title = title, description = description, fromPerson = patient.asDomainPatient(), forStaff = forStaff.asDomainStaff(), timeStamp = Date(date))

fun List<DbAppointment>.asDomainAppointments() = map { it.asDomainAppointment() }
fun List<Appointment>.asDbAppointments() = map { it.asDbAppointment() }
