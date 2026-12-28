import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"rqxP",
        "hPGA+i8P4vDFebR57g==\",\"nonce\":\"zkyoufKAd0kawkqd\",\"authTag\":\"wLrs4/+tFAAGfQ9J",
        "TZcXeQ==\",\"ciphertext\":\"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\"}"
    ]
    print(chunks.joined())
}

runOutput()
