import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"cPJc",
    "cnkbn0rL5eu7LRdtmQ==\",\"nonce\":\"4P+c7azSI8nJ7bbT\",\"authTag\":\"I7cFYeBq574hxTOc",
    "gw2W0g==\",\"ciphertext\":\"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",
    "AMxy3LC87htVp/bXajqEYTp/Be7d\"}"
  ];
  stdout.writeln(chunks.join());
}
