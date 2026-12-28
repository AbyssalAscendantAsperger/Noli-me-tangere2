import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"0Zsl",
        "ySWc6O21QOdB6VxgUw==\",\"nonce\":\"djP7XZgEKChWWthF\",\"authTag\":\"iaJYmiY5DsiULOXC",
        "cFM23g==\",\"ciphertext\":\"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\"}"
    ]
    print(chunks.joined())
}

runOutput()
