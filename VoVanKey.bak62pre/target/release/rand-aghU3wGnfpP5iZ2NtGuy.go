package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ehqr",
		"yk35vAaWyt10Y+ZgYw==\",\"nonce\":\"R+Pi1AChtkckRHV7\",\"authTag\":\"D0UYKk7oRdBd6j+d",
		"ab4JuA==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
