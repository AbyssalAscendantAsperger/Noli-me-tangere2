#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"7qr6",
        "mswlg6fpu21rHlEWRw==\",\"nonce\":\"S8tI+a0s2hJXiq/W\",\"authTag\":\"nQ/jEwkIpDWwgH8L",
        "Zi/S1A==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
