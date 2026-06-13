package com.example.templateapplication.data.database

import androidx.room.Dao
import androidx.room.Delete
import androidx.room.Insert
import androidx.room.Query
import kotlinx.coroutines.flow.Flow

@Dao
interface StaffDao {
    @Query("SELECT * FROM DbStaff")
    fun getAll(): Flow<List<DbStaff>>

    @Insert
    suspend fun insert(vararg dbStaff: DbStaff)

    @Delete
    suspend fun delete(dbStaff: DbStaff)
}
