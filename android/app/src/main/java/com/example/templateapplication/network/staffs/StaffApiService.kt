package com.example.templateapplication.network.staffs

import retrofit2.http.GET

interface StaffApiService {
    @GET("staff")
    suspend fun getStaffs(): ApiStaffs
}
