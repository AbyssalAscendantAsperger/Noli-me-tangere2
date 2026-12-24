#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"95JR",
        "zwjGUN+pSSfd3aL9IA==\",\"nonce\":\"z8ssSPmQB5dptnyv\",\"authTag\":\"jS7biBdBxecZG886",
        "R3nKsQ==\",\"ciphertext\":\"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",
        "5j20ug1/y2M5bFdWZEzCyD+6\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
