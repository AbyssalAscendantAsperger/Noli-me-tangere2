import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"0gTd",
            "JNCmi0bY+t8ANRaSWw==\",\"nonce\":\"o0cnt71ZPlqvwMoJ\",\"authTag\":\"jaT1GFz1e7aPgzsp",
            "BHgmVA==\",\"ciphertext\":\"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\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
