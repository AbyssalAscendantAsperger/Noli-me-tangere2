import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"2sLu",
        "1Nc24tFZ90y5fIbndA==\",\"nonce\":\"Ewculn1M8YONQqmn\",\"authTag\":\"ntO6Up4JPTv/OpTm",
        "F5Gx1A==\",\"ciphertext\":\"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",
        "415l\"}"
    ]
    print(chunks.joined())
}

runOutput()
