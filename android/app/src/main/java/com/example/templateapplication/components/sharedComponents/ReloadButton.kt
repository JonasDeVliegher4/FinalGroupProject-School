import androidx.compose.material3.Button
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.res.stringResource
import com.example.templateapplication.R


/**
 * This Composable displays a reload button
 *
 * @param onclick triggers when the onclick event is fired
 */
@Composable
fun ReloadButton(onclick: () -> Unit) {
    Button(onClick = onclick) {
        Text(text = stringResource(R.string.calendar_button_reload))
    }
}
