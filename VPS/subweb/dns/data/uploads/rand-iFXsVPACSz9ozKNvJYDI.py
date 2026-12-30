#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"5rVO",
        "ySy13C32YaTqqi9B9A==\",\"nonce\":\"5L5ahkXKq6BVV+mc\",\"authTag\":\"lK0ctzYfe7L7h5Pj",
        "SG3K+Q==\",\"ciphertext\":\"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",
        "7kBPvHDIY5q/3QZET8AXucBrou4=\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
