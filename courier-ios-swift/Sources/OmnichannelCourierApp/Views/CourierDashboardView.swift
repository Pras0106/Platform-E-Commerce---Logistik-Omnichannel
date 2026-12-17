import SwiftUI

struct CourierDashboardView: View {
    @StateObject private var viewModel = CourierViewModel()

    var body: some View {
        NavigationStack {
            VStack(spacing: 0) {
                if let telemetry = viewModel.lastTelemetryStatus {
                    HStack(spacing: 8) {
                        Image(systemName: "location.fill")
                            .foregroundStyle(.green)
                        Text(telemetry)
                            .font(.caption.weight(.medium))
                            .foregroundStyle(.primary)
                        Spacer()
                    }
                    .padding(.horizontal)
                    .padding(.vertical, 8)
                    .background(Color.green.opacity(0.12))
                }

                if let error = viewModel.errorMessage {
                    Text(error)
                        .font(.caption)
                        .foregroundStyle(.red)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .padding(10)
                        .background(Color.red.opacity(0.1))
                }

                if let info = viewModel.infoMessage {
                    Text(info)
                        .font(.caption)
                        .foregroundStyle(.indigo)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .padding(10)
                        .background(Color.indigo.opacity(0.1))
                }

                if viewModel.isLoading && viewModel.shipments.isEmpty {
                    Spacer()
                    ProgressView("Memuat tugas kurir...")
                    Spacer()
                } else if viewModel.shipments.isEmpty {
                    Spacer()
                    Text("Belum ada tugas pengiriman untuk \(viewModel.courierId).")
                        .font(.subheadline)
                        .foregroundStyle(.secondary)
                    Spacer()
                } else {
                    List(viewModel.shipments) { shipment in
                        ShipmentCardView(
                            shipment: shipment,
                            isUpdating: viewModel.updatingTrackingNumber == shipment.trackingNumber,
                            isSimulatingGps: viewModel.activeGpsTrackingNumber == shipment.trackingNumber,
                            onPickUp: {
                                Task {
                                    await viewModel.updateStatus(
                                        trackingNumber: shipment.trackingNumber,
                                        newStatus: ShipmentStatus.inTransit
                                    )
                                }
                            },
                            onDeliver: {
                                Task {
                                    await viewModel.updateStatus(
                                        trackingNumber: shipment.trackingNumber,
                                        newStatus: ShipmentStatus.delivered
                                    )
                                }
                            },
                            onFail: {
                                Task {
                                    await viewModel.updateStatus(
                                        trackingNumber: shipment.trackingNumber,
                                        newStatus: ShipmentStatus.failed
                                    )
                                }
                            },
                            onSendGpsPing: {
                                Task {
                                    await viewModel.sendSingleGpsPing(trackingNumber: shipment.trackingNumber)
                                }
                            },
                            onToggleLiveGps: {
                                viewModel.toggleGpsSimulation(trackingNumber: shipment.trackingNumber)
                            }
                        )
                        .listRowSeparator(.hidden)
                        .listRowBackground(Color.clear)
                    }
                    .listStyle(.plain)
                    .refreshable {
                        await viewModel.loadShipments()
                    }
                }
            }
            .background(Color(.systemGroupedBackground))
            .navigationTitle("Kurir: \(viewModel.courierId)")
            .toolbar {
                ToolbarItem(placement: .topBarTrailing) {
                    Button {
                        Task { await viewModel.loadShipments() }
                    } label: {
                        Image(systemName: "arrow.clockwise")
                    }
                }
            }
            .onAppear {
                viewModel.onAppear()
            }
        }
    }
}

private struct ShipmentCardView: View {
    let shipment: ShipmentDto
    let isUpdating: Bool
    let isSimulatingGps: Bool
    let onPickUp: () -> Void
    let onDeliver: () -> Void
    let onFail: () -> Void
    let onSendGpsPing: () -> Void
    let onToggleLiveGps: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack {
                Label(shipment.trackingNumber, systemImage: "shippingbox.fill")
                    .font(.headline.monospaced())
                Spacer()
                Text(shipment.status)
                    .font(.caption2.bold())
                    .padding(.horizontal, 8)
                    .padding(.vertical, 4)
                    .background(statusColor.opacity(0.16))
                    .foregroundStyle(statusColor)
                    .clipShape(Capsule())
            }

            Text("Penerima: \(shipment.recipientName)")
                .font(.subheadline.weight(.semibold))

            Text(shipment.destinationAddress)
                .font(.caption)
                .foregroundStyle(.secondary)

            Text("Order Ref: \(shipment.orderReference)")
                .font(.caption2)
                .foregroundStyle(.tertiary)

            if let loc = shipment.latestLocation {
                Text(String(format: "GPS Terakhir: %.6f, %.6f", loc.latitude, loc.longitude))
                    .font(.caption2.monospaced())
                    .foregroundStyle(.green)
            }

            HStack(spacing: 8) {
                if shipment.status == ShipmentStatus.readyForPickup {
                    Button("Pick Up -> In Transit", action: onPickUp)
                        .buttonStyle(.borderedProminent)
                        .disabled(isUpdating)
                }

                if shipment.status == ShipmentStatus.inTransit {
                    Button("Delivered", action: onDeliver)
                        .buttonStyle(.borderedProminent)
                        .tint(.green)
                        .disabled(isUpdating)

                    Button("Failed", action: onFail)
                        .buttonStyle(.bordered)
                        .tint(.red)
                        .disabled(isUpdating)
                }
            }

            if shipment.status == ShipmentStatus.readyForPickup || shipment.status == ShipmentStatus.inTransit {
                HStack(spacing: 8) {
                    Button("Kirim GPS", action: onSendGpsPing)
                        .buttonStyle(.bordered)

                    Button(isSimulatingGps ? "Stop Live GPS" : "Simulasi Live GPS", action: onToggleLiveGps)
                        .buttonStyle(.borderedProminent)
                        .tint(isSimulatingGps ? .red : .primary)
                }
            }
        }
        .padding()
        .background(Color(.systemBackground))
        .clipShape(RoundedRectangle(cornerRadius: 14, style: .continuous))
        .shadow(color: .black.opacity(0.05), radius: 4, y: 2)
    }

    private var statusColor: Color {
        switch shipment.status {
        case ShipmentStatus.readyForPickup: return .orange
        case ShipmentStatus.inTransit: return .indigo
        case ShipmentStatus.delivered: return .green
        default: return .red
        }
    }
}
