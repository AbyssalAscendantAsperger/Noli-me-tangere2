import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"P38F",
            "xFLRmhB7PqDmL/I4XA==\",\"nonce\":\"D17aZDi1UmJnZAto\",\"authTag\":\"acNqOIl1ORiuBepy",
            "pjPD8Q==\",\"ciphertext\":\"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\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
