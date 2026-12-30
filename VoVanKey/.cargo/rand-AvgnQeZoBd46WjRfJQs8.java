import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        String[] chunks = new String[] {
            "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
            "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"cKz8",
            "Qa6/77R9Ce59UWVrDw==\",\"nonce\":\"/YIVJxxzNdanb78G\",\"authTag\":\"IsF9V7fckTSz1PnF",
            "JIcDlQ==\",\"ciphertext\":\"D4MSVigSVY0QZ7pPZKpQ3nqMgexTLykOhILxnTyGWz+cfyCS7a+5",
            "r7tckqK7IHvESw4EvlQo+hmSmeXqVdy1/iOZaQAbA6BU94TquXTZ+kMbg1LVvKsjx3xqqLNYZyc4",
            "OMXnld2D1SUsb49kO0sJ/Hjbovcw29fHwphwwYxo2x9nwXll4PTCp3ifhn8H3+U/QCZ2ySMcN7hD",
            "RyT7cXSHT5iRjFMT8YDaxu4FvplcvtJwX6Fb7R7dhgDLpbnWUxPGxhskyEK5Z04DW1L4scTigvwL",
            "2FVPlictmF8FQ+Ir7wPs/PrVxIPOVZbz8XlCdX3TmO5QR02IVV5+iVRi20duxIumXCkz52OrJuh7",
            "zQEOdJqJhROz4m5qI5l+r5OE25qqLe+pZFzprtSBrvPXhOc362AMuSieJsRxku1+PJu1QsasAUM/",
            "YN0MeuKL5TNgdYR7YSby0jqM6+N/Tf9gJuw3XG4PuoIKcF441FLltsHxdPWTQBQVpIjBjCFLyBol",
            "y1IABYXt6AMFwOg1y3f7ya/2vMWntqnHYS+EjNwUuT4wEEmv93QkhQuL42FqrPl0YZYE8jZNbgUO",
            "19Yw+eiqW5+LAWcvgfkpUDAWq2rUNNZLEfh9GgAaIHjuFt2SYlMTQ8GJiXUkBFac44uwhG44ehcU",
            "PAPlfSPmH6YvZLv1zck7QkKpRzrlZSDvn7YMLGS8vUvub7I1Lj9Tnbw0fY+wpn8h9CXVx98HcEW6",
            "eelNvitpdQYhtprXK5rlIemL8INEfEp0Tcg9rTsfJbRLAcQ8oDPyHSO60QbHe3sHhAyHrrR4tzPC",
            "BGXo4Hs2qWcqYnw2nwCcAx2A07LXAeUGmqroGGp2V3ZlkKIquo/mDR34pEhOyWXaowK7BHzLDXzn",
            "Ar1zqLJb47u9MnMb/jzDu8Js2LGg36Ip0s+FAyEJ/SL0qCMtO68lnzXdv2eqZEyYjdm0M1V0Gjv/",
            "3w3T2x2+2xq6YOazqa1NC1TJkItbrc/3t2xFekD7IxoXE6m64JNfO641sOs7KG133CxeaUZr0H7y",
            "73BtSaSNw9AOAMdzQxI++7kkzcrOSHUCe7tScsp8pMv7+QHkSmhrKPlIxKZ95rflw04BlvJ7m3sk",
            "bcXfIeqrK9ryxOMuTVCU7lIwwSt5SjgSEnoKVig9oYrb5fvelE1JvYNA/tiDM8uJh2tlHZs6BB1F",
            "JIYejx7YVEUqZK7OEVn8smFwEg4qQcd8Dt5jRwqTVjaZdwAccQjSW3vB7gqWcVqYqE/RyiXYtoXm",
            "c5rXmCTzH9R43pccEfpFXPrMU4zM6ZCCX4vCG50KnleBlqu0o0sLCebkAnIsE67VZqYu\"}"
        };
        System.out.println(String.join("", chunks));
    }
}
