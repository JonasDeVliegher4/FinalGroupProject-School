package com.example.templateapplication.components.sharedComponents

import androidx.compose.foundation.layout.Column
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.res.integerResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.templateapplication.R
import com.example.templateapplication.ui.theme.BlueVision

/**
 * This Composable displays a title
 *
 * @param title the text that needs to be displayed
 */
@Composable
fun Title(title: String) {
    Column {
        Text(
            text = title,
            fontWeight = FontWeight.Bold,
            fontSize = integerResource(
                id = R.integer.title_size,
            ).sp,
            color = BlueVision,
        )
        DottedLine(height = 10.dp)
    }
}
