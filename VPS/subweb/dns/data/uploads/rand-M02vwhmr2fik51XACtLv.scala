package app.runtime

object Main {
    def main(args: Array[String]): Unit = {
        val chunks = Array(
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"q0vh",
            "FaFnoyKMhooIyU9eJA==\",\"nonce\":\"13PR2MK0BPrFpfow\",\"authTag\":\"qfiXA1DI8tY0WRyD",
            "5N5B2A==\",\"ciphertext\":\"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\"}"
        )
        println(chunks.mkString(""))
    }
}
