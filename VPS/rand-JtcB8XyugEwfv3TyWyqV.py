#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"fqiR",
        "w/QiXO8hZLChhltZxQ==\",\"nonce\":\"vk3wK1v+qzS+zQ0B\",\"authTag\":\"NqxgoBbLlTg2hHcA",
        "AqeXfA==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
