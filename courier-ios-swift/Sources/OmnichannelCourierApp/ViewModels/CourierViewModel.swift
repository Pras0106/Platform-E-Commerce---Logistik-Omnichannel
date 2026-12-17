import CoreLocation
import Foundation

@MainActor
final class CourierViewModel: ObservableObject {
    @Published var courierId: String = "COURIER-01"
    @Published var shipments: [ShipmentDto] = []
    @Published var isLoading: Bool = false
    @Published var updatingTrackingNumber: String?
    @Published var activeGpsTrackingNumber: String?
    @Published var lastTelemetryStatus: String?
    @Published var errorMessage: String?
    @Published var infoMessage: String?

    private let erpService: CourierErpService
    let locationManager: LocationManager

    private var gpsSimulationTask: Task<Void, Never>?
    private var simulatedLatitude: Double = -6.229728
    private var simulatedLongitude: Double = 106.816900

    init(
        erpService: CourierErpService = CourierErpService(),
        locationManager: LocationManager = LocationManager()
    ) {
        self.erpService = erpService
        self.locationManager = locationManager
    }

    func onAppear() {
        locationManager.requestPermissionAndStart()
        Task {
            await loadShipments()
        }
    }

    func loadShipments() async {
        isLoading = true
        errorMessage = nil
        do {
            shipments = try await erpService.fetchAssignedShipments(courierId: courierId)
        } catch {
            errorMessage = "Gagal memuat tugas kurir: \(error.localizedDescription)"
        }
        isLoading = false
    }

    func updateStatus(trackingNumber: String, newStatus: String) async {
        updatingTrackingNumber = trackingNumber
        errorMessage = nil
        infoMessage = nil

        do {
            let updated = try await erpService.updateShipmentStatus(
                trackingNumber: trackingNumber,
                newStatus: newStatus
            )
            if let index = shipments.firstIndex(where: { $0.trackingNumber == trackingNumber }) {
                shipments[index] = updated
            }
            infoMessage = "Status \(trackingNumber) diperbarui menjadi \(newStatus)"

            if (newStatus == ShipmentStatus.delivered || newStatus == ShipmentStatus.failed),
               activeGpsTrackingNumber == trackingNumber {
                stopGpsSimulation()
            }
        } catch {
            errorMessage = "Gagal update status: \(error.localizedDescription)"
        }

        updatingTrackingNumber = nil
    }

    func sendSingleGpsPing(trackingNumber: String) async {
        errorMessage = nil
        let coord = resolveCoordinate()

        do {
            let loc = try await erpService.sendTelemetry(
                trackingNumber: trackingNumber,
                courierId: courierId,
                latitude: coord.latitude,
                longitude: coord.longitude
            )
            applyLocationUpdate(trackingNumber: trackingNumber, location: loc)
            lastTelemetryStatus = String(
                format: "GPS terkirim (%@): %.5f, %.5f",
                trackingNumber,
                loc.latitude,
                loc.longitude
            )
        } catch {
            errorMessage = "Gagal kirim GPS: \(error.localizedDescription)"
        }
    }

    func toggleGpsSimulation(trackingNumber: String) {
        if activeGpsTrackingNumber == trackingNumber {
            stopGpsSimulation()
            return
        }

        stopGpsSimulation()
        activeGpsTrackingNumber = trackingNumber
        errorMessage = nil

        gpsSimulationTask = Task { [weak self] in
            guard let self else { return }
            while !Task.isCancelled {
                let coord = self.resolveCoordinate(stepForSimulation: true)
                do {
                    let loc = try await self.erpService.sendTelemetry(
                        trackingNumber: trackingNumber,
                        courierId: self.courierId,
                        latitude: coord.latitude,
                        longitude: coord.longitude
                    )
                    self.applyLocationUpdate(trackingNumber: trackingNumber, location: loc)
                    self.lastTelemetryStatus = String(
                        format: "Live GPS (%@): %.5f, %.5f",
                        trackingNumber,
                        loc.latitude,
                        loc.longitude
                    )
                } catch {
                    self.errorMessage = "Simulasi GPS error: \(error.localizedDescription)"
                }

                try? await Task.sleep(nanoseconds: 4_000_000_000)
            }
        }
    }

    func stopGpsSimulation() {
        gpsSimulationTask?.cancel()
        gpsSimulationTask = nil
        activeGpsTrackingNumber = nil
    }

    private func resolveCoordinate(stepForSimulation: Bool = false) -> CLLocationCoordinate2D {
        if !stepForSimulation, let realCoord = locationManager.currentCoordinate {
            return realCoord
        }
        simulatedLatitude += 0.00055
        simulatedLongitude += 0.00042
        return CLLocationCoordinate2D(latitude: simulatedLatitude, longitude: simulatedLongitude)
    }

    private func applyLocationUpdate(trackingNumber: String, location: CourierLocationDto) {
        if let index = shipments.firstIndex(where: { $0.trackingNumber == trackingNumber }) {
            shipments[index].latestLocation = location
        }
    }
}
