package com.example.templateapplication.data.database

import androidx.room.Dao
import androidx.room.Delete
import androidx.room.Insert
import androidx.room.Query
import androidx.room.Transaction
import androidx.room.Update
import kotlinx.coroutines.flow.Flow

@Dao
interface TaskDao {
    @Query("SELECT * FROM DbTask ORDER BY Year ASC, Month ASC, Day ASC")
    fun getAll(): Flow<List<DbTask>>

    @Insert
    suspend fun insert(vararg dbTasks: DbTask)

    @Update
    suspend fun update(dbTask: DbTask)

    @Query("DELETE FROM DbTask")
    fun nukeTable()

    @Delete
    suspend fun delete(dbTask: DbTask)

    @Transaction
    suspend fun refreshTask(newTask: DbTask) {
        delete(newTask)
        insert(newTask)
    }
}
