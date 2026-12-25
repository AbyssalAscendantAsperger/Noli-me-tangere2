#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"j6An",
        "6H0LAdB8D4WrSjNmkA==\",\"nonce\":\"l3Cg13OREwSMEBYd\",\"authTag\":\"W9OXOuqqAqMBZkBW",
        "YNu25g==\",\"ciphertext\":\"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",
        "60e1rzoX4fE3rkBszPcP69tlUw==\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
