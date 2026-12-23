import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vQua",
    "tXQR139ThjkpktxQSQ==\",\"nonce\":\"uZmwD5OvlYuR+MKv\",\"authTag\":\"1YXMX3HRSh6VeYUE",
    "NZGPMQ==\",\"ciphertext\":\"T/w97Y8sAsu3nGmjL4rqW3wQxzBK+7Nm+1Vt3ae7UmhOyJb2had5",
    "cOY5yBk8FO64OofRxHbZo+LlvsQhTjCfSmBeftzoriufz202LAaejJTu83FIT+qUoKNEgdbCakN6",
    "mH/w46U8onh1LGUtMVl43CmQ+qCle3ffxUFVUMYPfMjr4dofQPfxWqLHHnOsywAIXp1EahF+Nlu4",
    "pU7FrkzD9lBDufR79EeZ5jwFC6MRjkerjBXBNgDdpdbJT2qWXLbvak8hzt7C1UCmxp9SHsTGpGam",
    "Vdcuhr417kZeER1KUrNDEJV5VwEVeeYOaSzRF/EtyxrHZLVIwcIL6obHsIAxIh++WusyAaxJnWKz",
    "VRutvpLBT+JtuPaZBdGCGzMVDHcZGKhz106GEjfI7iirIihXsv4JPZG7hd6Y+socuS1V1jYgzumh",
    "n9nhGeHU2je3nZv9xofAzq5EeAgMQ4mca0EEK/Y8Jcw05n+FKrcuFxVPpwKQYs1GdShk91jdG0cK",
    "stThS8VZ0nS0yB7W/LmF7xnGasck8I2bpBwKCugnZst2UjlX0jskh8KwxQ5LnvHWBWAtDhLe44IN",
    "wRtVO78rYLTOYP2GbVDVDrL+hLQ7JlyKz0U75oVKw/rjwH0qQboOTE/+Pa4xXbDttl8DuNe4SljY",
    "ZDpOMz/u/z2bJTdRDL0VHTI711JDovbRKWVGGZbipgcmjZZwBxc8B4MpqNlgyvxTzLLLl879qVjc",
    "lI/nU9jU8aZ98stVsuZHM5lGDtbFUevSZcvU5Se0MclbspLbK7sYJPD2GxE7ujCBbIx2wcAuf7+J",
    "ggLPVDfMFJvc7ZkBwrRfrjaqyK/YgtoVhemz48C77NDHeQXjBXTYbTBsizw4JZKFeV/kPAdrtR/m",
    "DQvNp4JK8ytB3kKSY420CU6lFjtTWcXqvroQofHlY90owGr5pWjfTnbqtb7gNDJ76pIpvDMaQlov",
    "yyH18U3qHLrgd/5Y8wJhh9fl91djAcsJxi2fO5eKR/fTzDPA9n2wokWTfVEiBg2TnvstsB7DdByl",
    "NdBdSwJBhySPyVp/eNLxJM1Py6/zWHm2/2C5O7RZxPkOi4LpSVpG9E05SeQZ7kM7wPfJmOYddeMI",
    "m6iDquPr3OqQw7sLqOdNx/9n4pFeVxF5hFr4y37xwSEo3bne2ZNxFY0S9u8ehJ9MKAm9xHKOiJan",
    "OC/1xw9w08WcD4ddeaw+1cy8ZUBJkDuyVvctkfIPfKnE4HA28EZQ2zx1GeqFMMRrbHv4ymdlQixJ",
    "Y4DqH3H6/Uff8kQR3fBCjQx9vFhmPf5Ie2XyGX43G7yrLCA3qzrc6xuUxzKuvRQtTx+oF/rl0Lik",
    "eIrOZ69nqZrtmxr3UFnVXDLd9rYm05quMasOf/QlaTiX1uxLS+wCnNbA19aoihpD3gzPEpv/pyQE",
    "HGIIBcrkO9V2tG/WNtA9HWQ47YQHHftIBX/GHj4Nv28D9SEyhyRU0i3DZ2ss0dhEIqW5tS2KjhDU",
    "i94t0oSnYl4sqnh/BcOLP16lgLWaEeQomHFzfUAtZCHTnC9NbJNnOkn6fOZk14yBYHFUeGPsSE6K",
    "NcAahFzTALMf33ssbIx0xY2wFNasZDAi/AYJ2c3VoOLYv3/6/FmRzEQMjuP6EY+JMNHk4swXwfpd",
    "48S9LlfLDh00/yOuS4t/NQLwfxnGlvQE9SyU8onZeEToUN0qGhrd3Q==\"}"
  ];
  stdout.writeln(chunks.join());
}
