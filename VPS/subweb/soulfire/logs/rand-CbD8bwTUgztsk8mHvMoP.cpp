#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"uS5Y",
        "sBGjQGrWkz0zHopt0g==\",\"nonce\":\"xzBf0RBm9tU2d4kx\",\"authTag\":\"m9UkZ0UH1v6TDQ5H",
        "PQotig==\",\"ciphertext\":\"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",
        "01mUNNQiN14=\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
