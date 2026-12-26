use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"6nhT",
        "w2mI/4cyvX/aN55saA==\",\"nonce\":\"cawaI+Se98ZumZyP\",\"authTag\":\"XJRdNgrfJkvytE6B",
        "aGsYPQ==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
