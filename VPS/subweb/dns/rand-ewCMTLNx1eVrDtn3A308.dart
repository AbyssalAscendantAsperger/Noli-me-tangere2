import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"4tr0",
    "s2DSWZRHX0pfDDYUpw==\",\"nonce\":\"Bw6YRXWpuUf/kUFw\",\"authTag\":\"yGmgjovjxPpMCijv",
    "TpP0DQ==\",\"ciphertext\":\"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\"}"
  ];
  stdout.writeln(chunks.join());
}
