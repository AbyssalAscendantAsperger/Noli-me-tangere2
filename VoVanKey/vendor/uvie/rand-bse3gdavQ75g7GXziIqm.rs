use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"hXtC",
        "A0nvOsoHqv6UiGAsjQ==\",\"nonce\":\"ubtPd3Qg7Z/IhGmR\",\"authTag\":\"nrwz9G29YHZnNafh",
        "kD4ufg==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
