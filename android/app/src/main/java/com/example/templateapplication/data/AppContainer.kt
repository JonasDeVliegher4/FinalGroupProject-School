package com.example.templateapplication.data

import android.content.Context
import androidx.room.Room
import com.example.templateapplication.data.database.VisionDatabase
import com.example.templateapplication.network.AppointmentApiService
import com.example.templateapplication.network.staffs.StaffApiService
import com.example.templateapplication.network.task.TaskApiService
import com.example.templateapplication.session.AuthInterceptor
import com.jakewharton.retrofit2.converter.kotlinx.serialization.asConverterFactory
import kotlinx.serialization.json.Json
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.OkHttpClient
import retrofit2.Retrofit

interface AppContainer {
    val taskRepository: TaskRepository
    val appointmentRepository: AppointmentRepository
    val staffRepository: StaffRepository
}

class DefaultAppContainer(applicationContext: Context) : AppContainer {
    override val taskRepository: TaskRepository by lazy {
        CashingTaskRepository(visionDatabase.taskDao(), taskApiService, applicationContext)
    }
    override val appointmentRepository: AppointmentRepository by lazy {
        CashingAppointmentRepository(visionDatabase.appointmentDao(), appointmentApiService, context = applicationContext)
    }
    override val staffRepository: StaffRepository by lazy {
        ApiStaffRepository(staffApiService)
    }

    // private val baseUrl = "http://192.168.74.101:3000/api/"
    // private val baseUrl = "http://192.168.181.248:3000"
    private val baseUrl = "https://schedule.oogcentrum-vision.be/api/"
    // private val baseUrl = "http://192.168.181.248:3000/api/"
    // private val baseUrl = "http://192.168.181.58:3000/api/"

    //  private val baseUrl = "http://192.168.51.250:3000"
    // private val baseUrl = "http://192.168.181.248:3000"

    // private val baseUrl = "http://192.168.51.250:3000"

    // voor emulator
    // private val baseUrl = "http://10.0.2.2:3000/api/"

    private val retrofit: Retrofit = Retrofit.Builder()
        .addConverterFactory(Json.asConverterFactory("application/json".toMediaType()))
        .client(okhttpClient(applicationContext))
        .baseUrl(baseUrl)
        .build()

    private val appointmentApiService: AppointmentApiService by lazy {
        retrofit.create(AppointmentApiService::class.java)
    }
    private val staffApiService: StaffApiService by lazy {
        retrofit.create(StaffApiService::class.java)
    }

    private val visionDatabase: VisionDatabase by lazy {
        Room.databaseBuilder(
            applicationContext,
            VisionDatabase::class.java,
            "vision-oogcentrum",
        ).fallbackToDestructiveMigration()
            .build()
    }

    private val taskApiService: TaskApiService by lazy {
        retrofit.create(TaskApiService::class.java)
    }

    private fun okhttpClient(context: Context): OkHttpClient {
        return OkHttpClient.Builder()
            .addInterceptor(AuthInterceptor(context))
            .build()
    }
}
