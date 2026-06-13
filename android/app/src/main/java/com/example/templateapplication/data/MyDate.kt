package com.example.templateapplication.data

import java.util.Date

data class MyDate(val year: Int, val month: Int, val day: Int) {
    override fun toString() = "$day/${month + 1}/$year"

    fun toDate(): Date {
        return Date(year - 1900, month, day + 1)
    }
}
