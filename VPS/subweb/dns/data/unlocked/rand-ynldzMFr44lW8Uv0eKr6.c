#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"AfNL",
        "/lS0cShx0jNkfUmJeg==\",\"nonce\":\"6sJTysajIINmGSJO\",\"authTag\":\"JDvZZB3dpDYGMADS",
        "rJCi4w==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
