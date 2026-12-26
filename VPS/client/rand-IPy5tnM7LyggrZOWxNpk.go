package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"jDBo",
		"evICTjl3iGmy2n/uPA==\",\"nonce\":\"D/NLAKIBjroMY/aY\",\"authTag\":\"60YZVwfD6gSNlcKI",
		"YTxgxQ==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
