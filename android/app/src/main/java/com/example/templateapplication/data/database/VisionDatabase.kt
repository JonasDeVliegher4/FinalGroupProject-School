package com.example.templateapplication.data.database

import androidx.room.Database
import androidx.room.RoomDatabase

@Database(entities = [DbAppointment::class, DbTask::class, DbPatient::class, DbStaff::class], version = 18)
abstract class VisionDatabase : RoomDatabase() {
    abstract fun appointmentDao(): AppointmentDao
    abstract fun taskDao(): TaskDao
    abstract fun staffDao(): StaffDao
}
