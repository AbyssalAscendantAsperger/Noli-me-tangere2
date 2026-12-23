package app.runtime

object Main {
    def main(args: Array[String]): Unit = {
        val chunks = Array(
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"WkDa",
            "5hgd+Fo2icE3dbLhhw==\",\"nonce\":\"Fk8IiXjNlDpMxuuc\",\"authTag\":\"3r5MnKoY/epO78/d",
            "S1bmqA==\",\"ciphertext\":\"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\"}"
        )
        println(chunks.mkString(""))
    }
}
