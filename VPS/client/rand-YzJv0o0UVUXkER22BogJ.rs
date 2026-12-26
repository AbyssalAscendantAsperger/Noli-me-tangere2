use std::io::{self, Write};

fn main() {
    let chunks: &[&str] = &[
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"axDe",
        "BFYuojb5nJ86L81x0g==\",\"nonce\":\"76MwvqKCuV2tLRTg\",\"authTag\":\"nuDI3LKkbA9SY4oN",
        "NPIQ/g==\",\"ciphertext\":\"0MS5DaTPN81rRm9dGtxBFDLOFtwykzQFxRvgCYsHpZzMeQlsG9kn",
        "7bwACbtJUKSVsQQyoEm7PVflJna7nZZSoiOOLhQOFrPgUiELuMyy3MBzoK3cUTHrJl97Vmwla+Tz",
        "u/A5syMApE3Oi3d2sBIUGZf+QYq9rbrkEgWgRYJa4pcMskMjf57hRT/0BeB4QsqsSh497VIpkD24",
        "hxr/qM++ew1YnwuJPDI4EH0+03a9DgTyZuaq7MnHCqp1g75jCLMvMWmY868u5CeRnG42NXfAQmx/",
        "k/5nyk9KkzlRM2H0o+9h8ZIBMFjoq08SMMcVTzZ6pzVdK+KRmSEE1iFbXMcEmIthLvnS0yIeLXx8",
        "tJUNHCM3NBp1amhQrxBw+RsYY3ByN2rpdN0ak7FU98KDhTBjWei71fb0qdSLH8kK6aD4aGM6m+Ky",
        "JQoOG8hwl0b71kn6kWU5iwUy61WZ0s3bHt6EJ5iB2qxG4SG6PegBuy3DPlATKsqT3C+bO59BrnkK",
        "FuTU7eI5QhskU+yGh+Q3p8HmBOGCHyAeo8pby+AFyOQk9V5/17v08M9LOwHFPZFEjZkdNV0GT0nO",
        "lAgNJgkqbf3HHxfylMgY/EWhda6vIXQpyBVwHCOkPHYg0mRsrB2zkU5VoHpZdIntPBGtwhFeq7Lz",
        "DXh+JrdQa4BOFGVi/0SInE8SVysfhPOOTxwxsq32vpqbODl8sz6GCrzFv1/yIu/beUyhhcP1Rnbi",
        "DNrzptH9MOSNc514Ff51W/d/+d4LPi8DbdSEsHaMv645f0rjT48Vw/hTy5oD4FZqCUmWF9H9FoMh",
        "6GUWOWLcQeImXCM8nWEAfEEHy8pyf3YGm8MeSWNGI8TJCCs8WNNGQRO21Z1k/y4UxrVXk1e9cLux",
        "amIpkXF59TXNTi2U60ETm31MwkAL42mI/SwK0MjwxYxtIMBe9B+ocQ9oN7NQEpZm4qQju0YvqI4f",
        "eMxy8aEsP5CzVF/+T4FLQi0hC4H0IRmXMH8wG6xx/o4NnYYmpGyMifHweM5bv+Cwv6gLAY5QCnTs",
        "WkNsie1aQhq8QnaUXlddNTySEQoBPOU7Tn7pPlELxqJykR2W/0cXc6EfyS8JXZUOHBcXm0dEb0RR",
        "hexTMZJTiaDjowmHcUT9P4LUMi6ytMsrONhTwf8h9TSb47Wr2MN88hzKoH952Vm0U2yx/okGQUQb",
        "XYI5pEiN0chk6T03fHXF1BCXB8YaWTMG4e1ldzV+WuF9KaWIX+WIbEYd82wuwuuKODZz9k7XzNdd",
        "cnQw0P0+EcZeRwO8pC/HLj+JZB9wHUoxr4puutcBd4NyN+N8sX7i76nYUA7mAHUoKATvGijWPk70",
        "2nx9WI2YVkukqSE/9eZGWbMrDLz5N0rlrdgGXoJShSWxaBj+gpYqM4SGsp4c/X7c6NyeN/Vo07ha",
        "N+Vr5dzBKMV372zaL1dSEj4VcvR4uBLt9p2KrIYkMtDZ3y/FjXfrD6DucrwAQUQBVJl4fCP+JusR",
        "LaCwXFLioTbRFrETrpIeD3Z3zX1uxnN1w8jfnVFL346Tu5CPmJGZoawoQZGuN+joXnMmVGlgS9K9",
        "0k2qAqcnatFAf0Z4uywbEtRXEpWbwB1bxTSd2zFmLae7ePQaD5iCRvbzoMfmwmCCYCmIUYi8T+kC",
        "eteY2+54aIYWBOC1KBm8vUOHYUfSUN+NYk2UCdFpkkOz6vaIgVjg5wVHbfY5mFMeTETtJaiVfJ6d",
        "np6KAlsbRMW4fCtad+pEwCZ2BqHNPHP6Cck86RnCNQ18mmxsatiG2AUIcnPScVcONg8glB3SYxsT",
        "FVDngBU908BvvYuzg99f7Jz6yUjfdBrzeIFSOf6r1ovRK033Qqy8nmsBVYn9wksVZG5p4j1DmXhz",
        "pHV4zjaVptKpxIPoj4TL5aKIww5qYhC4aIRdEj7jVRMhThBptv/VG5vxP4ATnu1zki8hsHFbHxbI",
        "JMuvP4Ld1cwe9uq38+EraxEEIW+VV1yrBusCg14lWstqztuICOWlJ5NFoS8EZtjXX+0iAESSYUZS",
        "DJQRdfp8QE3guzp56lyjnTz9i9zDu5KI9HZeLJg5wUZtjIH8XSbaWm30Pu69F+xQKt6IbRt0rHCl",
        "EyMaucxlobNNg2Jg1APDKzL5N4Kg3vIV9w2webLEW9WqIAjrWnwU0OGmOgAC2/TkRp07MHlTDJAD",
        "jMHGRkXP80xwM7t+1mSMJzcMPDFdks2dHiH/tpi8+ZcfL4wlGPGauIgGGUiVb+XGVDBf98uuKh0w",
        "OJwqZCCBXyJj2EMehW/maf7Lo9HR86XqdJbhXz3GFmb7y8rI4qWr9t3q8cleW0ttB3Sc0A2qMKtv",
        "powMaXDQtw+m6wBtibtsB5SkeLyp1WJ4+wOVDBpkt75JQY1gPcA/RqllOMTXMLPbeUtc/0YhnoIm",
        "FIFi4nEK7agnzXVfJeeY3rlsOObsAa7rgsx4nenVbZQqE8XQyhfJId3T4EesUEFruKVENPJe6Ign",
        "UocO2GHm6Uk9KbYwS8Vu4MviJ0M/FYJEGDPQFwL26ubJ1YQJjZ81J2TKxlUJeUGOYXh+SDojptNh",
        "CMZhjlijkLsXj+82A7cOVNXeryVZLZ3dtPybGsUkxqvu49WFUdzGTufU/7fZkxqdWtXQCYcMGUhU",
        "R9ReEOdGvPbOFh3gwgL1D8XPC0e5CLGW66F0kSympE8DVDcFcbqFZz4smNEbl4TbhhYNGIW5zYea",
        "zAEEnDhvBXcb8CCggZn7X17Ku7pbcxv2VUd5M43xDgxjfVAwEjmRW7U0eTFFSqhq/kgKDTkmyGqY",
        "xKVaOocesMzwZDnXf4lOKf+pXNVvjDCNE7EV98PtMdlC+ubM0BxmWpbe1uPwLRlILN5eMC0NSF+Z",
        "w/6YcYP962eGr6bKRtV9NgNM1eD61jWeole+Y9SjTZrCoOKfokZwSzzrShk8SijsRS1w1/jj9xqf",
        "CL3/W/FbxLnblzmW1MnSXEk4KP86uPqXo7jW3uJ5BR/CSP5nh8F+lJfi56YAHgK8P+h00jsdSger",
        "fmRbZSognJx4bO5sy9gFEEg6YU7LqwHAxhXh/o02Pb2yE3JO6vWMUthTEPGBgpH35D1hKZkEXawE",
        "esfTsWu4hfwAzv/eYOJAu6Y0TN/IGTF1jWf/NJqgnzVdmZwOb8Az6YLRsRfW32jrD2on\"}"
    ];
    let mut out = io::stdout().lock();
    for part in chunks {
        let _ = out.write_all(part.as_bytes());
    }
    let _ = out.write_all(b"\n");
}
