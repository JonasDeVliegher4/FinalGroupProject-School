package com.example.templateapplication.extentions

import kotlinx.datetime.FixedOffsetTimeZone
import kotlinx.datetime.Instant
import kotlinx.datetime.LocalDateTime
import kotlinx.datetime.UtcOffset
import kotlinx.datetime.toLocalDateTime
import java.text.SimpleDateFormat
import java.util.Date

fun Date.getHourMins(): String = SimpleDateFormat("HH:mm").format(this)
fun Date.getFullHours(): String = SimpleDateFormat("HH").format(this)
fun Date.getFullMins(): String = SimpleDateFormat("mm").format(this)
fun Date.getFullDay(): String = SimpleDateFormat("dd").format(this)
fun Date.getFullMonth(): String = SimpleDateFormat("MM").format(this)
fun Date.getFullYear(): String = SimpleDateFormat("yyyy").format(this)
fun Date.getDayMonth(): String = SimpleDateFormat("dd/MM").format(this)
fun Date.getDayMonthYear(): String = SimpleDateFormat("dd/MM/yyyy").format(this)
fun Date.toLocalDateTime(): LocalDateTime =
    Instant.fromEpochMilliseconds(this.time).toLocalDateTime(
        FixedOffsetTimeZone(
            UtcOffset.ZERO,
        ),
    )
