#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"WwjV",
        "ojpke+3pnu0aXMNEsw==\",\"nonce\":\"G+4sXTk1hAVPv+Mr\",\"authTag\":\"65gL9Q/9tV8w6fpg",
        "M4GBcw==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
