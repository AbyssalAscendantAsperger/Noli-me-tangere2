package app.runtime

object Main {
    def main(args: Array[String]): Unit = {
        val chunks = Array(
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"bove",
            "TCGzgyx4Xa86v/jbfQ==\",\"nonce\":\"HDUNg2EkIQzhQPUg\",\"authTag\":\"y7OZipxRwUWSDa4w",
            "d9CvAA==\",\"ciphertext\":\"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",
            "pusnAVJWTLRq2mVsL8fOCJgYUus=\"}"
        )
        println(chunks.mkString(""))
    }
}
