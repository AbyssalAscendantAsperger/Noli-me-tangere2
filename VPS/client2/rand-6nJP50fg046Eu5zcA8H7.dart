import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"MvH4",
    "wlNvwsdpBfQwTVuh6Q==\",\"nonce\":\"7+cGwLR/GprFUr5O\",\"authTag\":\"v6YbflV7Pd3y6xQD",
    "7Pobwg==\",\"ciphertext\":\"8izxMj38k9+jrDMEmFjQJLhRo1+y3gRpVqhM2lv/gwa8v0K6DoTh",
    "wSZy/W9Rczhton7e9Wtd4e5xb8JBp3791XUlPT6+hzkdU6P08UcZMNvwi3rTgT7CjhHF9LJxRdyL",
    "wgWN6PUR2bajSvD6VZjsa0MKUGl137e8MlpNcJvmYyGaFD1h2uVvhB9PoN82VA49nSD2iq3kFH5j",
    "9GJ04xNaugHJXgCAgH8f64IstQCyUB7+hBoKuq4vll9vR7spVAwQmwhemcxAzIWYmtDbT8O7CXgr",
    "cOg1vQMmJim7V2uUw69dn2zI5srs7jbMJ3ZkYVr85rN5o66xXZv+KYQLJboleh4mWle5eq+3Rhdn",
    "TBByua43wl2PXS9Is9w9DKJiQBEIZ47CrxmFxljCLBBW7rIA71IAZHO7t7nDUgrdApZQSdU0IUxh",
    "rbN9/3eI/DnduxVmwqtTvUOC0QkkagdEElUrUHW8ydb3zi+70XeLRPMwvz5MPngRMiwESV67IVGI",
    "dB+PytFlfXjVQIlEoQETeq4qLy3q6E8Og9nspA/iQLhdPJsJN+421rR0YQC/24ZB7MNhOmDqYL48",
    "3SBAcszjqGUzF1LgVj09S1cRvuTD3KNds9HkCGBIKJ1NE2422+QyGszsHpQl9M9ZzUnnZksoHIYt",
    "ng//9AQinI6APFlGmQJIXmuzLuqRrg08gV4DXJFtIbC/OLLifOf45iNqzcF9XJLkCDM4Eqp1ws2W",
    "GKeLuJjHg2d/fFTzPbHcwCDEb4Ut4zbuXb0QBK8R2f6jCN2idsdfrImBJZCTg6StuMODbjVguFs7",
    "VaKkLataaXYvx8q2Bwcc9ao6hYXrWBM8eKaq6XPv4u0PLR59SiuAM2xNYxW/mFFiYkSzrxhG6m96",
    "OppACH2OcASMlt3t7mbpspv2NfArm6EzWOqctLQKY5RwYlUxkSJFU2rDVqGnb1KonZkXHM/i/xZB",
    "9csJEoHfDv5BLM2j9QhfhyYZC9uqURnTA6ZJx+mqgZa3dEDV6oSUNeODiDj7ann8zIFZTGDyUTRG",
    "zOsT4jfQH5s9XFOYM4GgXmWkYr8W2rqQ2cW+n2bHVStpUDlSvMmDpwsuT19WB2IWemXmjUfXvG6S",
    "Fk6I8eJljq9TVMjDIK5Ksy13r8pJpZ263oNp+vSMeYHht0BL8NSh+eJl0HLdwUtrL93tSVS7kgDs",
    "WhmpHQvRNeMkZ1oygpzPPFcalItV1omGXO3JRPEyWWf9YlnhxcKi9u+TDtQd1souSHQgdNbMYkoy",
    "sK21N9GHcNpvWEIXdEEJ1i8tHqPLSmmnwoxAuGkMBzu6pRQBMYANxsN4T8W6T2zi2mpDdxvk/P3e",
    "hLlL96WC0esiSCSyLwclt+l/02p2j8OnLsTem1Aj//V+jduAtuOjhb3Ux1W/jcE44Rdiynjbc24e",
    "Zc8+VQ/QJoeIbYzbJzRpDz3IO7aZCIlltjJkGOdeT/HDzdifvgo9p5SIOcdPZm7nwMDwtLmGXN9F",
    "pYEfIQrx6gNqNz65uGRPfzNY7qbzwOQXP1RJvPIUzAk1U58K76WNgtjw4CvG88FImtDtPw9SWQzG",
    "RcoxbEFqa6DPG7HyVnEjiHWOXkwkXmefJU3sZLZe8VM7SbhKpBmo9aGqg6n48Nu5yEkiFVlUlS5p",
    "znKbWN5kepWFsVo7XAsUYCv7FCGKZMNvlA7cjGaGDDfFYsryh0zeU4pjJMf9qwLe5MiL5fgBHvjF",
    "sXm+ybwtVmOmPYhnap7AFw==\"}"
  ];
  stdout.writeln(chunks.join());
}
