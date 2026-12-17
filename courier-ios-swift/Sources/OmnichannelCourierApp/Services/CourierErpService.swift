import Foundation

enum ErpServiceError: LocalizedError {
    case invalidURL
    case httpError(statusCode: Int, message: String)

    var errorDescription: String? {
        switch self {
        case .invalidURL:
            return "URL ERP tidak valid."
        case .httpError(let statusCode, let message):
            return "HTTP \(statusCode): \(message)"
        }
    }
}

final class CourierErpService {
    private let baseURL: String
    private let session: URLSession
    private let decoder: JSONDecoder
    private let encoder: JSONEncoder

    init(
        baseURL: String = "http://localhost:5000",
        session: URLSession = .shared
    ) {
        self.baseURL = baseURL.trimmingCharacters(in: CharacterSet(charactersIn: "/"))
        self.session = session
        self.decoder = JSONDecoder()
        self.encoder = JSONEncoder()
    }

    func fetchAssignedShipments(courierId: String) async throws -> [ShipmentDto] {
        guard var components = URLComponents(string: "\(baseURL)/api/erp/shipments/assigned") else {
            throw ErpServiceError.invalidURL
        }
        components.queryItems = [URLQueryItem(name: "courierId", value: courierId)]
        guard let url = components.url else {
            throw ErpServiceError.invalidURL
        }

        var request = URLRequest(url: url)
        request.httpMethod = "GET"
        request.setValue("application/json", forHTTPHeaderField: "Accept")

        let (data, response) = try await session.data(for: request)
        try validate(response: response, data: data)
        return try decoder.decode([ShipmentDto].self, from: data)
    }

    func updateShipmentStatus(trackingNumber: String, newStatus: String) async throws -> ShipmentDto {
        let encodedTracking = trackingNumber.addingPercentEncoding(withAllowedCharacters: .urlPathAllowed) ?? trackingNumber
        guard let url = URL(string: "\(baseURL)/api/erp/shipments/\(encodedTracking)/status") else {
            throw ErpServiceError.invalidURL
        }

        var request = URLRequest(url: url)
        request.httpMethod = "PATCH"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.httpBody = try encoder.encode(UpdateShipmentStatusRequest(status: newStatus))

        let (data, response) = try await session.data(for: request)
        try validate(response: response, data: data)
        return try decoder.decode(ShipmentDto.self, from: data)
    }

    func sendTelemetry(
        trackingNumber: String,
        courierId: String,
        latitude: Double,
        longitude: Double
    ) async throws -> CourierLocationDto {
        let encodedTracking = trackingNumber.addingPercentEncoding(withAllowedCharacters: .urlPathAllowed) ?? trackingNumber
        guard let url = URL(string: "\(baseURL)/api/erp/shipments/\(encodedTracking)/telemetry") else {
            throw ErpServiceError.invalidURL
        }

        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.httpBody = try encoder.encode(
            TelemetryRequest(courierId: courierId, latitude: latitude, longitude: longitude)
        )

        let (data, response) = try await session.data(for: request)
        try validate(response: response, data: data)
        return try decoder.decode(CourierLocationDto.self, from: data)
    }

    private func validate(response: URLResponse, data: Data) throws {
        guard let httpResponse = response as? HTTPURLResponse else { return }
        guard (200...299).contains(httpResponse.statusCode) else {
            let bodyText = String(data: data, encoding: .utf8) ?? "Unknown error"
            throw ErpServiceError.httpError(statusCode: httpResponse.statusCode, message: bodyText)
        }
    }
}
