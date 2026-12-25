package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"6BlY",
		"qPqz8Rm4Ql4/cXpT9w==\",\"nonce\":\"6msXZehGuiVrLUGL\",\"authTag\":\"NMd2tBvLhWmCoNQX",
		"dLbO1A==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
