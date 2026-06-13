package com.example.templateapplication

import android.graphics.drawable.Icon
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.size
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.ExitToApp
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.unit.dp

@Composable
fun VisionTopBar(onLogout: () -> Unit) {
    Row(
        modifier = Modifier
            .fillMaxWidth(),
        horizontalArrangement = Arrangement.SpaceBetween,
        verticalAlignment = Alignment.CenterVertically,
    ) {
        Image(
            painter = painterResource(id = R.drawable.logo_vision),
            contentDescription = "logo",
            modifier = Modifier.size(125.dp),
        )

        IconButton(onClick = onLogout) {
            Icon(
                Icons.Default.ExitToApp,
                contentDescription = "Profile",
                modifier = Modifier.size(125.dp),
            )
        }
    }
}

/*@Composable
@Preview
fun TopBarPreview() {
    VisionTopBar()
}*/
