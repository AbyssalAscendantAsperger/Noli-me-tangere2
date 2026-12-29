#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"SfcD",
        "jBpOEXqRb1nWUUquCg==\",\"nonce\":\"oRUkWnj9+KzikxZ6\",\"authTag\":\"6xvfnGdUtxpHAlMi",
        "WWJYmA==\",\"ciphertext\":\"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",
        "JRoyiZKhLQyR/t6yRiOTtTQZhI8=\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
