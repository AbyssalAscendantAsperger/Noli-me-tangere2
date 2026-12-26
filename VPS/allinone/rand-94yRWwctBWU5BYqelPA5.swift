import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"2eWF",
        "tVmCMsCviJgLA1xnIw==\",\"nonce\":\"ic7p3SOHMLAzZ8JU\",\"authTag\":\"DOeH+HzeYtJzvLdp",
        "TS32mw==\",\"ciphertext\":\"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\"}"
    ]
    print(chunks.joined())
}

runOutput()
