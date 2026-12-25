#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"6ATI",
        "a6AFW8/GWO+iobCqjA==\",\"nonce\":\"iDRXH2SUEjgCrNEB\",\"authTag\":\"28ZatCCvYoHNlm3A",
        "uk4ZVA==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
