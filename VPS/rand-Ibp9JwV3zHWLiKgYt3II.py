#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vtY9",
        "6ejCjRB25Joq0CglbA==\",\"nonce\":\"2+eq+tpx+Tx9W3dD\",\"authTag\":\"CLZl9B5po/Qz3T3V",
        "WmfbfA==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
