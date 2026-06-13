package com.example.templateapplication.home

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.padding
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.example.templateapplication.R
import com.example.templateapplication.components.sharedComponents.Title
import com.example.templateapplication.home.components.ScreenContent

@Composable
fun HomePage() {
    Column(modifier = Modifier.fillMaxSize()) {
        Column(modifier = Modifier.padding(bottom = 5.dp)) {
            Title(stringResource(R.string.home_title))
        }
        ScreenContent()
    } }
