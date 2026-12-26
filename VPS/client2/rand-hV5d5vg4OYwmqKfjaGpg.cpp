#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"TrJu",
        "8uDlMwY6q0cXVBomcQ==\",\"nonce\":\"Vl2QtkIbrfOYkMlj\",\"authTag\":\"pE37gALAPC9f+ukQ",
        "1zSJvQ==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
