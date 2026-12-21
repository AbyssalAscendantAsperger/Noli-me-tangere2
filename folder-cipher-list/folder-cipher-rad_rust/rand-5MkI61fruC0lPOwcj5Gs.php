<?php
declare(strict_types=1);

namespace App\Runtime;

$chunks = [
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Klk1",
    "vHiYh+4fkBuHCi/XDg==\",\"nonce\":\"vS7Xj5YZnIn9mP0Q\",\"authTag\":\"FMxboTxLBqxrfRQU",
    "njkAqQ==\",\"ciphertext\":\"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\"}"
];
echo implode("", $chunks) . PHP_EOL;
