use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"49/i",
        "E3wErHQ42Q0beFQZtA==\",\"nonce\":\"ZAJrMDDoy75DZrYL\",\"authTag\":\"uUGSZWr61ZE2mY+M",
        "lJvuLw==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
