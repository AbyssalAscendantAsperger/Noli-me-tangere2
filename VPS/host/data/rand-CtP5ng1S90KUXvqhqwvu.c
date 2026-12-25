#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"SDM8",
        "hK0xnMe9oB7Qw+ABHQ==\",\"nonce\":\"9SY30f8MuStwsF9X\",\"authTag\":\"mSyQmV26p2M3sxMx",
        "2zMO/w==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
