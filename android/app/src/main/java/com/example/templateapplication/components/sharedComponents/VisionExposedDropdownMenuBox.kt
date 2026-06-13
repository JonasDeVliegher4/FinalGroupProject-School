package com.example.templateapplication.components.sharedComponents

import android.widget.Toast
import androidx.compose.foundation.layout.Box
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.ExposedDropdownMenuBox
import androidx.compose.material3.ExposedDropdownMenuDefaults
import androidx.compose.material3.Text
import androidx.compose.material3.TextField
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
/**
 * This Compoable is an dropdownMenu
 *
 * @param list the list that needs to be displayed
 * @param current the currently selected item
 * @param onSelect triggers when an new item is selected
 * @param modifier modifier
 */
@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun VisionExposedDropdownMenuBox(list: List<Any>, current: Int?, onSelect: (Any) -> Unit, modifier: Modifier = Modifier) {
    val context = LocalContext.current
    var expanded by remember { mutableStateOf(false) }
    var selectedItem by remember { mutableStateOf(list[current ?: 0]) }

    Box(
        modifier = modifier,
    ) {
        ExposedDropdownMenuBox(
            expanded = expanded,
            onExpandedChange = {
                expanded = !expanded
            },
        ) {
            TextField(
                value = selectedItem.toString(),
                onValueChange = {},
                readOnly = true,
                trailingIcon = { ExposedDropdownMenuDefaults.TrailingIcon(expanded = expanded) },
                modifier = Modifier.menuAnchor(),
            )

            ExposedDropdownMenu(
                expanded = expanded,
                onDismissRequest = { expanded = false },
            ) {
                list.forEach { item ->
                    DropdownMenuItem(
                        text = { Text(text = item.toString()) },
                        onClick = {
                            selectedItem = item
                            onSelect(item)
                            expanded = false
                            Toast.makeText(context, item.toString(), Toast.LENGTH_SHORT).show()
                        },
                    )
                }
            }
        }
    }
}
