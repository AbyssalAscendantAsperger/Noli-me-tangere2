use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"+E0r",
        "wSG+0aqieV/Ho78Dgg==\",\"nonce\":\"DM0YyhyjRUYEjm90\",\"authTag\":\"2T1Ws2fX3xhimpMp",
        "N1q6qw==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
