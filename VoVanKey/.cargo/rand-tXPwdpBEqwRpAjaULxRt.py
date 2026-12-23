#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"e6gX",
        "Oa1ztAqXlB4gA0mUSg==\",\"nonce\":\"JfYo00BNaWaZBu9A\",\"authTag\":\"zEi7IFjwXudWWggD",
        "M3NZCw==\",\"ciphertext\":\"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",
        "b+0Uw8ZBaKjRlzSeOsU=\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
