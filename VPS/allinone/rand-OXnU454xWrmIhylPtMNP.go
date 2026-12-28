package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"I853",
		"UeO4ZkN0mlDRex/tpQ==\",\"nonce\":\"cutZOy2CxZ/UOB0m\",\"authTag\":\"orssRHmrLAXgAL2+",
		"oUpUWQ==\",\"ciphertext\":\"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\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
