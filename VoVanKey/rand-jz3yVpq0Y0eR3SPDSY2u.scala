package app.runtime

object Main {
    def main(args: Array[String]): Unit = {
        val chunks = Array(
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"T+/u",
            "8wvR5tkf3fu2LyF4Zw==\",\"nonce\":\"ROWz1R5964UtG3b3\",\"authTag\":\"Ul1G3UTAd5KkSDUr",
            "E0ldJQ==\",\"ciphertext\":\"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",
            "x0B7zYNxeSVtDexOMLH2l5ks\"}"
        )
        println(chunks.mkString(""))
    }
}
