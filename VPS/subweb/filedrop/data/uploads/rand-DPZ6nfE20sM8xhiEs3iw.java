import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"dw1m",
            "+cMvOqHn3mRiujLyPA==\",\"nonce\":\"dgTrev7CQjhofs6q\",\"authTag\":\"IwYjbftynznAN3s0",
            "7NhTNQ==\",\"ciphertext\":\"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\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
