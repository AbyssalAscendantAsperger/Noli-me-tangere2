#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"wKh5",
        "Kb/XgEAOeVpbx+ZWVg==\",\"nonce\":\"szKB3s2mz7LIJXPD\",\"authTag\":\"Bkb8XQA4oDmCAnJk",
        "LL7Q3g==\",\"ciphertext\":\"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",
        "4SbP9O1U1JF4eIQ/uTp0Mlc=\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
