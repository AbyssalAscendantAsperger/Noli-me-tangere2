#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"FYHs",
        "Zc/TRYbA5xbo/G3M/g==\",\"nonce\":\"tx9L66u445D49p6P\",\"authTag\":\"MdTdBqr2ORUXOcgA",
        "V9txuQ==\",\"ciphertext\":\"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",
        "\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
