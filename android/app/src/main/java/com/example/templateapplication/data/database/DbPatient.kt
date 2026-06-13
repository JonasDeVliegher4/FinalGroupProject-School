package com.example.templateapplication.data.database

import androidx.room.ColumnInfo
import androidx.room.Entity
import androidx.room.PrimaryKey
import com.example.templateapplication.data.Patient

@Entity
data class DbPatient(
    @PrimaryKey val patientId: Int,
    @ColumnInfo(name = "firstname") val firstname: String,
    @ColumnInfo(name = "lastname") val lastname: String,

)

fun Patient.asDbPatient() = DbPatient(patientId = id, firstname = firstName, lastname = lastName)

fun DbPatient.asDomainPatient() = Patient(id = patientId, firstName = firstname, lastName = lastname)

fun List<DbPatient>.asDomainPatients() = map { it.asDomainPatient() }
fun List<Patient>.asDbPatients() = map { it.asDbPatient() }
