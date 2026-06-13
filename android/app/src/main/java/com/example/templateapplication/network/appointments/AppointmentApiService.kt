package com.example.templateapplication.network

import com.example.templateapplication.network.appointments.ApiAppointments
import retrofit2.http.GET

interface AppointmentApiService {
    @GET("appointment")
    suspend fun getAppointments(): ApiAppointments
}
