#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"XSmC",
        "QF+QK0gpkUSnycyvuw==\",\"nonce\":\"nBqXmoUjt1+B0Pds\",\"authTag\":\"6dXmTUgSj8vNKCWk",
        "+xFkkg==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
