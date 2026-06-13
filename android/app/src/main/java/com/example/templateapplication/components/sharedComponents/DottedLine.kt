package com.example.templateapplication.components.sharedComponents

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.unit.Dp
import com.example.templateapplication.ui.theme.BlueVision


/**
 * This Composable displays a dotted line
 *
 * @param height the height of the line
 */
@Composable
fun DottedLine(height: Dp) {
    @Composable
    fun Line(size: Dp) {
        Box(
            modifier = Modifier.size(size).clip(CircleShape).background(BlueVision),
        )
    }

    Row(
        modifier = Modifier.height(height),
    ) {
        Line(height)
        Spacer(modifier = Modifier.width(height / 2))
        Line(height * 3)
        Spacer(modifier = Modifier.width(height / 2))
        Line(height)
    }
}
