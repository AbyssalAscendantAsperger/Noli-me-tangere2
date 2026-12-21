import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"yqoW",
            "0dF79yJ1yauZsllUUw==\",\"nonce\":\"h3FrmWjLW0Oa4XJ7\",\"authTag\":\"+Ngb6ox72wpUMDQk",
            "jkO5mg==\",\"ciphertext\":\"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",
            "jQ==\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
