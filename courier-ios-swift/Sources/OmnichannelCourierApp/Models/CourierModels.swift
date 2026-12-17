import Foundation

enum ShipmentStatus {
    static let readyForPickup = "READY_FOR_PICKUP"
    static let inTransit = "IN_TRANSIT"
    static let delivered = "DELIVERED"
    static let failed = "FAILED"
}

struct CourierLocationDto: Codable, Identifiable, Equatable {
    let id: Int64
    let courierId: String
    let shipmentId: String
    let latitude: Double
    let longitude: Double
    let recordedAt: String
}

struct ShipmentDto: Codable, Identifiable, Equatable {
    let id: String
    let trackingNumber: String
    let orderReference: String
    let recipientName: String
    let destinationAddress: String
    let assignedCourierId: String
    let status: String
    let updatedAt: String
    var latestLocation: CourierLocationDto?
}

struct UpdateShipmentStatusRequest: Codable {
    let status: String
}

struct TelemetryRequest: Codable {
    let courierId: String
    let latitude: Double
    let longitude: Double
}
