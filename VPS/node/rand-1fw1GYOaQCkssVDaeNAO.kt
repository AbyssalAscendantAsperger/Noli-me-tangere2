package app.runtime

fun main(args: Array<String>) {
    val chunks = arrayOf(
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Iakc",
        "i1tKCug/3po4Ha/woA==\",\"nonce\":\"RKF2UujZ0mt7yVCY\",\"authTag\":\"t7xg4PQLF0yj7OUJ",
        "TtEJFg==\",\"ciphertext\":\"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\"}"
    )
    println(chunks.joinToString(""))
}
