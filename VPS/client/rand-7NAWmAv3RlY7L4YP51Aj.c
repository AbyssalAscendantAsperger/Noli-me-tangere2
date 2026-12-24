#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"tz1+",
        "eE6RwI+65yc+7CC2EQ==\",\"nonce\":\"U29JKFUZ8uR+yd3L\",\"authTag\":\"PbLHfEGRQVsVghNL",
        "LW0k+g==\",\"ciphertext\":\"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",
        "yZr9Bg==\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
