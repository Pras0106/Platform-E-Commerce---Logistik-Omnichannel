package com.omnichannel.courier

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.lifecycle.viewmodel.compose.viewModel
import com.omnichannel.courier.ui.screens.CourierDashboardScreen
import com.omnichannel.courier.ui.theme.OmnichannelCourierTheme
import com.omnichannel.courier.ui.viewmodel.CourierViewModel

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            OmnichannelCourierTheme {
                val courierViewModel: CourierViewModel = viewModel()
                CourierDashboardScreen(viewModel = courierViewModel)
            }
        }
    }
}
