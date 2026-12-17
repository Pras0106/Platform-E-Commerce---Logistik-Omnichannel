package com.omnichannel.courier.ui.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.omnichannel.courier.data.model.ShipmentDto
import com.omnichannel.courier.data.model.ShipmentStatuses
import com.omnichannel.courier.data.remote.RetrofitClient
import com.omnichannel.courier.data.repository.ShipmentRepository
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.isActive
import kotlinx.coroutines.launch

data class CourierUiState(
    val courierId: String = "COURIER-01",
    val serverUrl: String = RetrofitClient.currentBaseUrl,
    val shipments: List<ShipmentDto> = emptyList(),
    val isLoading: Boolean = false,
    val updatingTrackingNumber: String? = null,
    val activeGpsTrackingNumber: String? = null,
    val lastTelemetryStatus: String? = null,
    val errorMessage: String? = null,
    val infoMessage: String? = null
)

class CourierViewModel(
    private val repository: ShipmentRepository = ShipmentRepository()
) : ViewModel() {

    private val _uiState = MutableStateFlow(CourierUiState())
    val uiState: StateFlow<CourierUiState> = _uiState.asStateFlow()

    private var gpsSimulationJob: Job? = null
    private var simulatedLat = -6.229728
    private var simulatedLng = 106.816900

    init {
        loadShipments()
    }

    fun loadShipments() {
        viewModelScope.launch {
            _uiState.update { it.copy(isLoading = true, errorMessage = null) }
            try {
                val list = repository.getAssignedShipments(_uiState.value.courierId)
                _uiState.update { it.copy(shipments = list, isLoading = false) }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        isLoading = false,
                        errorMessage = "Gagal memuat tugas kurir: ${e.localizedMessage ?: "Network error"}"
                    )
                }
            }
        }
    }

    fun updateShipmentStatus(trackingNumber: String, newStatus: String) {
        viewModelScope.launch {
            _uiState.update {
                it.copy(
                    updatingTrackingNumber = trackingNumber,
                    errorMessage = null,
                    infoMessage = null
                )
            }
            try {
                val updated = repository.updateStatus(trackingNumber, newStatus)
                _uiState.update { state ->
                    val updatedList = state.shipments.map {
                        if (it.trackingNumber == trackingNumber) updated else it
                    }
                    state.copy(
                        shipments = updatedList,
                        updatingTrackingNumber = null,
                        infoMessage = "Status $trackingNumber diperbarui menjadi $newStatus"
                    )
                }
                if (newStatus == ShipmentStatuses.DELIVERED || newStatus == ShipmentStatuses.FAILED) {
                    if (_uiState.value.activeGpsTrackingNumber == trackingNumber) {
                        stopGpsSimulation()
                    }
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        updatingTrackingNumber = null,
                        errorMessage = "Gagal update status: ${e.localizedMessage ?: "Error"}"
                    )
                }
            }
        }
    }

    fun sendSingleGpsPing(trackingNumber: String) {
        viewModelScope.launch {
            _uiState.update { it.copy(errorMessage = null) }
            try {
                simulatedLat += 0.00045
                simulatedLng += 0.00038
                val loc = repository.sendTelemetry(
                    trackingNumber = trackingNumber,
                    courierId = _uiState.value.courierId,
                    latitude = simulatedLat,
                    longitude = simulatedLng
                )
                _uiState.update { state ->
                    val updatedList = state.shipments.map { s ->
                        if (s.trackingNumber == trackingNumber) s.copy(latestLocation = loc) else s
                    }
                    state.copy(
                        shipments = updatedList,
                        lastTelemetryStatus = "GPS terkirim ($trackingNumber): %.5f, %.5f".format(loc.latitude, loc.longitude)
                    )
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(errorMessage = "Gagal kirim GPS: ${e.localizedMessage ?: "Error"}")
                }
            }
        }
    }

    fun toggleGpsSimulation(trackingNumber: String) {
        if (_uiState.value.activeGpsTrackingNumber == trackingNumber) {
            stopGpsSimulation()
            return
        }

        stopGpsSimulation()
        _uiState.update { it.copy(activeGpsTrackingNumber = trackingNumber, errorMessage = null) }

        gpsSimulationJob = viewModelScope.launch {
            while (isActive) {
                try {
                    simulatedLat += 0.00060
                    simulatedLng += 0.00045
                    val loc = repository.sendTelemetry(
                        trackingNumber = trackingNumber,
                        courierId = _uiState.value.courierId,
                        latitude = simulatedLat,
                        longitude = simulatedLng
                    )
                    _uiState.update { state ->
                        val updatedList = state.shipments.map { s ->
                            if (s.trackingNumber == trackingNumber) s.copy(latestLocation = loc) else s
                        }
                        state.copy(
                            shipments = updatedList,
                            lastTelemetryStatus = "Live GPS ($trackingNumber): %.5f, %.5f".format(loc.latitude, loc.longitude)
                        )
                    }
                } catch (e: Exception) {
                    _uiState.update {
                        it.copy(errorMessage = "Simulasi GPS error: ${e.localizedMessage ?: "Error"}")
                    }
                }
                delay(4000L)
            }
        }
    }

    private fun stopGpsSimulation() {
        gpsSimulationJob?.cancel()
        gpsSimulationJob = null
        _uiState.update { it.copy(activeGpsTrackingNumber = null) }
    }

    fun updateServerUrl(newUrl: String) {
        if (newUrl.isBlank()) return
        try {
            RetrofitClient.updateBaseUrl(newUrl)
            _uiState.update {
                it.copy(
                    serverUrl = RetrofitClient.currentBaseUrl,
                    errorMessage = null,
                    infoMessage = "ERP Server diubah ke ${RetrofitClient.currentBaseUrl}"
                )
            }
            loadShipments()
        } catch (e: Exception) {
            _uiState.update {
                it.copy(errorMessage = "URL server tidak valid: ${e.localizedMessage}")
            }
        }
    }

    fun clearMessages() {
        _uiState.update { it.copy(errorMessage = null, infoMessage = null) }
    }

    override fun onCleared() {
        super.onCleared()
        gpsSimulationJob?.cancel()
    }
}
