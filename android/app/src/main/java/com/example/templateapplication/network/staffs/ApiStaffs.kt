package com.example.templateapplication.network.staffs

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiStaffs(
    @SerialName("staffs") val staffs: List<ApiStaff>,
    @SerialName("totalAmount") val totalAmount: Int,
)
