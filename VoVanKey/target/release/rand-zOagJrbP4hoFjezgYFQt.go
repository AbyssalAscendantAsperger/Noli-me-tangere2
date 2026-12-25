package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"A10I",
		"Z+6il4NzaDOH3GrUGg==\",\"nonce\":\"aR83Fa6PtZ7EFUN7\",\"authTag\":\"Diyl7OEs4qNKP939",
		"Q+TKzg==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
