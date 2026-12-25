#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"+B6a",
        "d5OL/d1b98aAXWoC0w==\",\"nonce\":\"7rZjFOYdMrlo8DfZ\",\"authTag\":\"+snxlME6bBNBomu8",
        "sCmXEg==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
