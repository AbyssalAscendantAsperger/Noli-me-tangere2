import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"SYZ2",
        "UFeJFv12UGNk+ubgbQ==\",\"nonce\":\"L84z68e0qYJp5lir\",\"authTag\":\"WRfzbsh9gc5MBsz2",
        "3igiUA==\",\"ciphertext\":\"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",
        "YxRmWO2L1NRJvgjp\"}"
    ]
    print(chunks.joined())
}

runOutput()
