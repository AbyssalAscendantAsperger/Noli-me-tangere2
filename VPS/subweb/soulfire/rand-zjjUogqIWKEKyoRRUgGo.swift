import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"6mYk",
        "PAYLCAuLcA+gTCfQHQ==\",\"nonce\":\"nGj+ODW3NzMj5+x7\",\"authTag\":\"tO9KC/yTpylYTOTs",
        "8mVczg==\",\"ciphertext\":\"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",
        "q1QY\"}"
    ]
    print(chunks.joined())
}

runOutput()
