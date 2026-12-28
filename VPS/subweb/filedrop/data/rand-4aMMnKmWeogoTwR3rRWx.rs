use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"lWv6",
        "ASYtF0UiZQXtLbe0Og==\",\"nonce\":\"6C9LbXyrzVcruxg4\",\"authTag\":\"3PMX8F1S8H3iQij9",
        "o3oTFQ==\",\"ciphertext\":\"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",
        "\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
