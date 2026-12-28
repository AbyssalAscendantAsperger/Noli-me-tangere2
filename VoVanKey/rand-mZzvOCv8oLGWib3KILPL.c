#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"1LbE",
        "ymp5E0wGK5VUo1ovgw==\",\"nonce\":\"aagJ9FEwhiQXOejV\",\"authTag\":\"8EmeuoCx5OvdGjsX",
        "St/5ww==\",\"ciphertext\":\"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",
        "fVrFyv0xoIJf4jGMXYMKywn2ZBuVNDXTEqI=\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
