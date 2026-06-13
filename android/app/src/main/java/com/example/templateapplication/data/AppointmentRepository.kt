package com.example.templateapplication.data

import android.content.Context
import android.util.Log
import com.example.templateapplication.data.database.AppointmentDao
import com.example.templateapplication.data.database.asDbAppointment
import com.example.templateapplication.data.database.asDbAppointments
import com.example.templateapplication.data.database.asDomainAppointments
import com.example.templateapplication.network.AppointmentApiService
import com.example.templateapplication.network.appointments.asDomainObjects
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.map
import kotlinx.coroutines.flow.onEach
import java.io.Console

interface AppointmentRepository {
    fun getAppointment(): Flow<List<Appointment>>
    suspend fun insertAppointment(appointment: Appointment)
    suspend fun refresh()
}

/*
class ApiAppointmentRepository(private val appointmentApiService: AppointmentApiService) : AppointmentRepository {
    override fun getTasks(): Flow<List<Appointment>> {
        return appointmentApiService.getAppointments().appointments.asDomainObjects()
    }

    override suspend fun insertTask(task: Task) {
        TODO("Not yet implemented")
    }
}
*/
class CashingAppointmentRepository(private val appointmentDao: AppointmentDao, private val appointmentApiService: AppointmentApiService, context: Context) : AppointmentRepository {
    override fun getAppointment() = appointmentDao.getAll().map { it.asDomainAppointments() }
        .onEach { if (it.isEmpty()) refresh() }

    override suspend fun insertAppointment(appointment: Appointment) = appointmentDao.insert(appointment.asDbAppointment())

    override suspend fun refresh() {
        // flow {
        //     emit(appointmentApiService.getAppointments())
        // }

        // note the actual api request still uses coroutines
        try {
            appointmentApiService.getAppointments().appointments.asDomainObjects()
                .asDbAppointments().forEach {
                    appointmentDao.insert(it) }
        } catch (e: Exception) {
            // log something
        }
    }
}
