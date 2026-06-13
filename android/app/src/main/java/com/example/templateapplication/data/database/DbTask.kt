package com.example.templateapplication.data.database

import androidx.room.ColumnInfo
import androidx.room.Embedded
import androidx.room.Entity
import androidx.room.PrimaryKey
import com.example.templateapplication.data.Task
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import java.util.Date

@Entity
data class DbTask(
    @PrimaryKey val uid: Int,
    @ColumnInfo(name = "title") val title: String,
    @ColumnInfo(name = "description") val description: String,
    @Embedded(prefix = "from_staff_") val fromStaff: DbStaff,
    @Embedded(prefix = "for_staff_") val forStaff: DbStaff,
    @ColumnInfo(name = "date") val date: String,
    @ColumnInfo(name = "year") val year: Int,
    @ColumnInfo(name = "month") val month: Int,
    @ColumnInfo(name = "day") val day: Int,
    @ColumnInfo(name = "status") val status: Boolean,
)

fun Task.asDbTask() = DbTask(uid = id, title = title, description = description, fromStaff = fromPerson.asDbStaff(), forStaff = forStaff.asDbStaff(), date = timeStamp.toString(), year = timeStamp.getFullYear().toInt(), month = timeStamp.getFullMonth().toInt(), timeStamp.getFullDay().toInt(), status = status)

fun DbTask.asDomainTask() = Task(id = uid, title = title, description = description, fromPerson = fromStaff.asDomainStaff(), forStaff = forStaff.asDomainStaff(), timeStamp = Date(date), status = status)

fun List<DbTask>.asDomainTasks() = map { it.asDomainTask() }
fun List<Task>.asDbTasks() = map { it.asDbTask() }
