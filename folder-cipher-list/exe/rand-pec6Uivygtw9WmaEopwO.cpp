#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"x+Bk",
        "x6LBIGve9ocF9S/GzQ==\",\"nonce\":\"BhGFioxhr65i2p8i\",\"authTag\":\"DFRYPXlKNIK3c2on",
        "ljrJ7Q==\",\"ciphertext\":\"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",
        "Z4G+\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
