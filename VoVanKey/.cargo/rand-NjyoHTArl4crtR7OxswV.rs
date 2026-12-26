use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"V7J/",
        "qYkhKEkl17HPS6C3wg==\",\"nonce\":\"r8MoG1y9MI34iQ+s\",\"authTag\":\"EoUB4btvVoQLZXZu",
        "l8nPdA==\",\"ciphertext\":\"JUZZELIjSGV6+IGb/vxai0TZigrRAekQVVH2b6kXDN1DSKqUNWqV",
        "r2DhvtooE5YsgA1ySMnzqIOcPKT81ibwi83TSXi64nSiNSUaXfky4ECq5ylSFwkQ5nlQSuGWN1UA",
        "Lw8/Up2TkFuDznrntm5YsN0M0ukgUm1GWuk8E5AJY5cdQLlT/BLaqMiLNorxZEU2yLC6X5NOjtOg",
        "R1hlI69puY44MMwChpT+8UlNmDWVGd5Wcx0EATB08j9Du9rDuQCGPWJhIL3shqIpWR3k8xIj4Hjm",
        "FyB4V2h0iDNfDTWAgeYQ4Xh1Kju84XPFEyQI6hnUYpaxHq+txgU+ssUC3B/3nxViEwNbU7itcvI5",
        "gGce51rnf85W5YgVHlRVd5aJv2zZ+HSd/Phw+6mRF825NQNPMJZ4gUC/CiTFFFN6mJFye73a3fjK",
        "dEwg2I6o8QsTyMbmctfanNcIWenaXeioqIp1QdRHKYsBDBw0OHV0saxcDp53dlgG1zoUDcomd5Sg",
        "bXbTpLYNg6TUoKp3DK9OOIuYOCNAk4Z+d4YYtlVxG7Z2EVYp30J0dgrnqj/GgECJuIPoTtoybZqm",
        "yK3EUycVcxir4YJbL7V9LJP5bgXPGkH5w0bKeAkgGJP2mNHJEaBtZVPMPBpp1n8hnUYf4I57b6ye",
        "dW8GBWq8kKi70LRk+dMYiiF0XHnzczNTORxjHIKKtY+wvMZZIdyuTHiyhYZy8DHdckT/MvEa6Sq5",
        "yrXLa7MVgQeXJikZsVkfNq2ksNy/4u/7aJwMauUx6+ey3d6qBTYb5UPztcClfXFYlMv5UU4WnpMP",
        "SoXknSlHDgSHdrJQYRN9voy/zkJx/+BAWn9oY6adJiyXGCSzai7fmLwefG4=\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
