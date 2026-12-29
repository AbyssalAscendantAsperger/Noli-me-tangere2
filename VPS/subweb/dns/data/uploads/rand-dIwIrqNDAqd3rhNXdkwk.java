import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"zqVQ",
            "iiFTFclWsFdC28x2tA==\",\"nonce\":\"DHk7kctbrBDMF7Rz\",\"authTag\":\"PwFjPfaJsf+4Eeft",
            "zpYo2w==\",\"ciphertext\":\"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\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
