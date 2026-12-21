#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"PZEE",
        "j0Izl27dqgifNtALLw==\",\"nonce\":\"rffrMnrqpOWfHjR8\",\"authTag\":\"fXIDLY996q64+X/9",
        "2PIstg==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
