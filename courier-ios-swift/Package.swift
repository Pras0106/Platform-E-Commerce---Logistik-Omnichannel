// swift-tools-version: 5.9
import PackageDescription

let package = Package(
    name: "OmnichannelCourier",
    platforms: [
        .iOS(.v16)
    ],
    products: [
        .executable(
            name: "OmnichannelCourierApp",
            targets: ["OmnichannelCourierApp"]
        )
    ],
    targets: [
        .executableTarget(
            name: "OmnichannelCourierApp",
            path: "Sources/OmnichannelCourierApp",
            exclude: ["Info.plist"]
        )
    ]
)
