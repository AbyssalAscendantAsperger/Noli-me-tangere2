#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"d3Fd",
        "U+sSdEYeI7LtuUV2aQ==\",\"nonce\":\"0R8nRZQAT2ZjuthV\",\"authTag\":\"nTzhDOL3mYKE3CNm",
        "7kiPVw==\",\"ciphertext\":\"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",
        "SQLAjyqa\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
