#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"LMxA",
        "DUuhSvZ+zAgV8GJQkw==\",\"nonce\":\"o36QeOoPQo/7t5cQ\",\"authTag\":\"AU6tAhyPjTs5N8Ry",
        "Eqs0Gw==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
