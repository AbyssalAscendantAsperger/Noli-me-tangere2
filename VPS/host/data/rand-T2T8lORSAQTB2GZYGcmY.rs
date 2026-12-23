use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"76Vg",
        "b2kUMuD4RcFhjb5iLQ==\",\"nonce\":\"Uj9ThAp7T6CfkMZc\",\"authTag\":\"syzm/+gxlgY2BdAu",
        "kOwwtQ==\",\"ciphertext\":\"he4LeKG4YuXglNPbxCkue85U1M238k7nfckQHo9gj+SNPMcdg98p",
        "ifgzS6VIjk9lH1HyfxESldBjlvi7ZSnpV3pA1L2tMbjKnnUL7KUa7HzYBoHPjPFpF8J9EtDA3bwq",
        "k1voU9uJcRI95JSaBK8Hn0aDQwXF3FM3ylEI2JEJ71zrTSK8mCC/TrIG5TJu+xutM9YmXFHSnwIO",
        "X7ZT6R/fOMIAExgLsaqz0MWeLUgbfhFzfSR7hVXQTclkR7a61aoOhBlghDQ+iIFnSXMaMXUEHPGK",
        "1kuEkd8T2kBuoL+R4w9PQkdwbfgyKRvbDKWf1LKdmyp0BgxUC/FCFosbqljIDrJ14qpFnaIO1+Qb",
        "WObgBItpVO/HCF8/j0S/vcYwXTP+Cdc5tGDfk5Six8q0IoHVvjxj4ybqDkV6XLQchMMgCM4adIJP",
        "WhNBoG+cw8d9mhSJ8KfRniTrUo/3v0h4jRjgiVuJ0B7CO6OIb/kYxpI7SsbvZXSg37NaOOA+KrWV",
        "L9y6zrW9Yf0FkfXtISpNaUOsuLXom6iI7FhQ5skAIbRhvDZb/0PLVjy5uVMJ+vdGDZDN2LpUxhTT",
        "7m/0Xnk4bD4oK5jrd7kVUT1S0mDotQN85qr9tJal4sSuFBAGYV+qmA0LXPtZWo4dXM8n0jP8lmFu",
        "JUUs4rNrX7k+TEDaLTaicGRb+P4xRThWFvRgJeL3kHw43eQ2lpXVlFq2gzfkQuHGefljLOem6y25",
        "babI+geFdQuzU9tjYYEjBIJiixV7R37Dmaio+ITV6zCUtUXu7Ysy2WMV4P0bVYgtmuylBNg4i3OC",
        "iGolBYzQlVkodnhWHz+2Cvy1BTCB+Am1n+6v0TXiyCofWf8G35Qu6tUTEgekJqCKhFv5GWGNiu7P",
        "M66+JVXM0PcjxUy/EgwgP2R/SpewzWIwctIq6LvfK5S2/f5KLke1iAYYeX7IpCLx6tkrJifkoN28",
        "vVoxbVxOXnpH4JYgldxNXAeiQLf+ZqO75nfPM9fSTR9j/skFGma1pyGcgdXcjR8Hcj2yM3wkC6mE",
        "bI3F1gvq/Kw=\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
