use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"bWA8",
        "Rtu6MezWSjEo+fVKzw==\",\"nonce\":\"dLRT2foFo/Xz7Yem\",\"authTag\":\"L+bcpmoui8ZUtEZA",
        "XUipHA==\",\"ciphertext\":\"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",
        "WfSCEogaUz4ec1QxZGDI6uhjjs8birsP48ZUgg==\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
