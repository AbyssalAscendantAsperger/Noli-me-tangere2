#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vBrR",
        "vcMxBYT5/WMe8pl2ng==\",\"nonce\":\"WRWPyZpLoFwGm3Lw\",\"authTag\":\"8e7MVQ/tOTSzpcTP",
        "VbByXA==\",\"ciphertext\":\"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",
        "Ra5fbrhwOw==\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
