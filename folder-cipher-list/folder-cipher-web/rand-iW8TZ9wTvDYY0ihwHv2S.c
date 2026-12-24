#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Rw1r",
        "13dD7PfryYSITu3/qA==\",\"nonce\":\"yT4m3csnA21QDvbf\",\"authTag\":\"qmgWdAMuleAaCFxF",
        "We+yWw==\",\"ciphertext\":\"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\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
