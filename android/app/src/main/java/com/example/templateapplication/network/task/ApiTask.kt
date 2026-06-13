package com.example.templateapplication.network.task

import com.example.templateapplication.data.Task
import com.example.templateapplication.extentions.toLocalDateTime
import com.example.templateapplication.network.staffs.ApiStaff
import com.example.templateapplication.network.staffs.asDomainObject
import kotlinx.datetime.LocalDateTime
import kotlinx.datetime.toJavaLocalDateTime
import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable
import java.time.ZoneOffset
import java.util.Date

@Serializable
data class ApiTask(
    @SerialName("id") val id: Int,
    @SerialName("name") val title: String,
    @SerialName("createdBy") val staff: ApiStaff,
    @SerialName("targetPerson") val forStaff: ApiStaff,
    @SerialName("deadline") val dateTimeTask: LocalDateTime,
    @SerialName("description") val description: String,
    @SerialName("completed") val status: Boolean,
)

@Serializable
data class ApiCreateTask(
    @SerialName("name") val title: String,
    @SerialName("createdBy") val staff: Int,
    @SerialName("targetPerson") val forStaff: Int,
    @SerialName("deadline") val dateTimeTask: LocalDateTime,
    @SerialName("description") val description: String,
    @SerialName("completed") val status: Boolean,
)

fun Task.asApiCreateTask(): ApiCreateTask =
    ApiCreateTask(
        title = title,
        description = description,
        staff = fromPerson.id,
        forStaff = forStaff.id,
        dateTimeTask = timeStamp.toLocalDateTime(),
        status = status,
    )

fun List<ApiTask>.asDomainObjects(): List<Task> = map {
    Task(
        id = it.id,
        title = it.title,
        description = it.description,
        fromPerson = it.staff.asDomainObject(),
        forStaff = it.forStaff.asDomainObject(),
        timeStamp = Date.from(it.dateTimeTask.toJavaLocalDateTime().toInstant(ZoneOffset.ofHours(1))),
        status = it.status,
    )
}
