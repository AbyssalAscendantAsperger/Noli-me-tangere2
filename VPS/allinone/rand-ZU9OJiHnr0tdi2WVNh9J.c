#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"4niF",
        "pfOm0uZd+04mbX0OBQ==\",\"nonce\":\"B829h1mQkBdT+pFN\",\"authTag\":\"DuTY6Tgu8yveFKMQ",
        "tMxudA==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
