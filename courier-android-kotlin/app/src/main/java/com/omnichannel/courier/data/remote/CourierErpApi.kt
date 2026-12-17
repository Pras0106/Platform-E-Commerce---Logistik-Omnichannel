package com.omnichannel.courier.data.remote

import com.omnichannel.courier.data.model.CourierLocationDto
import com.omnichannel.courier.data.model.ShipmentDto
import com.omnichannel.courier.data.model.TelemetryRequest
import com.omnichannel.courier.data.model.UpdateShipmentStatusRequest
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.PATCH
import retrofit2.http.POST
import retrofit2.http.Path
import retrofit2.http.Query

interface CourierErpApi {

    @GET("api/erp/shipments/assigned")
    suspend fun getAssignedShipments(
        @Query("courierId") courierId: String
    ): List<ShipmentDto>

    @PATCH("api/erp/shipments/{trackingNumber}/status")
    suspend fun updateShipmentStatus(
        @Path("trackingNumber") trackingNumber: String,
        @Body request: UpdateShipmentStatusRequest
    ): ShipmentDto

    @POST("api/erp/shipments/{trackingNumber}/telemetry")
    suspend fun sendTelemetry(
        @Path("trackingNumber") trackingNumber: String,
        @Body request: TelemetryRequest
    ): CourierLocationDto
}
