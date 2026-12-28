#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"cyx1",
        "m92Ztj8ritTxbM0X9g==\",\"nonce\":\"INjaxoAFDwnP/JRu\",\"authTag\":\"b26+M9NKTvLFLkSX",
        "8rZxCg==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
