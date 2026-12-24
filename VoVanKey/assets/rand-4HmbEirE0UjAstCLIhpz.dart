import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"auoX",
    "IgF5qgzVWLhqfi+n5A==\",\"nonce\":\"92Jg/B+y5NgXEElH\",\"authTag\":\"JLd3AHII8bRNurPb",
    "0NHK0A==\",\"ciphertext\":\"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\"}"
  ];
  stdout.writeln(chunks.join());
}
