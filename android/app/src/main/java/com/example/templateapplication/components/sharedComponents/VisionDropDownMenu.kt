package com.example.templateapplication.components.sharedComponents

import android.widget.Toast
import androidx.compose.foundation.layout.Box
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext

/**
 * This Compoable is an dropdownMenu
 *
 * @param list the list that needs to be displayed
 * @param expanded if the dropdown if expanded
 * @param onDismissRequest triggers when the dropdown is closed
 * @param onSelect triggers when an new item is selected
 * @param modifier modifier
 */
@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun VisionDropDownMenu(list: List<Any>, expanded: Boolean, onDismissRequest: () -> Unit, onSelect: (Any) -> Unit, modifier: Modifier = Modifier) {
    val context = LocalContext.current

    Box() {
        DropdownMenu(
            expanded = expanded,
            onDismissRequest = onDismissRequest,
            modifier = modifier,
        ) {
            list.forEach { item ->
                DropdownMenuItem(
                    text = { Text(text = item.toString()) },
                    onClick = {
                        onSelect(item)
                        onDismissRequest()
                        Toast.makeText(context, item.toString(), Toast.LENGTH_SHORT).show()
                    },

                )
            }
        }
    }
}
