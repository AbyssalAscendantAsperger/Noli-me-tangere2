package app.runtime

fun main(args: Array<String>) {
    val chunks = arrayOf(
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"8zO5",
        "jXan2FlKV+kaxLSxxg==\",\"nonce\":\"kRpGs/u1stxUb8jB\",\"authTag\":\"1LJu8PmW7zE/9Vay",
        "ZV9xSg==\",\"ciphertext\":\"AxCXSLaOPJ7lMItGHW0nX2nmsRttEHaxBnHkX9KumjwC59UUs14I",
        "Z3FyH07lrLDzuajnvCtmEapHEXuKFRl4pQEjUBQcCoxzfn+xmfGITkrhQD0N8G10EGWwAOQBCEcM",
        "/7EX2CtvmTmMUJeWEh7wXSqbiUyCUa+EbA0TNCTIWCg/I4RKUsS/DUlWKIZUp8h7s6Nz3q/03JmP",
        "mlmEocYxUJZMjlAYfd2SOjObZsXAh6WyaVQUwXiLhCjb9v4kxruxpSFxSYyZ9s9gwOr2gpewHB/W",
        "aPBOTl1buB15zAmkwh8M4x4Nv3JqTowq9Z8qZfLU9nDCOS9vrWGGitEmTi0Eeoyl13OHCtkZOT3m",
        "+RiDbVFLNt3iiv8NeXTXj9WCu6rXDaB71stkbut2XwJIv5dj7dLltkZ7qPqMSgO0RhsX/4WO/+Jh",
        "RV2VkaVHQUywOTUcIEMynNhh8bfyyLCGskJ+7F8d+TcnvY/GGK99dAyePqV9qIu6M50tMkZlq6wE",
        "EjpOS+5KQREqfJ6t1bKixYzUVZ4DZCzJzDlA4Mf3YYlxufDmc7Hv+rADSGtQsQ8JRYd5lGlnMBJh",
        "3C4t5oo8Mo3oizbNMXo+T+P/sGWirqkpimbrGiape9zb+RmHBZYmZyU59INjxm11oXCVY19pQOFA",
        "s88Q5iWMywqlVFDgMSiAbqGivYCteBx1V3pj4BzFD8JkVDQdIYZKTxtJ58fJV6LCK+TCm4cuJ21T",
        "JiINHSrhvetbqZW51ue/1VEcUM/b0QNRIh4YROD1IfOvjUs505s5Ai1bo4+J+1wsSDMScMPpd4w5",
        "u8Gjn0r7cUrJSjfl29qfefRo6HMWm07k8T0hcOgvyyJAMtoF9gqBxTqhiTD6YnsB26NLEhUcKg8y",
        "wYakeMZ4vVIyXFVtd4s4P8fwPMEIBWCyPYeQYNqYBDOvrw+kH4swza3dISubvKmA47SUZFPjf2+c",
        "wWX2tmPRdBVP4q3pLcLC/8XVGry3UWICvjfgQ2vEUESg2uNdCNcv06HPbIOHujroZlQsA4pCWb8u",
        "oic5Htb7NLfO+zs2IHtxZgifwDgfsnEz5BcPYbSR7hvM3WkKMN6dQPDdAVj29F1kF1Yd1PPUrLqR",
        "/u68JPbk7a5AxYh13Jv/Xkon4zV/w2s6c72ONptZ2E4yv39UHJ2k/a2CR86Wg5KTkM9WmTczWWRg",
        "KIaddCz1ojFfPE2+/xUZcPMcHhoi3fGSmTtc7WURrIQCt11sOV0TnKdl1AgLByIJNEPX4vtlZ5aF",
        "MomPdaQygKmsWFup55Qt+UvieQxD1tCqgk2Y1LxYInRsWSZ6OTc4qQUdIZRZNn9Rm0pYocldVIJn",
        "jXDHS7rH+rBMTK3t1pX2sTFUSQnAZSYmlH5lNjPd5+YrFmISUuLqqxHPnya28x491Mrl8LqKeQCF",
        "Awrr05lU2BUJ3ASji2KJ7WNHisLiUmtq429s6LTPIvPsJ324cqwNvA1nKmQBb9yCik+aRdeVq+qA",
        "QlAabuNlMLhRJzuvQSJHCera50eQypQ1IMvBR8uU4LJy8dL8PiKi02XRSabrH5um9ddY4f3+ZGmp",
        "4k7PAxkJsnsm/qpk2U+VFMqXtnUbM7+o2jJy7bg5v7Oet5zLYqoo3L5ZZGYbHBkn7SCVJlyDHp94",
        "2fji1tnA5hRs2MfjwH71MW21doJrzATmNQn7vM9p6+Dr7fS99J05jZta\"}"
    )
    println(chunks.joinToString(""))
}
