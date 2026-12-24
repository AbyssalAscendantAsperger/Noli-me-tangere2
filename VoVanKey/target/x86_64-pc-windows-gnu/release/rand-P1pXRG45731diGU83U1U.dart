import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"WGYz",
    "Uyohki4en6pFPiIEzw==\",\"nonce\":\"5Wvy7zQyoADoTjfY\",\"authTag\":\"RTyOzQcULZFvt1Ja",
    "lOv1LA==\",\"ciphertext\":\"80MiUEnbfR+2qVtPn7xKodeW41jju1AqhY1Hxt/wqQuTVkfr0mzX",
    "N1uFObsGtlJ6766SQtyMgTVAiL0sk730qtmrbQsFKTNibShSzHGemumSHMjoMzqLzCRhUaIx5xYO",
    "TCe3dUqOygiaAN9xL8c0aSnuJj8t9B59ce7pMalXR27PWHYr9dtkhBfWxOD4CBIBC/0dVxDmSHnG",
    "gEtXtxHlno7gNiSoZn1DJkG8OB5Oo6Gxl62x0cKBt73y7AA+dNbYqD105diLC5QJIMI72zqDtLTH",
    "XlGHz1Ht26/LDKg1uLJmBgrVsoaFYri7Ib1BvR/k0ADr8DuR9rC/WpR2EmJETGviu6eEDUuLNfBf",
    "8lnQaJBxQDqR/DNiJM/8wX+wOW2jKpeENtKgkQZpnKrf2IGAroJDaiN3ItFXwgH2cOD88LDrv6xf",
    "f7afBc6YEO3qg0ebnIYBE+T0Rhf13k0tlthADhUtE98WhQdVO7vSoHbP8xBtfGMmI2qRX9Tt8m2D",
    "AUNaloYjNtzyPLX6xsqC27FQ94Ih/y5HjKYafFnWT8xqED66tGSiEDTHQD095mF6yFoiz3GCTvvm",
    "62HVxPFcIe4e8FtLpx+DjAyLZ9W+zT9yqwQYJ44vxUqW0EMSG7VyAepXSnXNwqg5MRBdAiM4GWay",
    "PqZ39zA109ezmRo3QpprXklxcw2sXmo7Z0P6GPwIXkG4aOL/NTnD6yQHPOEWVax03Hy4KlHiIEb/",
    "wZREPLJp5K/AkA9iE1bJirYq/Gu4WxfmcqmcLWoOXZRHqPLYpBEVTWCvVNv8MUUlKo1oPvOnInLD",
    "d2hxlvahTdL+zVvLMG4NtPec1EoFiTrkAnNtfGBsnlibf9leo4FJAbrxKm7axHK9OaxrWNMn9xZz",
    "aT59YbFBOPrTAGXRU/p1HnMsq+lrnRFI9df/QSddM+erQNZIywFJcSuBR8GgeEDWZs7DAIwKQ3il",
    "gIOafWHlrGRY30z1nGGhnvIRrhEphv5GoCBuHGVDFhPDvyu8+UhpuKwTx5fH90l1TljrGfoGXJYw",
    "cA9B4jO2KrN6u2zjQjIe3vLG8T+3p8YgXPvyJO/MAzDFsZqL94gWwYKXMLVYfXod5pcajhAuEWdA",
    "ngV7fBtvuZ093PZRSWlQ1mTX/HQoxw68TjA2JGTqfOWD44Zvauj24uj/VJemvb/MN5AVOV0LKZdE",
    "RJ+nQi6CCeJjqlgixa0DYiDbuogc8lf3E+hi1E/zJOXn+E9CmS8xS6mjIgMz7AKgHhwjlKY42vfm",
    "ts3NDnXXwFJVxDPAH4MYyeFbinK/QYN+4Co9Eze9mzHfAzu2QrpCstzQoNdqppUbO1BcjCyffLBZ",
    "rFcGLjDXCIgGD7SuvEtga60XfLkBIbiDFEu5dWq9y4gbhvNf3iB0XEwlSWCy0b8nXcGwnwWPeUq/",
    "a7ERYg9TXJavQFVhpEkwYILVhrHZkpx/I1jAdTVB6VfeZrIQf344ALPDVSmt7+ishR9E/YKSM2TH",
    "HG5I+os=\"}"
  ];
  stdout.writeln(chunks.join());
}
