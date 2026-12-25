#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"niTs",
        "JbNbv46acQuNYEB9gw==\",\"nonce\":\"iQWH2JK6CVk0WnlN\",\"authTag\":\"UmiJx4kqimTyYR3P",
        "ctymxg==\",\"ciphertext\":\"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",
        "zCjXD5snRyaVE1WUqMuSXsCCfzExioibKJw=\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
