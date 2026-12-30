#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"qSYY",
        "nVl0WI2ixZGPlpqeUg==\",\"nonce\":\"OWaq/pWsPiz3Baqd\",\"authTag\":\"rtEAD1Kly82f/wJ5",
        "andEtg==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
