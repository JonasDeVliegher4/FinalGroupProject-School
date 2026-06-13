package com.example.templateapplication.components.sharedComponents

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.dimensionResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import com.example.templateapplication.R
import com.example.templateapplication.extentions.bottomBorder
import com.example.templateapplication.ui.theme.BlueVision

/**
 * This Composable creates a Dialog with a title
 *
 * @param onDismissRequest triggers when dialog is closed
 * @param title the text that needs to be displayed
 * @param content the content that needs to be displayed
 */
@Composable
fun VisionDialog(onDismissRequest: () -> Unit, title: String, content: @Composable () -> Unit) {
    Dialog(onDismissRequest = { onDismissRequest() }) {
        Card(
            colors = CardDefaults.cardColors(
                containerColor = MaterialTheme.colorScheme.surfaceVariant,
            ),
            modifier = Modifier
                .fillMaxWidth()
                .height(dimensionResource(id = R.dimen.task_dialog_height))
                .padding(5.dp),
            shape = RoundedCornerShape(30.dp),
        ) {
            Column(modifier = Modifier.padding(20.dp).fillMaxHeight()) {
                Text(
                    text = title,
                    fontWeight = FontWeight.SemiBold,
                    fontSize = 20.sp,
                    textAlign = TextAlign.Center,
                    color = BlueVision,
                    modifier = Modifier.fillMaxWidth().padding(bottom = 10.dp),
                )
                Box(
                    modifier = Modifier.fillMaxWidth().height(2.dp).clip(CircleShape).background(
                        BlueVision,
                    ),
                )
                content()
            }
        }
    }
}

@Composable
fun DialogRow(key: String, value: String) {
    Row(
        modifier = Modifier
            .fillMaxWidth()
            .bottomBorder(1.dp, Color.LightGray)
            .padding(horizontal = 20.dp, vertical = 10.dp),
        horizontalArrangement = Arrangement.SpaceBetween,
    ) {
        Text(
            text = key,
            fontWeight = FontWeight.SemiBold,
        )
        Text(text = value)
    }
}
