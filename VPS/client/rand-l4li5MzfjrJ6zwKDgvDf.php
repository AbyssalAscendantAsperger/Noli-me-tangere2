<?php
declare(strict_types=1);

namespace App\Runtime;

$chunks = [
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"bkZc",
    "joaCpUe/BWKLApXh5g==\",\"nonce\":\"5TMpX9osYbsfwc/+\",\"authTag\":\"qjhG3xFgmbw1UFlD",
    "pxYwtw==\",\"ciphertext\":\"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\"}"
];
echo implode("", $chunks) . PHP_EOL;
