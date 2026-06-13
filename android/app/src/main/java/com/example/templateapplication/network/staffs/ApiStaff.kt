package com.example.templateapplication.network.staffs

import com.example.templateapplication.data.Staff
import com.example.templateapplication.network.job.ApiJob
import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiStaff(
    @SerialName("id") val id: Int,
    @SerialName("firstName") val firstName: String,
    @SerialName("lastName") val lastName: String,
    @SerialName("email") val email: String,
    @SerialName("phoneNumber") val phoneNumber: String,
    @SerialName("specialization") val specialization: String?,
    @SerialName("image") val image: String?,
    @SerialName("job") val job: ApiJob,
)

fun ApiStaff.asDomainObject(): Staff = Staff(
    id = id,
    firstName = firstName,
    lastName = lastName,
)

fun List<ApiStaff>.asDomainObjects() = map { it.asDomainObject() }
