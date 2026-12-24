import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"flxA",
    "fJeIT7gpH0y7jrLn1w==\",\"nonce\":\"Q7UFyl4T+QWfJdc9\",\"authTag\":\"Wb7GnjY9IPZ1XZrb",
    "4+h1Xg==\",\"ciphertext\":\"5e7cgBZ5Jfj2kKOppMu/XmmAmgi9uexZCCKo3wb8JO9N89RP0b7n",
    "+dIqDfDVopPKvMKAS3rpfjGXKUqxVNJcG1RxGaD9v7qpbLRD3Gc0nGLBY8fmi8YGcWSR59N+NiMt",
    "bdT9f9KkmcoYZIYb1PwV21MOHxQLfvSEe5HCnQ3N0eLXhYZUo5CAvvDLjDlHvTkjVgD1nohES90f",
    "JlYUl/Ws5kP4n90KN2sFHGqNVExuGTRFtPviMW4i792DOnmg3B50Ae0xc6wBmepZVEVCWqOfLoz+",
    "1LjJCAEM+DgG4WGiU8EWoK28k5DWo1WHHCIcaj9Nnf8mBWh4PXeuGETh3hI+qt6dxYl5b6B1zjiX",
    "Xsyf6+E6GR1Jokq68nhRwbqaBaF9lIuiengGyQDN3TSd88JKHGMf7AaYuoI5Dr/9yfjBab5DdMgW",
    "XPTDFTvUVPRrCKIJeMpr8NPuzhVQZ5lSzGnfZbPEsvs2VJHxw0eSKpGPwZj5RHaN1UMtcw/ONIn+",
    "i9EZl8AJXzdCkzi1NRwRW/Acv2JirdyIDlmNnyqRPcr656XF8qoda2McI5qAiEF/yduGrV1FkNiA",
    "9caLFHndGrHJW6adgTuv5TmojseGLO8Paucq2htptVfxmWgsmZg+WPNHQwEbew2VJaeskl6nWYkU",
    "BA15b6Sz3bgoACZfuI3vAVoJROdwHCDFAsJCiFF3eXO2H+eOT7zcqEStqJrlJcgDy7etWH65hxXV",
    "/KDP3mhPo9T2z3WSLMVOAM73dm62TcIqVp8h3OLApflK0FeMZyduLFEis1pj3oLca8yAXthideOX",
    "ZnL5TvG7qdlSl/DkQ/KPqzQOAtp0CSHolTG9TOsXKC6ZneZp1BgerU8IFOnoUnMHAM1FsKk8qA==",
    "\"}"
  ];
  stdout.writeln(chunks.join());
}
