import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"eatV",
    "K7B90ji36QOfhL5bKQ==\",\"nonce\":\"AXcjPsAOBrWmC5cY\",\"authTag\":\"seQ7KGW7myGezEM2",
    "x5rY5w==\",\"ciphertext\":\"MGENHaE7LjUN3B0aVzPHppCo4t6LqmItoTL66bh+3akGElTPnhNe",
    "yUWb8ZUOCJY+SxCRbw9aAtlL3HHoVeQWFR6CWMmkinJIMszDyJsdMAYSDLuYxg396iTkLma5x6dO",
    "EGxG6LNMHKU2Kg84PeXgqfGpML7kz8RZm22dfV+myGHqRW2V7PTA/kjRe7hIdLt+vWx/HajPEhEN",
    "zRVrpkkOv/r+sEPIxBnAuGeZhKflqCPjdUQhEyqcZNoqm59veyPWte4RRcM9zbZmNh1sD+xtX5B8",
    "sEEUmBYGbGbxuCf9u61s46fKblueDU3gFWX9Bq7d9JE1tuguuERoR/JJQ0naCTZro1nYVPrb3uIx",
    "xKyVPZWDhYVAePLmpMHuBifW80s8Y3aqMGslES89ycHudfd20Y3AwJ9TwmlRTWi9erJextg4Lgmh",
    "wvm+SAiP1oWPAyz1L3IQYZAJWdvpGyWQcHgQMDDoh2fuSBp2CLH+M85PKLijbbLaHOdrz8mmbPzd",
    "JKnFajaxf30ldzvBHB1lwnikj30ghyYalbd1MQgccXKtduV7wOU0adBBAPGRwR/TjfKA6XU/gy2h",
    "NjCi/daGzQ3ZjQ6eSEIt6XXHQE2RFLlhbk1uJ602y+faq62OU/nsbhU1YBHuMTDbYeEawockZTbC",
    "kNNhflrHyBLeptcRBMv8PumeW8WmCjAjdUhOaGeWwvxrvXPfpOmqLV4Tre346INPh/Y0xE0/ApKp",
    "stDMLYeKuN+Fz854WQEStsmt/ovq9Kna+Bf0FkfKW8Th8W2Wsm2IeRc4dcbCaOYoC0J/tIc4wuHS",
    "Mf90xLlAQy2hqH8zHXDjaQBw+zbAexjHDnYtC2joMORsO2A/HhvP7Y8mmDCWStG7EtLxaKH7WT2C",
    "DMnAGO82cpe4ISKXpEKEjOWLO1/enFagXZNhgga2Eh0cyKaenni42VUbNqyJsK0fFtw2z+foqFqs",
    "QuuN8qlacJhFOU6PHYPzJWBSQjmins9Rz0RSsK4Pd2brYESjwXKiA/BSSp04PrOjmBoQAUOM/aKl",
    "EyEEtJyNKJnPR2+AN30F4QqAw0kYXpzcMSX9ogxlPfsJcMWZd1/v4QZ7uiZ1y1BDPkw/B+d7+Ml3",
    "rBASaCQKuTuVjdA0hGfJjcnHqUT8HNXzcemfkk06wv3dlTQutThjY9SbPGTIizuzE73s1JatqZjt",
    "iL+HNoCPbIdS1YrqTUlQet2BBPQbnPAHSsi/2nD/5zKIbkv+7of/QIq7p1j6BSTCQjQES4uEn5ZR",
    "DVECVWZYXfWcg9cSAprOEMC90sXyanL1W0I+Yjq918XEhTwPheKDo/8snMo2kJQm32myyQ/Wlmub",
    "NFxxOhPHnTBNY1cDuqXMTM6HJi1GYWGF5vZA4KNPj2223nzKcqapI+E84sccyjTL7h//6M4MxHKc",
    "n+yZ6ZJ2YE3JcSLvlRX4jJSQEwwx09DK4pcTW7YHh5Akau+oYpidRB5RAYNk5V9ZO9Nn91yFPiF/",
    "s1PV1KAiHsvgL/Bec5UJcXGTypJQfCyeMGi2nBA+NTtLu0dzDVv4YY1BK5FJBc0rwYlBKu2pVslC",
    "dM1s7YhC8adMUCtXB4Yvk0oYApmCjwhaAvHW4F7kJTs=\"}"
  ];
  stdout.writeln(chunks.join());
}
