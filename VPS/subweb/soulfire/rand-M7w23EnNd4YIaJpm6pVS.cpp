#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"dHJt",
        "EBv9KyjdU8T/TZ0qbQ==\",\"nonce\":\"pVzpei6Q5AMRxUmW\",\"authTag\":\"q/+ZhTSz4GDe6J4A",
        "SweyUw==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
