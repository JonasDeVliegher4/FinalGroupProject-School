package com.example.templateapplication

import android.content.Context
import androidx.room.Room
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.example.templateapplication.data.Staff
import com.example.templateapplication.data.Task
import com.example.templateapplication.data.database.TaskDao
import com.example.templateapplication.data.database.VisionDatabase
import com.example.templateapplication.data.database.asDbTask
import com.example.templateapplication.data.database.asDomainTask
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
class TaskDaoTest {
    private lateinit var taskDao: TaskDao
    private lateinit var visionDb: VisionDatabase

    private var task1 = Task(1, "doe iets", "random beschrijving", Staff(1, "Wannes", "De Tollenaere"), Staff(2, "Gert", "F"), Date(), true)
    private var task2 = Task(2, "doe iets2.0", "random beschrijving2.0", Staff(3, "Emilio", "Tena Romero"), Staff(4, "Kobe", "Van Den Broeck"), Date(), true)

    // unility functions
    private suspend fun addOneTaskToDb() {
        taskDao.insert(task1.asDbTask())
    }

    private suspend fun addTwoTasksToDb() {
        taskDao.insert(task1.asDbTask())
        taskDao.insert(task2.asDbTask())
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
        taskDao = visionDb.taskDao()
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
        val allItems = taskDao.getAll().first()
        assertEquals(allItems[0].asDomainTask(), task1)
    }

    @Test
    @Throws(Exception::class)
    fun daoGetAllTasks_returnsAllTasksFromDB() = runBlocking {
        addTwoTasksToDb()
        val allItems = taskDao.getAll().first()
        assertEquals(allItems[0].asDomainTask(), task1)
        assertEquals(allItems[1].asDomainTask(), task2)
    }
}
