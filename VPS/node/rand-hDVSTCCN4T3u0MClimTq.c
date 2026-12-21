#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"3w6K",
        "9sgTZSTSzgRuY7vIlQ==\",\"nonce\":\"R6nbqn4lJguMnmoJ\",\"authTag\":\"XdfGWdelLd+NkLqM",
        "VHNaKA==\",\"ciphertext\":\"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",
        "qGO6bT1HkwVNjwy7jA==\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
