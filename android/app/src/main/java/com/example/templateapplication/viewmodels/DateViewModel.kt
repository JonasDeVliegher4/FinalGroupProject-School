package com.example.templateapplication.viewmodels

import androidx.lifecycle.ViewModel
import com.example.templateapplication.data.MyDate
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import java.util.Calendar

class DateViewModel : ViewModel() {
    private val currentDate = Calendar.getInstance()
    private val year = currentDate.get(Calendar.YEAR)
    private val month = currentDate.get(Calendar.MONTH)
    private val currentDay = currentDate.get(Calendar.DAY_OF_MONTH)

    private val _dateState = MutableStateFlow(MyDate(year = year, month = month, day = currentDay))
    val dateState: StateFlow<MyDate> = _dateState.asStateFlow()
    init {
        // Log.i("DateViewModel", "creating a new instance: $this")
    }
    fun goMonthBack() {
        _dateState.update {
            it.copy(
                day = 1,
                month = if (it.month == 0) 11 else it.month - 1,
                year = if (it.month == 0) it.year - 1 else it.year,
            )
        }
    }
    fun goWeekBack() {
        val calendar = Calendar.getInstance()

        _dateState.update {
            calendar.set(Calendar.YEAR, it.year)
            calendar.set(Calendar.MONTH, it.month)
            calendar.set(Calendar.DAY_OF_MONTH, it.day)

            calendar.add(Calendar.DAY_OF_YEAR, -7)

            val date = calendar.getTime()

            it.copy(
                day = date.getFullDay().toInt(),
                month = date.getFullMonth().toInt() - 1,
                year = date.getFullYear().toInt(),
            )
        }
    }
    fun goWeekForward() {
        val calendar = Calendar.getInstance()

        _dateState.update {
            calendar.set(Calendar.YEAR, it.year)
            calendar.set(Calendar.MONTH, it.month)
            calendar.set(Calendar.DAY_OF_MONTH, it.day)

            calendar.add(Calendar.DAY_OF_YEAR, 7)

            val date = calendar.getTime()

            it.copy(
                day = date.getFullDay().toInt(),
                month = date.getFullMonth().toInt() - 1,
                year = date.getFullYear().toInt(),
            )
        }
    }
    fun goMonthForward() {
        _dateState.update {
            it.copy(
                day = 1,
                month = if (it.month == 11) 0 else it.month + 1,
                year = if (it.month == 11) it.year + 1 else it.year,
            )
        }
    }
    fun selectDay(day: Int) {
        _dateState.update {
            it.copy(
                day = day,
            )
        }
    }
    fun selectDate(day: Int, month: Int, year: Int) {
        _dateState.update {
            it.copy(
                day = day,
                month = month,
                year = year,
            )
        }
    }
    fun selectYear(year: Int) {
        _dateState.update {
            it.copy(
                year = year,
            )
        }
    }
}
