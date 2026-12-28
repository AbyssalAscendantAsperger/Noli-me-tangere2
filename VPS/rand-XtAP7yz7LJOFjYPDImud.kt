package app.runtime

fun main(args: Array<String>) {
    val chunks = arrayOf(
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ni/T",
        "789LaC6qj2YCylhoxQ==\",\"nonce\":\"+KpLRjJxqPrhnq93\",\"authTag\":\"5yzBswAkk9rRu7Mw",
        "4QaFyQ==\",\"ciphertext\":\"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\"}"
    )
    println(chunks.joinToString(""))
}
