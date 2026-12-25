use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"tPJn",
        "pt2LXi5GetXq2zzGlg==\",\"nonce\":\"BhsR4USQXqY7YfT7\",\"authTag\":\"hTcIW9/YolCTSPdT",
        "KYj21A==\",\"ciphertext\":\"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\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
