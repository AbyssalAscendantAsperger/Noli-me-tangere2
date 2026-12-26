package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"L2+d",
		"Zvm8YZhv2khI/cplYg==\",\"nonce\":\"JJqBoNpTeEyWIzKH\",\"authTag\":\"4dVrHG+AFO1eS26t",
		"HUEk6A==\",\"ciphertext\":\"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",
		"\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
