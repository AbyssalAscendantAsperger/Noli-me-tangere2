#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"l8lL",
        "hjPRcm5hh9aiUMhyOw==\",\"nonce\":\"Di+HhBaShkwQkeVJ\",\"authTag\":\"e4UPUlc5xHK9VKTx",
        "JE68/w==\",\"ciphertext\":\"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",
        "34+ki2E=\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
