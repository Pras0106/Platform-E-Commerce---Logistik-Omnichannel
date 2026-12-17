package com.omnichannel.courier.data.repository

import com.omnichannel.courier.data.model.CourierLocationDto
import com.omnichannel.courier.data.model.ShipmentDto
import com.omnichannel.courier.data.model.TelemetryRequest
import com.omnichannel.courier.data.model.UpdateShipmentStatusRequest
import com.omnichannel.courier.data.remote.CourierErpApi
import com.omnichannel.courier.data.remote.RetrofitClient

class ShipmentRepository(
    private val apiProvider: () -> CourierErpApi = { RetrofitClient.api }
) {
    suspend fun getAssignedShipments(courierId: String): List<ShipmentDto> {
        return apiProvider().getAssignedShipments(courierId)
    }

    suspend fun updateStatus(trackingNumber: String, newStatus: String): ShipmentDto {
        return apiProvider().updateShipmentStatus(
            trackingNumber = trackingNumber,
            request = UpdateShipmentStatusRequest(status = newStatus)
        )
    }

    suspend fun sendTelemetry(
        trackingNumber: String,
        courierId: String,
        latitude: Double,
        longitude: Double
    ): CourierLocationDto {
        return apiProvider().sendTelemetry(
            trackingNumber = trackingNumber,
            request = TelemetryRequest(
                courierId = courierId,
                latitude = latitude,
                longitude = longitude
            )
        )
    }
}
