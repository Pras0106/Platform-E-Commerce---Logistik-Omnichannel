package com.omnichannel.courier.ui.screens

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.LocalShipping
import androidx.compose.material.icons.filled.LocationOn
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material.icons.filled.Settings
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.AssistChip
import androidx.compose.material3.AssistChipDefaults
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.material3.TopAppBar
import androidx.compose.material3.TopAppBarDefaults
import androidx.compose.runtime.Composable
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.omnichannel.courier.data.model.ShipmentDto
import com.omnichannel.courier.data.model.ShipmentStatuses
import com.omnichannel.courier.ui.viewmodel.CourierViewModel

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun CourierDashboardScreen(viewModel: CourierViewModel) {
    val state by viewModel.uiState.collectAsState()
    var showServerDialog by remember { mutableStateOf(false) }

    if (showServerDialog) {
        ServerUrlDialog(
            currentUrl = state.serverUrl,
            onDismiss = { showServerDialog = false },
            onSave = { newUrl ->
                viewModel.updateServerUrl(newUrl)
                showServerDialog = false
            }
        )
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = {
                    Column {
                        Text("Omnichannel Kurir", fontWeight = FontWeight.Bold)
                        Text(
                            text = "${state.courierId} • ${state.serverUrl.removeSuffix("/")}",
                            style = MaterialTheme.typography.labelSmall,
                            color = Color(0xFFCBD5E1)
                        )
                    }
                },
                actions = {
                    IconButton(onClick = { showServerDialog = true }) {
                        Icon(
                            imageVector = Icons.Default.Settings,
                            contentDescription = "Server Settings",
                            tint = Color.White
                        )
                    }
                    IconButton(onClick = { viewModel.loadShipments() }) {
                        Icon(
                            imageVector = Icons.Default.Refresh,
                            contentDescription = "Refresh",
                            tint = Color.White
                        )
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = Color(0xFF0F172A),
                    titleContentColor = Color.White
                )
            )
        }
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
        ) {
            state.lastTelemetryStatus?.let { telemetryMsg ->
                Surface(
                    color = Color(0xFFECFDF5),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Row(
                        modifier = Modifier.padding(horizontal = 16.dp, vertical = 8.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Icon(
                            imageVector = Icons.Default.LocationOn,
                            contentDescription = null,
                            tint = Color(0xFF059669)
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(
                            text = telemetryMsg,
                            style = MaterialTheme.typography.bodySmall,
                            color = Color(0xFF065F46),
                            fontWeight = FontWeight.Medium
                        )
                    }
                }
            }

            state.errorMessage?.let { err ->
                Surface(
                    color = Color(0xFFFFF1F2),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = err,
                        color = Color(0xFF9F1239),
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }

            state.infoMessage?.let { info ->
                Surface(
                    color = Color(0xFFEEF2FF),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = info,
                        color = Color(0xFF3730A3),
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }

            if (state.isLoading && state.shipments.isEmpty()) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator()
                }
            } else if (state.shipments.isEmpty()) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    Text("Belum ada tugas pengiriman untuk ${state.courierId}.")
                }
            } else {
                LazyColumn(
                    contentPadding = PaddingValues(16.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    items(state.shipments, key = { it.id }) { shipment ->
                        ShipmentCard(
                            shipment = shipment,
                            isUpdating = state.updatingTrackingNumber == shipment.trackingNumber,
                            isSimulatingGps = state.activeGpsTrackingNumber == shipment.trackingNumber,
                            onPickUp = {
                                viewModel.updateShipmentStatus(
                                    shipment.trackingNumber,
                                    ShipmentStatuses.IN_TRANSIT
                                )
                            },
                            onDeliver = {
                                viewModel.updateShipmentStatus(
                                    shipment.trackingNumber,
                                    ShipmentStatuses.DELIVERED
                                )
                            },
                            onFail = {
                                viewModel.updateShipmentStatus(
                                    shipment.trackingNumber,
                                    ShipmentStatuses.FAILED
                                )
                            },
                            onSendGpsPing = { viewModel.sendSingleGpsPing(shipment.trackingNumber) },
                            onToggleLiveGps = { viewModel.toggleGpsSimulation(shipment.trackingNumber) }
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun ShipmentCard(
    shipment: ShipmentDto,
    isUpdating: Boolean,
    isSimulatingGps: Boolean,
    onPickUp: () -> Unit,
    onDeliver: () -> Unit,
    onFail: () -> Unit,
    onSendGpsPing: () -> Unit,
    onToggleLiveGps: () -> Unit
) {
    val (statusBg, statusText) = when (shipment.status) {
        ShipmentStatuses.READY_FOR_PICKUP -> Color(0xFFFEF3C7) to Color(0xFF92400E)
        ShipmentStatuses.IN_TRANSIT -> Color(0xFFE0E7FF) to Color(0xFF3730A3)
        ShipmentStatuses.DELIVERED -> Color(0xFFD1FAE5) to Color(0xFF065F46)
        else -> Color(0xFFFFE4E6) to Color(0xFF9F1239)
    }

    Card(
        shape = RoundedCornerShape(16.dp),
        colors = CardDefaults.cardColors(containerColor = Color.White),
        elevation = CardDefaults.cardElevation(defaultElevation = 2.dp),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(modifier = Modifier.padding(16.dp)) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.LocalShipping,
                        contentDescription = null,
                        tint = MaterialTheme.colorScheme.primary
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = shipment.trackingNumber,
                        fontFamily = FontFamily.Monospace,
                        fontWeight = FontWeight.Bold,
                        style = MaterialTheme.typography.titleMedium
                    )
                }

                AssistChip(
                    onClick = {},
                    label = {
                        Text(
                            text = shipment.status,
                            style = MaterialTheme.typography.labelSmall,
                            fontWeight = FontWeight.Bold
                        )
                    },
                    colors = AssistChipDefaults.assistChipColors(
                        containerColor = statusBg,
                        labelColor = statusText
                    )
                )
            }

            Spacer(modifier = Modifier.height(8.dp))
            Text(
                text = "Penerima: ${shipment.recipientName}",
                fontWeight = FontWeight.SemiBold,
                style = MaterialTheme.typography.bodyMedium
            )
            Text(
                text = shipment.destinationAddress,
                style = MaterialTheme.typography.bodySmall,
                color = Color(0xFF475569)
            )
            Text(
                text = "Order Ref: ${shipment.orderReference}",
                style = MaterialTheme.typography.labelSmall,
                color = Color(0xFF64748B)
            )

            shipment.latestLocation?.let { loc ->
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = "GPS Terakhir: %.6f, %.6f".format(loc.latitude, loc.longitude),
                    style = MaterialTheme.typography.labelSmall,
                    fontFamily = FontFamily.Monospace,
                    color = Color(0xFF059669)
                )
            }

            Spacer(modifier = Modifier.height(12.dp))

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                if (shipment.status == ShipmentStatuses.READY_FOR_PICKUP) {
                    Button(
                        onClick = onPickUp,
                        enabled = !isUpdating,
                        modifier = Modifier.weight(1f)
                    ) {
                        Text("Pick Up -> In Transit")
                    }
                }

                if (shipment.status == ShipmentStatuses.IN_TRANSIT) {
                    Button(
                        onClick = onDeliver,
                        enabled = !isUpdating,
                        colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF059669)),
                        modifier = Modifier.weight(1f)
                    ) {
                        Text("Delivered")
                    }
                    OutlinedButton(
                        onClick = onFail,
                        enabled = !isUpdating
                    ) {
                        Text("Failed", color = Color(0xFFDC2626))
                    }
                }
            }

            if (shipment.status == ShipmentStatuses.IN_TRANSIT || shipment.status == ShipmentStatuses.READY_FOR_PICKUP) {
                Spacer(modifier = Modifier.height(8.dp))
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    OutlinedButton(
                        onClick = onSendGpsPing,
                        modifier = Modifier.weight(1f)
                    ) {
                        Text("Kirim GPS")
                    }
                    Button(
                        onClick = onToggleLiveGps,
                        colors = ButtonDefaults.buttonColors(
                            containerColor = if (isSimulatingGps) Color(0xFFDC2626) else Color(0xFF0F172A)
                        ),
                        modifier = Modifier.weight(1f)
                    ) {
                        Text(if (isSimulatingGps) "Stop Live GPS" else "Simulasi Live GPS")
                    }
                }
            }
        }
    }
}

