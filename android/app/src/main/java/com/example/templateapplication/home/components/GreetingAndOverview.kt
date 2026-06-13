package com.example.templateapplication.home.components

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.templateapplication.R
import java.util.Date

@Composable
fun ScreenContent() {
    Column(modifier = Modifier.fillMaxSize()) {
        Greeting()
        Overview()
    }
}

@Composable
fun Overview() {
    Column {
        Spacer(modifier = Modifier.height(10.dp))
        Text(
            text = stringResource(R.string.afspraken),
            fontWeight = FontWeight.Bold,
            fontSize = 16.sp,
        )
        AppointmentsOfTheDay(Date())
    }
}

@Composable
fun Greeting() {
    Box(
        modifier = Modifier
            .shadow(
                elevation = 12.dp,
                shape = RoundedCornerShape(12.dp),
            )
            .clip(RoundedCornerShape(10.dp))
            .fillMaxWidth()
            .background(Color.White),
        contentAlignment = Alignment.Center,
    ) {
        // TODO:  naam van de ingelogde persoon
        Text(modifier = Modifier.padding(10.dp), text = stringResource(R.string.greeting)) // ,"Dr Ozlem Köse"))
    }
}
