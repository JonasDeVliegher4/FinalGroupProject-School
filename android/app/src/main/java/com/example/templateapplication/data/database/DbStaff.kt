package com.example.templateapplication.data.database

import androidx.room.ColumnInfo
import androidx.room.Entity
import androidx.room.PrimaryKey
import com.example.templateapplication.data.Staff

@Entity
data class DbStaff(
    @PrimaryKey val staffId: Int,
    @ColumnInfo(name = "firstname") val firstname: String,
    @ColumnInfo(name = "lastname") val lastname: String,

)

fun Staff.asDbStaff() = DbStaff(staffId = id, firstname = firstName, lastname = lastName)

fun DbStaff.asDomainStaff() = Staff(id = staffId, firstName = firstname, lastName = lastname)

fun List<DbStaff>.asDomainStaffs() = map { it.asDomainStaff() }
fun List<Staff>.asDbStaffs() = map { it.asDbStaff() }
