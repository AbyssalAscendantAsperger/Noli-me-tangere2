package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"RYFt",
		"uCWqhXiKKn1kGSVp9Q==\",\"nonce\":\"v6UGa0nDsDowLd0V\",\"authTag\":\"IxhBapLgDs0px6nq",
		"Btex8A==\",\"ciphertext\":\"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",
		"el0IOsCO+p/KmY5+FvzHAbCBHvpSzMs=\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
