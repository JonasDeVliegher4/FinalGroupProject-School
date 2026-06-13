package com.example.templateapplication.login

import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.templateapplication.R
import com.example.templateapplication.ui.theme.BlueVision

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun LoginPage(onLogin: () -> Unit) {
    Column(modifier = Modifier.padding(60.dp, 20.dp)) {
        Image(
            painterResource(id = R.drawable.logo_vision),
            contentDescription = "logo",
            Modifier
                .size(180.dp)
                .align(Alignment.CenterHorizontally),
        )
        Text(
            text = "Welkom",
            fontWeight = FontWeight.Bold,
            fontSize = 36.sp,
            color = BlueVision,
            modifier = Modifier.align(Alignment.CenterHorizontally),
        )
        Spacer(modifier = Modifier.weight(1f))

        Button(
            onClick = onLogin,
            colors = ButtonDefaults.buttonColors(containerColor = BlueVision),
            modifier = Modifier.fillMaxWidth().padding(vertical = 16.dp),
        ) {
            Text("Login")
        }
    }
}
