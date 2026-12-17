package com.omnichannel.courier.data.model

data class CourierLocationDto(
    val id: Long,
    val courierId: String,
    val shipmentId: String,
    val latitude: Double,
    val longitude: Double,
    val recordedAt: String
)

data class ShipmentDto(
    val id: String,
    val trackingNumber: String,
    val orderReference: String,
    val recipientName: String,
    val destinationAddress: String,
    val assignedCourierId: String,
    val status: String,
    val updatedAt: String,
    val latestLocation: CourierLocationDto?
)

data class UpdateShipmentStatusRequest(
    val status: String
)

data class TelemetryRequest(
    val courierId: String,
    val latitude: Double,
    val longitude: Double
)

object ShipmentStatuses {
    const val READY_FOR_PICKUP = "READY_FOR_PICKUP"
    const val IN_TRANSIT = "IN_TRANSIT"
    const val DELIVERED = "DELIVERED"
    const val FAILED = "FAILED"
}