@Composable
private fun ServerUrlDialog(
    currentUrl: String,
    onDismiss: () -> Unit,
    onSave: (String) -> Unit
) {
    var urlInput by remember(currentUrl) { mutableStateOf(currentUrl) }

    AlertDialog(
        onDismissRequest = onDismiss,
        title = { Text("Pengaturan Server ERP") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(8.dp)) {
                Text(
                    text = "Pilih preset koneksi ke laptop atau masukkan IP Wi-Fi laptop Anda:",
                    style = MaterialTheme.typography.bodySmall
                )
                OutlinedTextField(
                    value = urlInput,
                    onValueChange = { urlInput = it },
                    label = { Text("ERP Base URL") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    OutlinedButton(
                        onClick = { urlInput = "http://127.0.0.1:5000/" },
                        modifier = Modifier.weight(1f)
                    ) {
                        Text("HP USB (adb)", style = MaterialTheme.typography.labelSmall)
                    }
                    OutlinedButton(
                        onClick = { urlInput = "http://10.0.2.2:5000/" },
                        modifier = Modifier.weight(1f)
                    ) {
                        Text("Emulator", style = MaterialTheme.typography.labelSmall)
                    }
                }
            }
        },
        confirmButton = {
            Button(onClick = { onSave(urlInput) }) {
                Text("Simpan")
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) {
                Text("Batal")
            }
        }
    )
}
