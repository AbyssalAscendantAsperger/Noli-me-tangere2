#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Uoug",
        "jETTr1KA7N7yeLEw9Q==\",\"nonce\":\"+anxI+GTTcyry0Ew\",\"authTag\":\"UeCRDwIjOib5ZKHa",
        "+pv0qQ==\",\"ciphertext\":\"fWUZPAfifhJ2JxIbxzsj3k3Jw/vDbsOn4gSc/l6jbrRvzysr3Jt3",
        "vmDgkBZZXaubUNTw/8mcgHz1tN/i/05F1Kw+sUYeJ6XhxJrQuFsvmdHsRrEQEwI2bKJgywC9YBiR",
        "Rmwr2jbGUR3HPped6CQidWwb9lfLdkXPHi/xDHRd2w+WZHRbmLtBGzZw2XsMDCf0yaBz6wULADWz",
        "CQbJeA207XyxcZS7S8Jr+UZJRksgnhFs8wc9sFL9dbUr7P7cnPjUJ0PHXXRa+Fjll1IeBjoJvOrk",
        "CTGRvER8xkND7gI6EanD/xetr7InrfsRs5MJp/DIodU7pni8pqOQJ9sEpXlzF1XkBCfmHGgqGU+Q",
        "hbr2kdOQ/yhyqtcFHGdYJJ8baY8yRazKInVb00iFUn1EsSUCeHQxshTDeMWGLtwlOdVxiThqnFZc",
        "H365CAAuYBG1EWJEeG+smXpGKU5EHwDOV58RWyvrhx3c7wISMqRRrNGlCEBZ7B2sZtTxheTzwc0K",
        "FoOUzp9IorNONs+2Z10aPfADPLzPZ9BEnWP7Gj+1hKTKSJwdGZve5fQnDsbKvBkyB4BdMEmDSw7/",
        "+XRj1h2Up7wvyr4fxROyLH8vwSzGSjA4AYgr2ehcWJ1WjyJ0VMJAfhKacY1wheDEzbhAWN8y7YOA",
        "7qReNDngmdgtiFghcYU/oNdwrKhn4p7XNC4weqmfjVa9CPbhlWeXQNzp/uYgojkE8rFBCKUSDuRX",
        "RgH1Kf5WuSwBUqrKLAFqeJ0JIl8AXGM7OxGSfGytKZxYbgs/2+cC94mfaA0AHyt3AljgV6B3Ze1W",
        "lMxdShPvJAHLtvT0gYVLGSmUVCnSdngfMl5ZgM0tjoTEOdkQLEedoXHDNyyKEjdfGURakWI+jGEd",
        "qxDgtESduNscmJoFSRZmm6ANlUPdtNR2CTHFBPF8gdm9jTSutKh2djJMRWbyQoV0I7o9TxM99K4f",
        "PyxQSEYLwFJF8H+wCREUMQMCjQSUd93qKC1O1byww1Q7ud/eQTj/HqLhPtwiwBaiaoXDfqxveRFr",
        "p/k26bKgjr2l941i03Og4H6nGdjzGHPOQQE/6Au81ZjeRfbEcJoqETS93ftVg7Nu6wCMuMJV1h3C",
        "+nYuC7QdBJ9TnnaJZCHITAhsTYTypN8o4D1DmkUnUyLe3z/J9u3J3/naQa2ZHXCGJp3wIn9WTqsS",
        "pWgcX0Ku2qkevA2+1j6fSVrDYA/TkPu8SpZB2/FB7k/zbZSJaoUH+Op1OvFs8YHgOJ9Y0dlGTQa/",
        "46pwmtoqTN+ixSNwlASmHCUEe593r6XrQwRHJjLORLsSSB8zsQBj/C++cPQMrDXi/1YbBOypZ3ZO",
        "LebKezLJrdbXqHuvJadEbZdUiyDQ1XrSbLjDkreTek/Xzk//O1kjz+kPgpJbhB87rel74rKDrwUB",
        "TAgLP/z7ZphBURxkhmifUb6KCiO4oDTggNYuAL8z9MGEXPjmMnA2rdS3\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
