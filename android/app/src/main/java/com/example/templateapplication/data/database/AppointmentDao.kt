package com.example.templateapplication.data.database

import androidx.room.Dao
import androidx.room.Delete
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
import androidx.room.Transaction
import kotlinx.coroutines.flow.Flow

@Dao
interface AppointmentDao {
    @Query("SELECT * FROM DbAppointment")
    fun getAll(): Flow<List<DbAppointment>>

    /*
    //  checken op year, month, day

    @Query(
        "SELECT * FROM DbAppointment WHERE DAY(date) LIKE :year & MONTH(date) LIKE :month & DAY(date) LIKE :day",
    )
    suspend fun findByDate(year: Int, month: Int, day: Int): DbAppointment
*/

    /*
    @Insert
    fun insertAll(vararg dbAppointments: List<DbAppointment>)
    */

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    suspend fun insert(vararg dbAppointments: DbAppointment)

    @Delete
    suspend fun delete(dbAppointment: DbAppointment)

    @Transaction
    suspend fun refreshAppointment(newAppointment: DbAppointment) {
        delete(newAppointment)
        insert(newAppointment)
    }
}
