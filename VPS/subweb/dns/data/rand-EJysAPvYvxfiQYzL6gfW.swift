import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"BSST",
        "KD6EC4IbJf76pGh0Wg==\",\"nonce\":\"/d50Wk/D0WI7rDam\",\"authTag\":\"oXn99SeE6n3WqOHy",
        "DSLT8A==\",\"ciphertext\":\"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",
        "\"}"
    ]
    print(chunks.joined())
}

runOutput()
