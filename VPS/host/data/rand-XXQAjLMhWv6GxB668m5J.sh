#!/usr/bin/env bash
set -euo pipefail
IFS=$'\n\t'

chunks=(
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k"
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"5Ynm"
    "bed+uhZWMfSAuZ3wWg==\",\"nonce\":\"7G/OPc6GjlcQmjnZ\",\"authTag\":\"gCjMxNsfi8a8GlG+"
    "pdF+mw==\",\"ciphertext\":\"b/UXw0CwuWmm5ThDbY6jL2Eou3SDjKJHhNwt+lT4EIYnpZpA1MVZ"
    "7eqn4z6UfFyHumT5KvniyRDS9Sbv0McpiQXe18vpWhsiuHaA/4FEk87zFERw4a132xOpDtmDe7k4"
    "LhqNH/ILrHydtlPYkXEQjXtWGTqd7ERUwVKPtrwE6htoB9PVGPxqGS3DV5/f+IRM6+yObIj/SPnk"
    "QUiv+0dtX1KvGIIyYk19tQb7fW6uIRCvGPlcuM3tyKY5Bo+U/n1+B8typCRewGPKw3iS+22hveW4"
    "xYhVE+qaB8f9neDCOckg8RDw+l2mLEm3XjBGhrpDNS9c5miHBJoCU6emVN0/ZoKXuLy/ATcB6nmG"
    "38LffeMIgj4q9A2qyFMAfwNMS4F8z0an4HXN8YOogvjxCloHZUOVnlawQYZvxKgpXAnlns1TCdV7"
    "F/8eNtZu6YQY+K6wijwy/75Gzn9FNqc/V9ZQa4zUawEtNFDpdmek5q+NxIERJOSKg4DI/bSt1FUc"
    "2UoVK33HbUo/IAAQmwCHsO4TcGoqlwoBSwJmFNRtUD8kdD7cH/Kbzym02S+hyTy8FL5T1taxmLqP"
    "/zzqUdRPyhGcSdA7UMVX1goIfAoOsSxPDFL4rQoYVYwZBMim/4rzwJF3uYWrRj+YCs6IcpX2SzpV"
    "gUZTXB6pzCdAWjLTV+7sn2URk+jkelJRGAgTPJd7U/sfV4r0QFgTlyevjLDDNudA+V/pQv34e2Kc"
    "EFKDkkEBMA3milMmyyrDHxCe/vUDs6dSx6pUeSbjTqEj+BDZv6dPpPmqqc76M9iIBSTHj6nd2aNb"
    "MvAurM/1LqavgBlohrBCYYw5r4tjn8Fm/t15DW4KmMlxD9qlop3h8XMxklPxkmkWYJQ4tuDJuKkZ"
    "P8Rykb2Ryd0e6HVamcqsB/0LIPmS9tIYIzhSNeiohSguzOMjlPrDg5onx1W/eqyzns+2VIzlhu+P"
    "ulhG3nFVKBIwnvhU/+uEThq/Fk9k/lMfx8kXtuBJCDHmybN2aJG+Hg1RIJwSDBKWzj8D5iYNUOCw"
    "W8gqEoxFSvdzm4CASYILdvBG5R25PO0ukxGYWaqkE2T89sEk566pk056gPUuz54QDkWpT0PeG/tW"
    "BNnt13gdTwKGsRYzsNB7POX0OhCAE8yi7LLnAp9qJfsjNbznuE8NzyYXhn2FRKzSm7uLUJVaCbFt"
    "qtqxjRtmsSdgweXb5LG7o1dBbWHNZYcnaLtNf6g9j+KC4HdHJK1RUacg2NtwTiMrVBgyEYStzfXV"
    "BhFg7CyNNv1u8rGKS4LvyW0ocBpy1u5Y7vakB6rlfdmvAc0SD6nOYXZJPuOhqSY7mVBjKMbivUoD"
    "RWatSdUixogXAoCJ9j2DIUuObAE=\"}"
)
printf '%s' "${chunks[@]}"
printf '\n'
