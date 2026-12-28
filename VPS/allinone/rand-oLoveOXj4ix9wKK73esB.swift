import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"5nvS",
        "KCm+In9PpND/1TrnXw==\",\"nonce\":\"U0SjCtiOimq3gRgR\",\"authTag\":\"ayWU60B5WHedx3Ek",
        "mh0TrQ==\",\"ciphertext\":\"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\"}"
    ]
    print(chunks.joined())
}

runOutput()
