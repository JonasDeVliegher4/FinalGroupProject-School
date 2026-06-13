package com.example.templateapplication.data

import java.util.Date

interface ITask {
    val id: Int
    val title: String
    val description: String
    val fromPerson: Any
    val forStaff: Staff
    val timeStamp: Date
}

data class Task(
    override val id: Int,
    override val title: String,
    override val description: String,
    override val fromPerson: Staff,
    override val forStaff: Staff,
    override val timeStamp: Date,
    var status: Boolean,
) : ITask {
    override fun equals(other: Any?) = (other is Task) &&
        id == other.id
}

data class Appointment(
    override val id: Int,
    override val title: String,
    override val description: String,
    override val fromPerson: Patient,
    override val forStaff: Staff,
    override val timeStamp: Date,
) : ITask {
    override fun equals(other: Any?) = (other is Appointment) &&
        id == other.id
}
