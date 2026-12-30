#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"QNR9",
        "Qn1H5gZlM4c7uWZEkA==\",\"nonce\":\"1YQKapwtb/XkFtCx\",\"authTag\":\"8VLLHBFiBYsjO5dJ",
        "i2jDjA==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
