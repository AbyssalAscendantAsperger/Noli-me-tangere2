use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Zk/N",
        "M4OLATo0jhJHz+NDtw==\",\"nonce\":\"ksPM0A+Id0OTgyas\",\"authTag\":\"YrqKcUDg76sREtUs",
        "u7eZ4A==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
