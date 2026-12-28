use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"oPgG",
        "b9w0cl6vf/JweYVhuA==\",\"nonce\":\"AoycgQPq0Z779/HL\",\"authTag\":\"Deyw8fbzA3JSpxoG",
        "v191Qw==\",\"ciphertext\":\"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",
        "+Ljn1x4UvimOuxY=\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
