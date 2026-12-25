#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"N7cI",
        "/YP9/M0m7Xv+mhAxXQ==\",\"nonce\":\"mU/TuklxbgFQZcYr\",\"authTag\":\"uKwPN2lAVEl1KKHw",
        "mBJF/w==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
