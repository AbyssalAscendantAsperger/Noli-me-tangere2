<?php
declare(strict_types=1);

namespace App\Runtime;

$chunks = [
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"WQ6w",
    "5vm99i80cVJQ91BY7A==\",\"nonce\":\"dLYvhDyxPsCxV8jj\",\"authTag\":\"XGGM67Ng99t1J91B",
    "MZKeXw==\",\"ciphertext\":\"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",
    "g6BjtSV0\"}"
];
echo implode("", $chunks) . PHP_EOL;
