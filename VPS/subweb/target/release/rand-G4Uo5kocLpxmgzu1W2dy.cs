using System;
using System.Text;

namespace Application
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string[] chunks = new string[]
            {
                "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"E9V7",
                "7f1K4SXV/vEOS7UbUA==\",\"nonce\":\"dZqDqXI+YEyJFjCV\",\"authTag\":\"Gspu8v04bBI/6hPr",
                "3Kc3oQ==\",\"ciphertext\":\"r2fCvhRMESILPFpIUGp9cN409ndjIMSwznJSAvl2QyaX1xMizDyQ",
                "jABLTWL7tForf8JeUSG12nUfyc9md1XjkSzDjzJOQ4X4qGJKCYEX43s/iw4WKMyRc264AfUdMd4K",
                "KlACWfe7VK5QKFzJs6X0BabUZcPdevT08F0tPg2CcFA5fXnQtWgvVsyB8/UtufkBL2btJA+EiZ15",
                "WNerLeI84BnN1a2MEUdsNQgV5IEUMLaLWupe83wuH6OYPWYIBkuxnHJ3ko/uezopsaH52hV4fvdZ",
                "dCfenuyK5bpt7RKxTN8vcScMCQqKHCaGvq1nZGVH5TazkdUPYpmH+qZS7AM61tp+s4xV2fyFeUgn",
                "qjsNMzLC7rFSECIAllWo9zoq3Cx5uzbHNOEFACy5RGRcqAcEXLaExJieWq7WyDKNkr7wBYfZN4a1",
                "h4ZWqMpyiZji3sYtv0nYKUHSeYNLlHxE2dHH4T89TA9zbggPvD7y6tvdNgUdur6tLAphv5SlUUxm",
                "pJpFf0DBChg7GdxqK6tz1aWx2otcltycPedKArWodi3BD9fb2Nkcl0vQ44BiuK5irgDULpukohIw",
                "wwMJQsgrYbBfpYtTwwcIKP8sW9HTll/jDjMSnHNmFM/03SUJXz9Tc5bnSZgYbn7WrYilhyoZY9DT",
                "q8Tnv9I7rEEef0NanBZh7OnJhqRtwZaiFSYnxexIcKtRS/ChfRULOQiUFEwo9fsCnc+2eaC7tMs9",
                "JiAgP6C9kGYMAY+nb2kzyTNNKPBe4g+aT/0GIDI79NAyTpbBaZ85VxgTQ1yyrrjftSSAQxVcNFos",
                "H53qVlT+jhwv/9cWQ2eXMGzt1w4eH8dYSK6VrrD3P+HHUsdWeqQtFeEoD9GkAfU8hVUV+8w9J6ZN",
                "utrboxEJKX3DcaBiGUFZPbMzVIw8F6/kWSHTOQoZRkD0+Hj4Yi41EcAYeii/mHI0+IX1DjDxN69h",
                "SYMb6fOTzs9nLuJK2zkVZkEs9bq8Dt8oHb/w9QSmCY/QwA7VOsWITaLniCACd8DL+E0VkqvHCmo6",
                "FbZbeE7vzI31Udu4CPQDp9dbWvAzZvsoxxVmR/BR2prPjhCG3Kgc1dzHoiYmJtYXpsleMx3/fZXj",
                "3zIgN0hRLXjuRKBWXb9GqC7P7bvGDa3Z0rp7zKCcfG+4BoZ6u4+vdBIEOFPROfvwA9EY1I/lGNFz",
                "uA4ecg++HB5xZ2BZPuuosgL3JAwNC6YonHE1HcKYEw+gK7T7QQUTNZSUder5Txjms40fkPG5BY1U",
                "21rV4XBbKtRjovxwaablNCoRYl26Nbvct8Bp+vq4B6PWng7B38Atw0Qnz/PkWiq5ITqIUgIdQKst",
                "H77VDcMtHd/7DMiad6HQww/2dMi6YWUk76RU8As06olNpEMr5B2kfN7HO9g7gAQGKnzRFaMdH6wB",
                "NgJNNlRA2fYxumZ10B2VQBMBp7dexOM9dPHVk8lyv9Ug6UhPvwXKrU4aa+EpL/0ZNnu+pNfjWaqe",
                "gbiiGsI/wbrrHu0+Zexerl/3SP8IPD4ahd2+z63ITZOhYZjOBJBcGDZCH2FmNYFjG5wPgZHeU2c1",
                "zSw/AdQ0nN+X1dJgTpn6pkS7/SduVoFvhl36eLI9Bq434Nop8A3w/mpbxrOXkbFpNEICQp9F/MNI",
                "WiYEh0yI41uEZ5nCec6NiL9kSbuN3zKH6pcDay2bGZsNBdL37xiTF2aBAK6e6Fa67fkyR8s=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
