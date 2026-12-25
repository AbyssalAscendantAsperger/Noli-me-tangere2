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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Qn2Y",
                "X6rO2T3K3vZ5n6cW7A==\",\"nonce\":\"dskzWClP9lybsade\",\"authTag\":\"grPLW1cUYdLCSLxc",
                "xaCNvA==\",\"ciphertext\":\"AHJxxvguGzlxQ99C+EZPeWWKZczEiAaqaNVs5smg/x/W5QbRAbZz",
                "nBMuiu2u2WjWvDzYW7SDD1VPUivqrrMqMRTCzuHk6HqVJTPxuypayBqiW2ftUSWUDT2kH1dIsimB",
                "3NAMdu2wHl4M5Na1vA3B4TwMmzWgqwQfPWDVNcgBtXs9yABDmfMQirAemgHWU5UlEEQy1v8gxC/j",
                "mB5UW3h0WGETgXH6FqR9TZ+2g2f0TH3IvfMjj6fyPzZSp2jvhWzGEXBdQ6iJEcjuN+vLTJaOeBZ6",
                "2DAZwn9th4xzEuT+b+Qli1i4msuDHZ9ds2zuEYfBmCym5/dr8SkJYT9mtMJk+ti4kjc1S9cv371H",
                "RxTyVpcTc88ur0rBUdunT4WzrJrG3oH6/YEq5Op8g79YpqqqWH3ZMbybgSVTa2RPmhIhuJB2MtI5",
                "t0y+5glVynmG6+4D9zS7HRCmtQhnudj3v7fbjBfpPQacUxRElHIossu+FogDHMbijzKbcJqhHCjw",
                "gj/q7c1Bpp99PvRx/sPlq83w8s5jtBk717v0E3SyriIhVOFs+10LVE82e7qjaoGB7EaZKfWpamLT",
                "iykIFkkGVjpL0wQQEcxil6P+KbvFgy8gejzdP7+fa1GToCxG6cw5F3K7BfA0ZFGHFyBywUU8lDiS",
                "Z8iE5P8eHQojmWzZ77fNStBHcq2JKziViP2WUEaSY72y3f7ZCm5OMQHP1N/D42GUvtTxvfxR5VAQ",
                "hd1cCNtOSd5TZqzrIfQOguKg6zF0bgxSiZeJDY02xn7+3AmnwXNHv5nuDemhAVxZb9+qHqqbCfpr",
                "EN0/CRA90RYL6TLIvXHt2whl1B9GUS6zZw2MmIiZqBwx5kRSI3WZNYjEbRldJ43tk8DB08jIQylV",
                "v5SdNa0jOjpl7GcKa1rNa5OvLhJXuaoD8hqS+E65HgM3HQhTHfPMVpXUZW3YXMFi5MoQ7HG+t9BC",
                "+OkA8hrqs/AzfZk4XlW5jWvZKfeB2epGYkipQI0QZotxHAoauryi/CmWdR51d22Rn+tygNpe120h",
                "3FjzPp/JasWpFVpX3E+s1XlkdIeKpJu3f4MS//2SquAH29Ret4+txDWKvQByuvxQyu3fcVpMzU10",
                "E73pbP+TcqQZT2Sqdy7KSihYAYhIQfORspYlxqwZa7k8YAks+fwD8WRFOuQ+EIWr2J8IHXPGSsGb",
                "gQhXeV/IDW6JNmcCshI9YsZAi7sFmQTXYaHzaAcG3Sc7d2FhpEm0yCiXQW/ZFAiYGEfC5pNCPo/N",
                "iHEkS8nquOxfLGTrVrjlnCRzNEpgOjpNDyVKHZ+fPiW3r0RFnd6FMr6hACwWx4Ifl6rI011RFkss",
                "wVNLHue254tNkdsr+2bQqu/5bl/kvubjJZhuq9s7pwGnbLnF4GkxQsvJQJd+uOzz1JMNvkD2lDmz",
                "K+E3x6RW/1LVRtWG8cClc356qczxz6Cwf0foChtmcuwnpCvgX8XdswZ92axXw3RavPqrXyeWAE87",
                "DS45NpTTSxAR1LI8wq7YrfSGpvEs16wvxJjirCDcA4a77IEQuldhr+lUOh3LWHZdFcH2NIPSYNUp",
                "1gOkA5hoSb5hwc/5qVdMRYxbJ9TRgunafyiX3vGwLhjefyQAPx1mMNkwDgae8qnl7dL6yxb3ceg9",
                "/tU6XSatGSGHdLaMs6ZmXTZCFYxL/RI/TfG3a1XQGkZEWE6Zca5t6oESUGlibGoge9N2TuG3nTaM",
                "lvVPrSL4fPJtLJobaHStBmbBQSvW0J612rREJcB4YPU6/WeCJygvV3bHLt+3MNOu6mxQ2keuN3ft",
                "OkRXu/nkWNbZOcfnko6GvsDRsPlDcN6q7PH+/SbqxH2fs/40BvWdc3ifXPTxLDkQywqm1FdAIPAw",
                "zEjFTv1o4P/+Nlfe2CEE3uwGxi58b7J99gP4J1Kp3asm9jJOGl4TZKrfUrhDzCKMuQpLRkKWTp7O",
                "n9JEgeDJOb66CQDB9akSs/mcSCHBlwFh8m1Vk8qU9wZIKdbcxalFapcgklmcnKhCFzwS4q6rO2M3",
                "hmfCZf38o9LYOfGhdskbFPTFw7GG/TmrIHc9D9Ui8HOzSorEvuqL19o7FCLHCoFZplV/wjyUrC0E",
                "ly6E2VPZZYJUdAxf0ySM08fJldSJX2pTALy2Y2SALKt6WVkGtNFU540xyYsTyWu8BlPP2pX+dDXf",
                "yPOQ7oGY75xkULC2LGj+05jmbZSgyDln5RJ3hmxD7/xDaP48GPZr9zXsK32/wBbs5dgAaiqU4oQY",
                "kJyN1BqfZ2S7OaBRlHkgIwXhHAyf9rWNE8fUAyiD5VV7PqwBOvx4vFI62ukLcX+oLXpcUHOr16Ln",
                "U6PFDlwCZSeKo7K7cz2idF670ik9lqGyllQANFfl7pJtpYlYchh2tqgGJKUiCoL5sUMzDrfnReZf",
                "dnAutMxpTtsmyWmTQ3cYh3hO4BA3F4pvTRhHa0cX31wnThs52mzRZNRHyPPuDUQcpISHWWCy+a5I",
                "OvLx1+w5h7fiURwMn8YZEi9LSFouFE0ajY3CIwxpOJ/K8oBFMBKI5dBtm0/uKrEE0IOmbBSr+jXU",
                "E7LlEj+qXorkw+nYXi6ecKtNmn+OTEmC1Gv5Yjoy4pyNWXZbbe5meR8pf0JBD0/1K3Kf7iOWMgFs",
                "l7fKOfgIF5nVUp9/ayAg/65Y3QZ6wQoRcPN6BWj4BUs+8LQQIesnVhjL+F2TFmoPA+D+v5bjtWHI",
                "1ZbKMVu2yUrw/eAFC1iQKcmg7C7RQWBVENA7Ennz1uxpb2gK/gAqKarNCf7GFiVGo6n4DPdUY8GX",
                "zoz8NIazHLEQMVSwQICPkjgjKw+uac3vzQmHKu3Zh6g6DeA8zC+0jjNOaucCmhXlLm2ZLfwG44SW",
                "U4kFTUDzMnl/4FdjLxt3MNHyy9Ov0WFrbCZPByDsC3kqh1by30nY4YgVNP4b+Oz/w0rDf62qv1cS",
                "zHC0hOEzMPioNUnrKYF54mGXsIM6bM34lbxmOvFL7Fj/B+q8bZmnzfGZmwm6AGIVlYDnR8e8xNey",
                "jpnpueM2LBVBN9PBPAi25tKVgGa9CEjD4jtFqDVep/6nWDTZsdECD4MQ+haqMSeT1OON8Lcpmigq",
                "9PJUa5id3mKYXQZhp/YTtdzC/0jMtutWL6BTG+pLunKmj/KkJQnZb177fKtMOwUwS5k1YkycMZ1s",
                "Ws/h9KRB4+QlGusiETH9cHn6azFZGMwLDho215t5jzZnuDQ1vZN/bYF7vhR0SJtwF7v58t6vnr8J",
                "mcsHAVymAIkQVn6wT0iQurQUbvZqLtBJf/wmSuYRH64+QR2kmgfsBq1O/VGhWrIBN4T4QsvffTWa",
                "OneFVAyNQ8UBrhKw1TjMXKbBrOm/GGAaR9K19eST0TUywdwP02z5deArdWPZQc5aieiqv2Nk+0Ca",
                "+8ZmwgmYaCNql6ZQaK3uc3ks1YxcDVBcjHyDgHsaXWYR4wE0KOfYrztzbnvUrvYWq3EAk1BAteoj",
                "3Mz0m1FUHwjx1cTgkPU51lbbbppHR2OlUXFCTtfi75K51HpB/ZyEOGkaKjv6O7ex2G6MVGh9mzCL",
                "StccZZ0mnE+0xeH0M88lzTrr7aUaplyWLRCOfv2R0repLOr1qbyDwlnhGzuOn4b1OavIOvSzvlff",
                "MCT6g9Ue+W/3DE9ot34wqHVqQs1kRcuR4Q3S+1xwkmfxtkFeCnZitZYEa7BjvKwcGhsyaY4+Aj/C",
                "sHKLP5c0T2o6La6B90JjVycb6ri/kL8F3DxJE6iLrH8VEDnQ1YYS3ye3i4C2+OGALB0mH1M8cRG2",
                "B8iJSLhHJl1MGDMJ57IO5r8OLhmR9yuXHQW2kujSjb2mhzcFl6FmEcbyMD3WleQVF98y8AkwEoNZ",
                "HTGX3ZrwR1jpchqjWbxfaW5ZENEg+qacWigmRegynpqtx1u7xJWasP1heu2BTCL4EJJ0jVxO\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
