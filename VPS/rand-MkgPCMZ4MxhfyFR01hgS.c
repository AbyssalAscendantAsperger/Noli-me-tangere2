#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"T7BX",
        "cWlW5yf9NFDB7N77yA==\",\"nonce\":\"TOu5VcXXpEAD7vUj\",\"authTag\":\"45q0bNwSG9KFFk0r",
        "RPkmyw==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
