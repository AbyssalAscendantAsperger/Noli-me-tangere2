package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"YTQC",
		"5O0TsjxmVrlbSLbAyg==\",\"nonce\":\"Ti2/D83XQn8xfPvO\",\"authTag\":\"NZbWfkXl3/gUq2RT",
		"jKVs5g==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
