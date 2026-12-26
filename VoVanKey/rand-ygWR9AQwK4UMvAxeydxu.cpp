#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vnEq",
        "+9gyCQlvhvs6v17pKA==\",\"nonce\":\"dYDkud0gZaNTdNML\",\"authTag\":\"BxJsUAO1rcnbZRKG",
        "Cp8sVg==\",\"ciphertext\":\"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",
        "AmxLysj/krbHd4/Y0PKWfSrU/lx4\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
