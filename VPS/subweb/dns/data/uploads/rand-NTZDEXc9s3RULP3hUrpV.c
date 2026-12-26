#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"VQuQ",
        "NfmYnmcsS4fanveaoQ==\",\"nonce\":\"MrnJkHmVeR+GuXgb\",\"authTag\":\"ViVkDYgGqaObkg4w",
        "9qSI5Q==\",\"ciphertext\":\"QACM4Z20EZ5IIQF4ShfhFwoilzGL5CS2/eBHTTGMWH0PAeFH+Vxs",
        "2B/g/WSyqdgK4cftTuWG5zeDqglHPrCiABXgQx9NXIXu4DCWBf3bId55mmkGT5A+6OHkvqfgfBXN",
        "Pybskz93YNFJhCXlYf+kHcdSe/7UMuanQSethFZ9mZFKmpvtnq10w+QQNv5O0Fn+3vnGowVM0lTj",
        "fWnd8I50GwkmqIm42+RtChyUH51IeUA4BvJGL+8cbgoS2YL5Lr9JQSmShmtZ43dajTEpAKLkEYV+",
        "pb7JD+7weugw5pup38TNRTHTflc/0kRirdKy0ew9HnXjDRJQlI6UUD15dEbwoih0kVaN6t8VPHRx",
        "KrjLZrljrGyoRveX43ti+0OSq0plZrKK3ksqGYpUvNQrE+Jl2K5QU8qj3t+PioNf8Vs0VQZDieIp",
        "dqS6bl0qOjjC+7n9cI1PNOqPg2L25evG8lLqpNYMpFVT6NiRwkeogtmf97qJSZ61Jy7XvQ+viRk7",
        "94lpbQkpQqVxCTPzINQ2RbAzq/D7LuUgDc7+akDi/751p5+igfCmCI++G5gIM49hoFMFZFCIUFeD",
        "T8SBct6a1bSaUfgXTdQ17hAWz9Qv8OcwzeNGpJgdt6SFt3IKqtpMWlfNT8wGXePZ27coOht4iUTQ",
        "Lj3CQzstS0ose5/6fbogrvd2zxEt7bj4RXp6bFBewb+AMOzQOE6SW29adjUSdsRWg3bECGB62EAi",
        "Ca0gBsOdAlwQEma+qtlfNDBbY+PVn/GINyIK9q5avpoiIwpYdqivUxpEJYnTNKF4RjFKSX/+Pm3Y",
        "BGV0GFgfwAVFaGJYZ5QhOZ/L68Dp//2zWo/SeQqEoY56sh57ZuPZ5aaRH7tDQn8AOsw0hl5GvwOH",
        "3fbLCB5RcObsyjy/oOjcdY9Mq60Xcowsgqub38mIi75gIn+2B3jOQQka1tJl/3oob/V1DoE3ajPP",
        "exjvYZ1ySmXDrIbx2Iy1MaGM8h8X47hrxAkaQnUCBc5ZRKQ2z+uGW8V6fK5GRgHNRbC8d6HxQJwu",
        "VNntHJ7sowA6M0hbDZvASxqRvn0jWx44EBk5jPOSh8tPq9RMFHgx4EAdmhXkTWQtmRRoJMwGCVkd",
        "oKC+G/T87XQFRju1Eaa7odAUJqbBu51eSTiQeZz4likwGJlxzKdAG7/ZwKbyDS+dxCXDLnv0ugcK",
        "C/B7HONCZNzk7wvkJ6407f1u1ICEFhf6Z/7kzHP+6/AQBva4y2vZ6YfeQrBtHHvJjhZbfqxXaef4",
        "tPmdusPNzSl8iB0u6rMGqYIXsMzDL7YZ65t38klV4av0IJpm31D3FE93IQut9cm3SjherE8fGhF0",
        "JqsskrDUiuQkeXjPMOViiYxtWuXDMCbr5DF6k7dzyrZuU52OrkgvMxSbbQbe3sAlskHifBv7lXV2",
        "elWyHoNHLqdLP/ldGn+5SD8O/YLeLgq27k/nKYSZxXUqH/8uzL1BHrH/Vs++k3cXzekdXDZB8hBA",
        "7dsSJOBf1P7MeeIIXgFAvfDFvn/FyVJ+GqEuXh8OAhBT4ec7RWCwevsdCHLYCzjm6f4S9Jg+C8Hm",
        "aa+/AvSkUkOZ3wutFIqLtn6JiQBtOwsCOGqoHzFh/e0zoGQgGN+4j4YoRIBaSf39emgqXlDPbIoL",
        "vMrUDGYVX2v6eXAnjiKKe6xD3FkB1qQzTN3biCxYH6KGhQaorQwUaScbiHmZwOP3sK4FmmCehQab",
        "ZE4b\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
