#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"4NeS",
        "blnGPLMQBY+MDVJCkA==\",\"nonce\":\"gciM2Kf4XosW3j0H\",\"authTag\":\"2yuc5PgLEtczRABS",
        "DtvK9Q==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
