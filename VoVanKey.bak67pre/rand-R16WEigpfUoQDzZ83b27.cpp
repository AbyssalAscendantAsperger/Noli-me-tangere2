#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"VbGP",
        "UNJ6mNe6SH3hUK5m3Q==\",\"nonce\":\"L5scR/N0AfZ6XV5v\",\"authTag\":\"LhmEMSgw17qYMfJc",
        "NJV43g==\",\"ciphertext\":\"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",
        "J4X1T3JWrgKeHBZ6unTSNJvxi30=\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
