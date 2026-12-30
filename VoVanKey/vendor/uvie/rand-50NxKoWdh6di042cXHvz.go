package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"j3oY",
		"BqgnMeeUyPoywy2Ycg==\",\"nonce\":\"NAm50KQx18H/R40/\",\"authTag\":\"tMHUxzqV3toR+bH8",
		"DfLZfg==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
