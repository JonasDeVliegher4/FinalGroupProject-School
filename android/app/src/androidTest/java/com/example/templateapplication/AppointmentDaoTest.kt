package com.example.templateapplication

import android.content.Context
import androidx.room.Room
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.example.templateapplication.data.Appointment
import com.example.templateapplication.data.Patient
import com.example.templateapplication.data.Staff
import com.example.templateapplication.data.database.AppointmentDao
import com.example.templateapplication.data.database.VisionDatabase
import com.example.templateapplication.data.database.asDbAppointment
import com.example.templateapplication.data.database.asDomainAppointment
import junit.framework.TestCase.assertEquals
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import java.io.IOException
import java.util.Date

@RunWith(AndroidJUnit4::class)
class AppointmentDaoTest {
    private lateinit var appointmentDao: AppointmentDao
    private lateinit var visionDb: VisionDatabase

    private var appointment1 = Appointment(1, "doe iets", "random beschrijving", Patient(1, "Wannes", "De Tollenaere"), Staff(2, "Gert", "F"), Date())
    private var appointment2 = Appointment(2, "doe iets2.0", "random beschrijving2.0", Patient(3, "Emilio", "Tena Romero"), Staff(4, "Kobe", "Van Den Broeck"), Date())

    // unility functions
    private suspend fun addOneTaskToDb() {
        appointmentDao.insert(appointment1.asDbAppointment())
    }

    private suspend fun addTwoTasksToDb() {
        appointmentDao.insert(appointment1.asDbAppointment())
        appointmentDao.insert(appointment2.asDbAppointment())
    }

    @Before
    fun createDb() {
        val context: Context = ApplicationProvider.getApplicationContext()
        // Using an in-memory database because the information stored here disappears when the
        // process is killed.
        visionDb = Room.inMemoryDatabaseBuilder(context, VisionDatabase::class.java)
            // Allowing main thread queries, just for testing.
            .allowMainThreadQueries()
            .build()
        appointmentDao = visionDb.appointmentDao()
    }

    @After
    @Throws(IOException::class)
    fun closeDb() {
        visionDb.close()
    }

    @Test
    @Throws(Exception::class)
    fun daoInert_insertTaskIntoDB() = runBlocking {
        addOneTaskToDb()
        val allItems = appointmentDao.getAll().first()
        assertEquals(allItems[0].asDomainAppointment(), appointment1)
    }

    @Test
    @Throws(Exception::class)
    fun daoGetAllTasks_returnsAllTasksFromDB() = runBlocking {
        addTwoTasksToDb()
        val allItems = appointmentDao.getAll().first()
        assertEquals(allItems[0].asDomainAppointment(), appointment1)
        assertEquals(allItems[1].asDomainAppointment(), appointment2)
    }
}
