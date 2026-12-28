import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"OARF",
            "kVLC0jTgw7GaQ9FaPg==\",\"nonce\":\"dxgaIpLDrOmDo16u\",\"authTag\":\"BvAaT9Jm3SJCm0EV",
            "17C7Kw==\",\"ciphertext\":\"DlvUmbLeHVK9qjWx6ktKcFhnTmGefwTriWTQViu7QjIX6GJC0DVq",
            "wFvHlOI1HrDiwrHXhIlHScmGlVk8bjHwRnoEjdklBQy60hv8oRmgRsfuZgP2Gx/4tsQQNEddXxGi",
            "PjowlfSgxprey29cLsFQmROItXwBYv3Nx4N7LiWB2lPxvmkSwOKaO1JTuqwKOf04QzoG2JVPr2SO",
            "7MTll4O3hVF2pi1vLkkqd4MSXN8VdUT2r5BPZT7HyjHodG1iHihKJgY645HJe9wGqvtFIn8GOtRT",
            "nguV9sE7sT+rc5lJNAWKdzjNQoWrUaApn3KRhqMN3+42/vEdAb6Ls+wiAX3GZZdCCpZc2I3OnR2A",
            "5e5cMUyRpxR73oyRWvBx4JnrThI1na7dej/L2OCsLWHd4xCHOZnnDJ1hJwrLeD7neL8dIcx4h6gl",
            "6GmToFbKwMVTu7c7rPpsl0v7MSaMk5jladvS4tPGHMgiShyZIk1IcLUQTQT6U3fGc8sopcP1U5KG",
            "czNfLfmuFNhlYK91NRu9EBPiSQpC/w+gS1Ckfi8UIXEm1h/GIl8y5YPPixE+dc7LrLzDUK4LgIRF",
            "ZAVeJoMdOlPtE6MRu8tR6UBBt9za/IP3c0jCnEGFwoBEDAKRJ6OMZSk1lwgfLGmxHZAWHsE62QPZ",
            "mpn2gHXqSP2YmSTKVXAnQOQcWCYYgKJ3Ii9hZImT/4fC0bAIMtF4sseU2aHyRHGod7YGYseyY4rT",
            "CrOnJ4HMfBZyTq5FVogUImxvpmSHM9sqRyqyJ8D1EFCcSULx8K+nmBk9EHGfiGt2/s+PylgBPnrK",
            "4cVmykBEqLn2fsGKfnCcKoMeF3kuq6kOYz5h7kTuEtYnsxk7Ji0b2SyVU8lyU2cCH0kuZl6/layn",
            "sSuH3quoUmWbmMW8gKPDRkJqBLMP6ex8IbQ4t1LWJG44x8ZavMA138csMP6neGFpz0zc6iz7+nxt",
            "PYc2piUVWXmUNl4JcsEhWqOaHpi2EObB+KDbNChZ7kpDPr/6DLFd8MXmnWuFPp2BQU5qEOJ9P9t3",
            "PZh8G912EdxQHZlpoI1Rwt+ngSkWMV7JAbBZIxpJONmXCDYMFF/WK9aPASHeI8bV0/MGlTGL6HGh",
            "1S/pqtYnonENnvBqJ1Q63bWFa3lVI68ZLVdFTM9wkMDWZoCNXASwYLrL+swroVcHFBpaKWYW1THy",
            "d14eFdF59bgardmKJ3OJ7becChBNzdrbXo+BMEwZQpSAZm0QZJhHu004QmT6kBQTdCy9khksNEAf",
            "336X1izKx/3d0OB2ppRaYGhZxc29zVtkVEyJgM9AWkSqGZpaQbYCx2RKXegQCsAsAkIFigS9J/wY",
            "knIhX1Rj4c1tUkBuI4xtvfSmjDkieT15AYzPS2tsvVRHBAG9BABtQ+sGKnJqBOX8DM6tUlgCjD2W",
            "RtsbLxRAgrSGkVMbarFzxKfcJ3kescmfTlmFVIH/oU6sgjd2R29HcndS01Y5u8SbmgCQurb81jdR",
            "7ZlodPllZmhqVW4MOp5Dmb79cFakltJvR2YACwTs9XxWrE7JTbd8tHdiPzk17u9ptYtCFC2GGbRa",
            "JYY97NIzl4zz0t/ILdw6cQ/WPrXShC+RXWa3EVob9ZPJ+0L0Zg+7ChyQs8Rbmn60tGyabo8CKIgQ",
            "dKlE4l5Rr37zJ2grtUALoeetpK6bC2FMcb5MsR2SL6+S3pf1KhY0WoMBRPJi9R0hw2GDi82AXx/I",
            "JYeKSRjtsf6PZ0wgG/jb3wG2gcIBKeVArYCnRx9K96/cg9Lx9aBJGvmE7Rzf7oq/N1IKjodxI+o4",
            "o7m9JOzxdjyRjn+AGrlnH/0mvHP872CLwY6sNKiUbFX8bXkvFDiIANS58cDIyk4QWJl63JE0TXVR",
            "Hv7oXHkx4y5RLks4W/B7Bi1mycGt12YAvdGCdQfAKoJAR+kK1RvI2EkUtSzQXwoZnFznq6KHIWUi",
            "YayUvgdv0ozzNCV0DFvgqcTzgUarW822vy2GI1fPwgWqV7B8Hg2yQlvzYdm6KpPlvWbiNvsIAPsM",
            "5IKCDbuYbuAX246KSoAORTziJ3mKgMYL80GAIsks9NhehmE/JFRQex628w5YZMMZRn71R87EldFG",
            "kV1eiwQB4YOpRp64OJpDgMCH5+87OcrQ0lXAG3PS4AgbEHgX1Dtz9f9OJfqQLlIGr/oVJGo2ZYta",
            "RxO1g3EflQFiDjBqc1bM\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
