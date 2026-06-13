package com.example.templateapplication.network.task

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiTasks(
    @SerialName("todos") val tasks: List<ApiTask>,
    @SerialName("totalAmount") val totalAmount: Int,
)
