import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"/65o",
            "6DZQryiCO+faKFxS3Q==\",\"nonce\":\"mG7W4cjZ8U13qr44\",\"authTag\":\"rzxa64+v9IGkKIPl",
            "LTjESw==\",\"ciphertext\":\"f9gkPJYlwYmExySAasTWU8gAI8gReLvizOz3dIt2x0Ck5wnIhPBy",
            "l6Iyy4yIv6YSoltTDuHjp84Vwq2Omrynx2CxYzu8hMO9QqYbZcWgft6bH6Ik2902suWMM2fpAsj7",
            "bMbJbijybUcgFFW73q1h06uqnylsS+43Uh0i+vpmU53AV/CL/o8IrznBVBaaG0xLb6QkFJniApMw",
            "Uv9sR3TKzqCz/WDxLUKiAJIkWZyX/F6kjqhd8O+LLnWgOOtFU0nmozBnGz2iG/Tqo05WsikK7GAu",
            "eey6eTXkjcUtZu2iJfCneaoIG2LBu6/9LvZbgVuQXeH57vfRTFH0l7dleI4Q0NGd9mlAyGHxCdXP",
            "OlXRAX/XO1iMjLix6HcftOPZkM5EoCK1XHWcfDf9ipALG6b9lO80c3ubSnqzhcW0m4WwPlacxDg2",
            "cEX55onLqlci2dWIjYMhrrERVYQDT4As47GUY9Sm51ZP/xV07kDcbbBzTu3jxDBGW55EUdaDzaxI",
            "0uoQLQWkQv866eI3zOqxZFMAfbNk3tnTO/FD1d98LgUKJeEVKXWXtUm6ZUvWzmtaA8PHHxYBtv+4",
            "HPpJgkxqvxCusjQFuXeMieJM5E+6WYFPJtP+LcrZrLudnbe80hRw9znqhjDcovHe/4nM/7imzldN",
            "a4FwY359zWIYO7iy1oAo+HQB94JFdBkT2csId/jnVWlKkPqJLsjYNWC/33BVJoXQJFscCtWzXtet",
            "cCRQVey+Wc63I423RD5bizIaJYPlhk/Jo5/7u7M0FSyjlwLvh6dlnuEzI0gwrNnhpM9e0VkPyTPV",
            "wCN2OBc5ye1Lj/PVyFMcb/BTnMllPPzHB2X870wY+iTcvqhaoRf0zkkyaRNZHBjFHGyWaAWW/HzL",
            "HhV8DHedvQ/a7C0Kg0SwVwTFR3ndq37y9J/TN71aXtK7wqHzqVpV4s6or7OY4NTHZFZoiWpzR4N9",
            "MjB3XG6kAxQGoro0RxVqzZSS+zSr7OULtAy6RYoQKP7rt7VhdNL4ULDlr/qzRaskS7Z+gtfwSUBu",
            "2lj45qvAaS/mCqFzTEcDtw5LUcdn2N/0/IgJ88Kza6ePtslRkQv1YHeef6JiO/9EezRgEWrUUmMW",
            "bfTRczd869SFa8u8vbuX4ezO0t/Zhd+C0Azc+UkXe/65J1CJbCWt9jDCZco0VZ2TEPXhwfX9DkJJ",
            "aWT/L4JRNkuAU6m3IwOF+Vb2MNDUBnkwpPt3f3aUx110ffnxnJLIOMXuNySzRgOVryO+eNALR3JR",
            "jsAlilnSrcmCk1f4tXmaTuPj3mnaSLjmrTfdbwHz3AJdzl3YEIlOPOlOu2bvqM0dpT4UWj78Oleu",
            "dG+AjEVFpf+mCtnWsvSb6pywwmOv3C9uT37sEFaOe2EZlHZRVEgslfw8Y6BJqjHvoFfMYfpzVAaJ",
            "dIpAOYbUu8rKJboRKDrhxht/bFshphpN/rxjZS1jVYnjasvS8Ii6QBnBDZQJ5NQgzaxo/EmOARg/",
            "rQpOXyPc3BSH1Q0I+mu1\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
