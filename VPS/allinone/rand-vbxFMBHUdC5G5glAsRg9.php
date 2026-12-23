<?php
declare(strict_types=1);

namespace App\Runtime;

$chunks = [
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Y7Xf",
    "8jn1g88QriTnxQHWdw==\",\"nonce\":\"1pSzW1XFoIQvHhKG\",\"authTag\":\"R0x/KIXS6l1/uh5i",
    "EWt4/A==\",\"ciphertext\":\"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",
    "Qe7Bp6xgl8RhhV2vyw==\"}"
];
echo implode("", $chunks) . PHP_EOL;
