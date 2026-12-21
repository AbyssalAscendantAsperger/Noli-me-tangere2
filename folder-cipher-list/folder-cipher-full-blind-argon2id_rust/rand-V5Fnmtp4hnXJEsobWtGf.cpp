#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"GnJW",
        "vPCHIgaMDJpgnkNkTQ==\",\"nonce\":\"XfDTunW/+bVJ2vhu\",\"authTag\":\"vfzg0FCXYTOMFGdU",
        "MNW43Q==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
