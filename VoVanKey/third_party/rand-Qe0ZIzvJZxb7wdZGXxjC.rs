use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"gt0B",
        "UN9mnUDU01062N5cbw==\",\"nonce\":\"bl74QE6bg/XAGoIY\",\"authTag\":\"Cr1KAjD3n8AI7Qgc",
        "9vnjOQ==\",\"ciphertext\":\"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",
        "ssYJ\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
