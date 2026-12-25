import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"XePS",
        "gt6C11h4FORGSXhuiQ==\",\"nonce\":\"L0JXvElOZitlCOUy\",\"authTag\":\"bpTSWO+Gkw5NcUvl",
        "oduMsQ==\",\"ciphertext\":\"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\"}"
    ]
    print(chunks.joined())
}

runOutput()
