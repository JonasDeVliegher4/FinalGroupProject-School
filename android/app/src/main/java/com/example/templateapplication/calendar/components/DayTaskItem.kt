package com.example.templateapplication.calendar.components

import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.res.integerResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.templateapplication.R
import com.example.templateapplication.data.Appointment
import com.example.templateapplication.extentions.bottomBorder
import com.example.templateapplication.extentions.getHourMins
import com.example.templateapplication.ui.theme.BlueVision

/**
 * This Composable is an item that displays a task
 *
 * @param task the task to be displayed
 */
@Composable
fun DayTaskItem(task: Appointment) {
    // DateTimeFormatterBuilder().appendPattern("HH:mm").toFormatter()
    var isVisible by rememberSaveable { mutableStateOf(false) }

    if (isVisible) {
        TaskDialog(task = task) { isVisible = false }
    }

    Row(
        modifier = Modifier
            .fillMaxWidth()
            .bottomBorder(1.dp, Color.LightGray)
            .padding(horizontal = dimensionResource(id = R.dimen.padding_task_item_horizontal), vertical = dimensionResource(id = R.dimen.padding_task_item_vertical))
            .clickable { isVisible = true },

    ) {
        Text(
            text = task.timeStamp.getHourMins(),
            maxLines = 1,
            fontWeight = FontWeight.SemiBold,
            fontSize = integerResource(id = R.integer.daytaskitem_time_size).sp,
        )

        Spacer(modifier = Modifier.width(6.dp))
        Box(
            modifier = Modifier
                .height(20.dp)
                .width(3.dp)
                .clip(CircleShape)
                .background(BlueVision),
        )
        Spacer(modifier = Modifier.width(6.dp))

        Column {
            Text(
                text = task.title,
                maxLines = 1,
                overflow = TextOverflow.Ellipsis,
            )
            Text(
                text = task.forStaff.toString(),
                maxLines = 1,
                overflow = TextOverflow.Ellipsis,
                fontWeight = FontWeight.Light,
                color = Color.Gray,
                fontSize = integerResource(id = R.integer.daytaskitem_doctorname_size).sp,
            )
        }
    }
}
