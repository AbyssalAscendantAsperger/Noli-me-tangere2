package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"NYpN",
		"TL3x4orXs6e/q5QgqA==\",\"nonce\":\"KuXCey/GelRmFFJQ\",\"authTag\":\"ExW+mRK7N3cWZ7zN",
		"B1oEYg==\",\"ciphertext\":\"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",
		"\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
