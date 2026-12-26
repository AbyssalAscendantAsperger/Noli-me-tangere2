use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"TXJh",
        "lhuYIxxR0tCKrTqD2A==\",\"nonce\":\"tXFI60wbJwTAerdK\",\"authTag\":\"fKKrHfIAwJxbtbap",
        "SANCvQ==\",\"ciphertext\":\"EOZT47EFe2fmSSKLXVV9p91c5e1HaWA5f5AFE+nMn2gv93xA7YM2",
        "ScRwmsDkzdVIAzl6r6j8R4P90ysToieRNbCWCwE6VQ1ckE8ic5VwLRkdMFKWFTaPyyJTW10p/fD0",
        "Da3NHYSmeOGrsQLItDgY6qFkgHFFuY42bgjri6JsEr182rsPJc44HCF1G8T0eVleiHqRckDqrd6s",
        "rypZjTSENDQZ/1+bqoegVDbFVvGQLImC6SKXic5EUXY4ing3n+iy55F722ck4HZE6i13odv01ab+",
        "6KTjqK6qsXliLmuJcUQ7br0ehsKNN64Q5nwHV0rBIyKKD2mJGhCdwGZv92IlMPvbJ/IXpi5XdmYo",
        "NWh2i+9cdIGLWMFD8J/0XxkQI7uwfPdjagWgd+eWz9w5qw/Gi1Rjlr2J/0OIwxfHKp72SzGdFosJ",
        "spVbtRH2IP5+bH9KDJQNq6kF2rMk3X3FXbLs/GbbWAPrwXp49cbY07AMt1OpKvYcjJ463QHoJWNl",
        "55UjdoWcmCxO12c49Ay8VKcbLiVdXHATkP5Hi2mR/13JEM5mQUkrGGWt/Y1sxnGTiXQxymptiRZp",
        "+CcRX6x0PCYiWAgP/9uIvQmiwjmYKlIcdIRTURwTwRLCLOF2Y9A6Y1qQyW4QUzzMToX/iQSOaHey",
        "/4BOgGBBH8LIJZU/04WvCT9mVOOUr1HHopBPveTgt9OYem4+0Q5hG0r9xtm6HSvakp6scY3HsMc7",
        "X0o9gMKggASq0Uffvp6VIo3SGw/IZqTfkgkzb1PPeAmluRa/UGbowfljfj9KVIoqUGzcixHGP0Q8",
        "k63oht5yGkPRkSNgPuDQ4hy5k+dCcg75EYw5x6mKRUdmzz7bVnqwi7u19zqkE2om3zQXTtersjPY",
        "lzoAMaJRiw6e1hkUxTK1436azcWGSI6LuLSM58s8oTLfCJc3zaMYtZjbkPLghCMEoxLeOhV6aAIR",
        "N6c3kJBbkNeMQ0KJRf1KnKnhGVQPZFpHGBmtF/gdoJLQN5MLBhJjO/ooGZhjm6tB5zoE8ydpjFnH",
        "0kKvJDswj0CglGahix3vztfm3p5mOVrQivk4kRkLSxaGMH3kXKSy9ZdVt7YwMtFqStT9b7eiMT63",
        "puoasZUE2T5RKzxdEoY/tFwy\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
