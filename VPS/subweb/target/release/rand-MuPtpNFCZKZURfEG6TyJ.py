#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"uncU",
        "d0LrtYzF4RHdOPb92g==\",\"nonce\":\"EpPAhuwlJudFunwV\",\"authTag\":\"/SeYCGfcn1SJx6pK",
        "8hJKlw==\",\"ciphertext\":\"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\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
