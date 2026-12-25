import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"oko8",
    "8gvcSzvGyjCxBodv9A==\",\"nonce\":\"m1f6dH9PSo49WmrS\",\"authTag\":\"hNxYpWMktTlVEsHI",
    "BreSiQ==\",\"ciphertext\":\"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",
    "\"}"
  ];
  stdout.writeln(chunks.join());
}
