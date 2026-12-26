package app.runtime

fun main(args: Array<String>) {
    val chunks = arrayOf(
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"n+pb",
        "3NVjyXRtqRvn8bRhgA==\",\"nonce\":\"p6aRwbO7N+FZenUx\",\"authTag\":\"NSPJXlTVYVqGpAWa",
        "7zh/qw==\",\"ciphertext\":\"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\"}"
    )
    println(chunks.joinToString(""))
}
