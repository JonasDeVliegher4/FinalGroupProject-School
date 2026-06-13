package com.example.templateapplication.network.job

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class ApiJob(
    @SerialName("id") val id: Int,
    @SerialName("name") val name: String,
)
