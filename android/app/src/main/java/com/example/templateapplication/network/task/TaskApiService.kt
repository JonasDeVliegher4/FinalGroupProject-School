package com.example.templateapplication.network.task

import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.Headers
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

interface TaskApiService {
    @GET("todo")
    suspend fun getTasks(): ApiTasks

    @Headers("Content-Type: application/json")
    @POST("todo")
    suspend fun createTask(@Body todo: ApiCreateTask)

    @PUT("todo/{id}")
    suspend fun updateTask(@Path("id") id: Int, @Body todo: ApiCreateTask)
}
