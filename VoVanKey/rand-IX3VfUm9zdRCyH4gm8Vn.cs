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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"XpTD",
                "2fSFiaQJzQybcjgWFg==\",\"nonce\":\"AZLWwDcfTOBrPEKt\",\"authTag\":\"dGN27AFzjrvukkQZ",
                "7jtNsw==\",\"ciphertext\":\"4ohOhQDsKd9xFJJHj+wwFvEsRW3dTXoLXvqjGCUnNfbwNZvivk8/",
                "gjVPnmfurMzBd4n2lUkskanVFIotp4wQmwNM3BLFXnS0Sl2lqzbBv/jmdAi+Zm/K/vlqF2cDdZXY",
                "g0+d4nYwnIsMpBhDgyEvO2ZvlC+0o1gj5FNO5wFidMnRktB/nTSt03d+DX3et+4VdzfcaqNYVWG3",
                "uOJ2bFmhnX5bN76HVL3UgX3GP4YTNP1yppJa+pMqs/C551aah9E9//qP92G4HufH7ENtf4U8mNZX",
                "CVNWlLFocvUw8eYbhrlg5xl/g4lbE1qmygWKcnswPYJgdjGyPkPrOexn4ggF7AfXgxnuGVPHru4i",
                "XmxM0/ZocqZ4cnvKxLy3WFf21zzYFuP+yC6kmIY2HHzFVrKuxnrVh3fQ7Ilo3rFuyhJD5VVgqhTv",
                "q1TmBxvTAi0vC9IlO/dIL0DLFC24GTj4YfAhk6ldyChSitLdKBijYlt0YTH5EzDH2dXeOhTOgE0b",
                "AQCiAr6QD1shiAotFNOSoO8KFWuofJCpsIkpsGM8bDrtv6GAt4oY8NoDGE6fms5K1j+uTkVG+vbL",
                "YYEItbmmSZz+zy9M7QMbVO9EuCG6guzLjEkHoeosIi5p3gLqouoNmSUCy+fTAiR8IFpsyFHTOrp+",
                "2FS6masGxzPSVdvyalOafpQxp85t1M5WMMJUqgSUTJ33eQr01hSqW0gdT8c7bbf4cNo8vVKjUmJ0",
                "7Afg/vHqe4F8yxTagE//UOg+DvyZHX5q/6XQkMwVIAH29EFzVCDYTPFfW5SK1en0G9NvdKY6uTHs",
                "XUhlIMRJmQmqRQrNC5FCHtFz2oniyRVTnc/fCmUHpSoqAd8J0Cjt6+stal1hiMhCsasNip0ylIVc",
                "AslnajklxxheLbUAUfBjBjMCdUzpy7QwmiJaeib+VKYDGGDDRpAbRbyw5nREO5/frwmy9NTdLkxa",
                "XhahX/ygmTwmrGIIYFOwCjjtomlOtKkbpnz5MWJ5avSZLOi7Gj9joF02XWiv/arxMIbB+DSw7HqE",
                "nIGeppTKfu0Z9DUyCNOoi2GxK1GYNG6c7nnDA9dG8wzd0yt8yNwd5Mna3sYumTMfXJ+GBuJiNvi5",
                "uE9AhQ0pMfz/ThHmrivw3Wx6eEnkEVrl1FLhjhpdMeYtYe9w0vhjDXwoI0l3xTtk2ZQ7Oq10Ov0I",
                "d1moQn3BlbdbNsR07FEp9XZ0Su5VuBjQceDMovvp+UiQbkcWqzgsekHWi8ub8bT2aizlSVmB7u92",
                "NWHIKNh2I/oPXmZmUN1gzSfKKKCXfjpvOV8YUJB2wogHqaMcOvcPkt/TvY08KbkPYGDzlQWAHjQx",
                "4FybjsCa2yCbylBEGIXjoAj39F4ngU0fmw6CfHMTTBnVuY671m64pGE3Bb+zvGztYsNZ5DL6L885",
                "nE6fUktV0resGRwpElhrLYwXckPZh/0/4RZOXMElIJBLUghhpRK7A6bDV3hZPmrunuBQpNYigCaG",
                "eNs6wVICauL9yYoQppzojNrlrE2Q0MAMoYxt7BEHIMeeGIvFTqU5dw9F1Lrfmv6iOwA2JvBzNgPs",
                "91EyWsIaJPhR0fMHePKpHJ/58tXMkdwBRoRYij86SKjXETwvQ4WMAvByzZ3XGr1tjtrhYRds94a8",
                "QlozOPUbxW2T8QXSHQSVvUnR2VOBM/kF9sZSEyd6SsWb46wW5mA2jAB79dVtP6HQh3H1ypi+VXY/",
                "d2twrqiuTPPe6YLaPqv4j0fTEceX/B8EWp5nINfvDNHbtg1FreLy6otej1H3j/UAbxDBWo/7nWTg",
                "siqkA+EB+PDiD/iO1sVdJWAuhlrHNtFn8uVWZpinw17X9hkmjgIQdV2qkQ0Nzo9GtcCqUubc3zgy",
                "trW0wKPFPPUbL+MMkIvFqBPAiO0xkgBskUc3n7Swa5pPjwM1vmZgNJv6edBUnL5X+TU5PVuL6rn4",
                "4DiBL/sBdGHV8oeEWaslUy/G2IpWPjkVuKc0K3+NgBXidjUf1ASNW8HeRBY6Tt+ePg4f4YZwmvtm",
                "rWWFjOw8idVJBm//umUiFxvPQFGKNe8uWEBKNVkN2v+GThnp24gtxqgPlEax0FJKHSGBthrsRPCn",
                "iMkwXDc7g8cDDVbpuFntrEgUr6+d2iavaKZaNVWliwjUHdYTVLITa9WhnAFhCtlRT096C0q1WTXv",
                "6HnzBgOG8Rcjg1VXva3gah1uxA7ih2NwvmPA0l2w4v9RpBmgocdfgCp1G/4ys3uFJwV6O9tfkCNS",
                "+mla1MUYEHWKKQExcqVjQedrScdrnA8BrsTjz2uwNmsptgrPzM6BYGvOmkvxdDtgwSVRJqigJyFf",
                "5qwYbY40JeSQAK9jvLwScdq8A1DhxBy/ITqmUepAq9VBMPjywyAc8zvxwM3171NqbuHYUnlhpq7L",
                "enFDUlb8gBgSPbEIOoQgU4kjTZNluW1iTIhU6LtmK5ZQPOjN6g+nI/xDVtxmKuzlV3uPYSTxHCaP",
                "xaEaAFUTqUTf87xK7lcDyxxA//gOqXUpN7NftUl69k3sn7d81n8GG4g7QrXZVhAh6fFZyShFjdDv",
                "DrPHs/82MvxVyp1F4Pa/zhW0WbtDkcJQDG/EVsmaD8oQJJKrNaQcaMD6PjgZEoZqTAHuylyHggsP",
                "1a66cfxiVAzstPb4xn03R9a3zxlxUToisD09nhC/v4wzX1EfZ27apmFUmLCDtznG2BKLq3MCNkpP",
                "c4gk4NuADTIZhnQKiJGSKLSqx2D4ac5JUnoizKwlvPexdZu72aSicFce9Qd7+pd6O+mquKoHDJK2",
                "DY96kF9hmEOoFQg3lSks8cAA+mxYzWg23igu4rVpu5InqidhrhCsivvz00EQ+iQ=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
