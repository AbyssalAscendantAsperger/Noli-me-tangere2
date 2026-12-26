#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"9Fgr",
        "VjjKhlNlwaKLU9Cp0A==\",\"nonce\":\"AWkjBBkMQVUCAnYq\",\"authTag\":\"EwzKSJXO/CYz3qvK",
        "nYcj2g==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
