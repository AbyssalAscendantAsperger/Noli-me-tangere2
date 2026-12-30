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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"26Zk",
                "BfCg10ECSKrVQs7+dw==\",\"nonce\":\"JiewQP/iJ6E5HG4N\",\"authTag\":\"MW/0v+SGpQf6OzYF",
                "UVDdNA==\",\"ciphertext\":\"DkU69vFAB8Zf1ofObpcQgceG0z5OJGdpDZSiaQFAqqJD02rST11+",
                "BRBOAZaa1g8T9C6MOu8eVhiW64z4K3GPJ3aMHYpkKui9ZQYjJx4pAPPnL5XyN58+tb+LmsJ+yIjW",
                "Y/rkWQ9UNRqCiPlj5Qs4n9ONfWJPWP9wS5jpMDchcZgPxHi5TJRgGRlXPKwUdWZWc2D1ZHQ5sGp7",
                "1WiZqJPqkyBNSmUmvdjG8wF/K6n6P7p6rS01L6IRuBwsVOp2RQzy9vMifhYp28fe1zaTow6b5QLj",
                "vtvKHFPRY418jEfB9GN/3kapk17w7PADMKi1dix4Ts2iIy/vI1FXQOndEn0/sS/tjLM2B0GyJPVA",
                "6031fQ7fm1H1OdQTPRxepHUPA52hx29ocHkSuYXic2czffC85Yahzaq7F1RQ5fMoOdLodxeRYw/2",
                "k2Dr7siYLVtqQRj4cW3+A3/z/fuicSZyh4s0n6Ho7nl5GRpOTOBQIGBSsep9xX3eLoXGHxqzQ594",
                "xG3HckEmyM3p0kwMV5AJa0U8W0Jq5V0fjK5MJp9vZwAOGUlu0P80ws0mnhsxeIru82uPlBw9ibBa",
                "WrPbCzBBGBYEeJS054Q4fbX15zZNO/oKxnlJ2t4fOVQnGd8o8T46CDaRnlVLrLdDgBH1B7vyP7HF",
                "gyh8ZTpLQY2uL8rfEt6bk0Ulty9++csGK7EdGNvnJJZ5r+87B19t/qYXaE+JLGpog3KvoaM9UG9l",
                "2E2u86244Ac7uokheMWzooDIcbjfT+2dAt4y9McF1ybwE08QQcd6Sgx37fOnbD/SvvFPBHH5h2d6",
                "1CMqF+ldojyjTRedJJ4OHRMPG56osk3cUE14HHPGCH5ojIywkIxO8qAQ5rvTRXhr768oxHDDv4Mc",
                "1hb5MBQ90J7F7BK2Gr0eWYaeg4/iRsRCpAM5xeddFVQdahpoz2qDNkAnI+5bqoVIglPE6kVZAtWa",
                "VQMPdFBHmJ+ieHFeRgV85jqHDFn/fa5sqLoWMYCmlt7n7zdwSCE4RBDfMmKs2w0NtFcxyDZ3tYcq",
                "iGZaTr2RQLc/jNeozXqhgU3QPsWxwoPiaJ7sylFcNmNMRt8B3ps5WeSFdSUb0Sy4nr2KEKSioj0I",
                "1XmDMniQm+tMglbg1UTsd7deyyPIkeY7qOmBZ3ZibE/p7rW8sG0SfMio0SvDVnyRuuNpuZnhCfmS",
                "U7sqFHzqrgrmtyAIvp/Vmnv8yeZIFIPeH8/GKQoxywL8ixdhrSjl9n6w7sz25qsb0KZHaQWQI05M",
                "0wwHqkTFR1ko3dzl1zGIrVdyjpVMQ35iAoHT4OAtuo9SCyizRW+BY8dCW4IcTZUxBpGhiMrbkI9T",
                "D6VRpgWDeBCEXIAChMCDRcNnl6ioKQN8GCi1n3Ac1AyzMfK1qC/516cXJ8L2onnMK1MpwLV6KjUr",
                "F6Oa0yNxaNkC0DeP4EtWEJaYbENzOHpCWMRCnirjHxgIK/TtF34H7yQReNbVSZ4MJxGGUNxHyhPk",
                "XzyRX3lZaIL+PjyldY2B1hvG6PHjYMK0LW+U+UYEst/2NQNwajOfccVsiRuaiMiT0lXTxLDoyG+I",
                "bRKpiS3pbvpycrc2GQcZBfVvbDup8q1ff5LAdKxm8Yp+BQhBHSqMLo6CpAOwmAOMQgdQlAk6uCgv",
                "AzsQVbm/k96x/I5dYlzhuYqJask+DccsEh+n2J9Fo+xJ3yTF9Zd7YUfahhYgt0EvwkrqVGq51YAu",
                "+7z813g/6gMgbwr+JMO4KCxJ87x1Qve6VlUuuvSCIwHCk3uTmFpLhzkimEnN0NCDbFxlpDIkQldy",
                "MT/P7k88ztWtCarP9PAw3DsM0JnW1vg29XNY5/kvTFc13tqJou4mLXDptrIzovdiIHEkxo3V1Cur",
                "gc8V4GJQwYFecBn9vN6fwq8ZoV/q9rFNrMYAIse8xBkaQaYaX3uFdfJpp7rP69fmPBk6HcabWCLb",
                "rpLoYxiwaTweDjDsCc/XAinX2S1itM7P54xIl3fGUUSeLvFd4g50WnRMsqNUdDrOOxveDnVIzhSs",
                "/Hvb41kGtrkTngN6I5uSzVP2w7gItPffetmPZx5+mLyTjtZWpVZCylYnlW9UxgnXOBibKsfrkCy3",
                "66W5Q3HUBN9T7fmwIVr8jrW8DmMGynSNxtUvLf+bgXUakJxKSRIGOSBiD9L3NG3vXMTbYno/TLij",
                "iNgyepXDMJVNFBV6hgoQPwkCmbsqC+v+dtBsHn8uz6GqrXZh2IMjuzxmQpc9sjaV6n+ywo3dv0qH",
                "u4ZUoMB19b3psiXKXwLi6YSheUSKb3PQvHiCFU1oHu6Vbt+AkBYH0tKtWfdCPK/1RTWts0Fkns8e",
                "NSiNiFOB/UbsVS9RublxBaKkUDTtWKcnrsTg6QFFEr7GrfsmgPqTz0T7z/tx9fJtJEwrZYfUrhs7",
                "EtAzMVMFKGtkD2b9DGLP7LrqUZAYt1ug5k7NpOcafa+kq7AuaepF6PxHgHxFn93e9aSvbDKIHsS9",
                "5bamCt2WY2W4edPl2Ra1TYf41D9G2bUd1NyLvwhcz4eX2ADYhi+nw5LpSXo/FvnsyJClL2/88nLg",
                "HWfaoKh5VEFNPWj8rUaZmHkyW2W84gyy5di/o8Rh86WiGIne1SvKSb6rW/lDcXcNHtzLU8DJiVuG",
                "Qvmil6M4BPMNwXSibBgzn4O/MRbpF3F/Aq95xAEpMwxofjlIz4V7OAS1QYrpBvSB+NBfm01hMSXj",
                "rjb2fHJdW6h9kzVPCeeelmG61qR1iarSS6LUZcynApIN6RzC8U7wEr3+sF9cpaIKQETyq2LRsNte",
                "b2cYDRPXZ2V85zUIIWdahzATHBJD/dRO4JxtGgoOes//kxgzeGksxGSdeFUsHTB5b1+rTnqMzgS+",
                "og/8ydT/4tQqo3goxnuPo/IF0wuvKWksMhjsUTCMpf96ml4ar0wni6PdUynwJelAYEsIVKbFCqyy",
                "mMDKO86QVYla4QfAmK8Q9SXexk6eOslrjAs5QZchy1qcBiJWnZazfB6v/tIU4vLKPRsDey+krYeZ",
                "mTA/X4WUXkx9pfEe5X1RX0PeSS+/exxOtyQblqGAocXxTrxpKMVlroiyuJxbaZPC8piEAg+BH6uE",
                "n2Z/hfxBQFaIZQuVkx4fAPCWk8XYCjbrkKZL7ZN383b3ostIUjpx1Xmi2Y9zQkdXiMnRo7mXV24D",
                "3N7P6GgtaMCKe+iKnxvAH6qXdAOl3IVaA6OlhEEeAZjrB0w6ZF/G3tWOJcxOrqTTBZg5QO8gC2vY",
                "xTjjM/+vmQNTAg0HAfnq/Lb85c7snWbb3CrfWe1MKf95yfcyevWNa00j+tyTxhsjQoc1/SKQXtwS",
                "6fhmL6kjwH12pV+T/Nm6NmRcUqD8OlTCDB8cgtx16pEX8Nw4oHGU9HwwBWdVOwozApmcUO23mVdR",
                "71+xxXKyUVl9VrmRXgxefPskhKlbSN0ooe7deAJt8YqkjcjVdQFpp25JYRaK92EB8YU/iNWc0/AP",
                "XQJJaCPgYfQuu1U2t2i4jMP6La+Kky1bKLZuS4/zn5t/OUOoz6fKOhOXZyu1LzFtI2A4MQcJdiCv",
                "t2m7PoeofnJAa/JsHEGev9XJ2ypW7S415Cd7J2iKvrn5ZuTWBY3UrbxXgzKb20Awzy5H3Q+blRJZ",
                "Vks4/pRb5wV2nDoKz8QCECJQU/hLBNyIy3CjQLJ0Af/4QY9G4aizsKKnG7XGLN31dR2IDaL/FpTq",
                "9Vd5liS4kFpwt47U9GN0o0wFa7KSJk5adUc5ejc=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
