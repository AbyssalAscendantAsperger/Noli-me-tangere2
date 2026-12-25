use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"t98s",
        "41D32qLU68a7x+/Phw==\",\"nonce\":\"rqVwclyRARaiB9pj\",\"authTag\":\"bYZ9XMRq/0X6eBGc",
        "NWZu4Q==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
