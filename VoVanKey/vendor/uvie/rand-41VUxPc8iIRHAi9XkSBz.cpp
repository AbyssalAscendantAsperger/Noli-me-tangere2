#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"/ImB",
        "/iUdYeQSRfuwOOLfag==\",\"nonce\":\"rCvgkWCJGQX+hB7T\",\"authTag\":\"3ZCtpkUHAQC97Ecc",
        "4z4vSA==\",\"ciphertext\":\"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",
        "p9N9jKlDyCWA3suFNGJV7QVKtr0=\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
