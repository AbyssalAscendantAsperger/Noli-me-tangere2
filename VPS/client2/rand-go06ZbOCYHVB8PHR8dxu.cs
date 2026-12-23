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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"tlr5",
                "lofk4c4s3v5ltueslg==\",\"nonce\":\"5nsjKhLXLskIwDBR\",\"authTag\":\"7zNveivm/RYpgaT/",
                "ssjIwQ==\",\"ciphertext\":\"s5HC4qegfBidl+5eIFngreASRLdkPIuRdZWWXBiMfwqzUj0ibFMd",
                "jYJ/5fBXgkvH9jjsI0hZCH44l/ZzZ76yfALoJulX6NKtPfE25GwdHcd/eu1Nv+ni5bbdNgoS5s86",
                "Joz4m2pjqlHqBx+ES34L1Zxgczcd14sLluBjyFhcKO5E6RKPqn+BCnoj0VN1t837YW55/XyAq37c",
                "dhUNG/XFfOZV0XxLjrpUMfk5DtdtEvmIhuJPHXmZYk76X/Ne0UPmB/y38ze1iECCh2GLxSPAbYK1",
                "HRPCEuCQjCt3yxUyGirMqpkJ7lplde+3b8cN4qnKK6ZGCpdbrfy8kq8tjVmegRAoV8NveapuUe8r",
                "AvKeGL7jzAL+yr1o7tuduKMJRvRyezSEYXRkv5bGJNr00NCSgKafPUJWioE+746cuqMZsgvMGBYn",
                "6zQcEKnRXIkYk/PWBjicCPj5no0W9hIOfnk/Kjo2i+hRA4r5CyS8yJoBlf+49YbbSpP0zqHVU6dM",
                "83WfDrE2NCD6sWgjVOwzNh+a03+5Ysv+LFIWk0IkcrNFODQPvsULmDVcdst+SDjASwnQAYa4gmur",
                "rkezLUpknIct6pCRR/jK3jwd/R6ZoYIGjWtwDrUZybQLMEzPO7M9RVqn3X7Ad6JlRK6+aCTOFSVi",
                "91rNu9RvZH9lVZPe3TQClmRq+MrBDLICGpwFCJSvIMkQOK9zUXtDtF/TwU6hMcO1B+70T8wy2BNC",
                "PhIqh2RaBYdT4wF8Qdz7m3wkSdkNQo/hWZOUiZbsgMPIwIcIHoIuAZkVXhUA9wLIozoVyzAEjASn",
                "UXzU3OM2nHZioL9P1c6qXUzNlrUiikKVmEivV1Mb9LvhyfOyFEsiG8h0Osv9b8aMfr7YwVNU7+4f",
                "2GwY7uAu5TZrmoSuJ93nNZvyyAfGzLXV+7vn9leBRgrFfmV2vD1fnvxluli+xd/hjDG8witJNRwz",
                "iRVtlhSlpir8tzSuC/4Ab6Ha85eXHX/anUCqKTijsMfyulc3LLQpzk6LqpXjq2TVHhM9XCAXgcL5",
                "CVSbpmuAcWPxpSweFlRv1ylxEOcV43QmkFQohOeXaRZh/cQd8h5co5/QvN4ZVPj+MRdPGSdPXS81",
                "H2lLOKJ1E51guiIndiBH2WYe/XDp6KW11Tqy1Sn1rDFj5ddDsTMtRLkUo38j3VfqAfJzffRcsmdb",
                "qYTuC8uAw/HqTic0pwpFy0e9ZZz26AMRHcUmXbkFN0Lqp+liLd39sG4JR3XSS8erKu9hPn6EGyeV",
                "ahgm+7i4YeYKaYmq/OVxmWSzJKaeQP97zzhtJ7y0hCf1G775rSb2usa0XeQSUD5g7hLWq7ztJy+b",
                "QJTjE5CapUZ4p4pxGwDWz+mlFeiuWAYtQMDcg+YCv1uaORkNTs3EBqnFUXxxzU7Lvf57Rya5By5u",
                "abbrEyZ9AL6/lkiPVNPHG+oW44JOO4JT8LzxEwwDzHq9jzOuu8jsEsOf0VO05JKNihwCsDM8f4a5",
                "HcL//TXWF+MqS+TpdWZvy0fSuPJSBS9T8zh7V+i5/7s7pYO8FchOqgFC7Yt4Z9pEJqPQ54RUdHEY",
                "re25gBO5YR0+rU2Q9Zm+aj9SDWuUxPcCUPtNIFMJTJF+5HE1tnXUXXXYyleyTe1GbqK4y/JLMB0E",
                "3DTwFt/d2H7mmPXaJzdpX9cGHTHMQY3rnrbkvrj9lTB00mgbkK/+F2/XDhIQ7dR7KWkTZY5Uepq5",
                "9jTtRvFWHSXHzpx4TOToS3n+Ir2IOdiSnemGwOeTWmy7Hbrn3Y0XcmNdZqmNxD6RMavQ673eAyg1",
                "sBIwnJuk8VmEMar4w6LNX/P6WT7iQNovu3NzfD1WP+zNvNemR0+EyAmxfhkaewP2piccqANah+o4",
                "7Z79E4r/vB+BVWvquwdnxoqbVBzwtQzsdKMkXMsCGdTuC91XoWVjuTz++pmbIreYP/KLLM8NTP6k",
                "V9nowp+BXkRo4kn7SU31W8EZ1j8yQ/jiziLVJoj9nJ88z/ADw6Q/qh9BlMQP0X9lk0XXKvoltDIb",
                "8fMb2Rfht6js4Yc7w1vE+OVSGwqS+vKk+gBKTtrTy8DFap6lrMUvW0mku6mKOLIQJ4+Pup2cF3TY",
                "n27GAnizp9g4PgJw+etko49OWe4sMignadt9iyIlOi0fuZnE8OMiU/MKIUbeA/4viHseG0AQxcJL",
                "JFMT8I0QP/4QelvHW1d3Ie1UhfzIZ0Q5ASPrTlaCXVXrnBGmhOdUJYQWdwYl2fHnl3eha8ndr3MR",
                "j4zBmrKEYSYRNPIiPHMhywmN1tEFwgK47uTXnhyYwyiVR5oKE1k0k8tsw8F1fu8t5HndU4g/wXnV",
                "CmL/nXNbHjdFj/mGf8OwvfqVCYzskrSQLmHJsK3xz3XXwLVKh/fa6eEYmi9PCYh6Pm+T613vrOcZ",
                "lPsVTCQORiOKgxD40iqdZCnwMILLrG6ycRgH53brTtQ7GfFBuIbNJMg8gwwashqqZgKEXuQ2kv7J",
                "I/gcyjx2355LipVXxIq23D1To+Mt4t5RUr6uhBTIHqG8i6xPh4b7bBWGd49jQZxLQn3V6wzMXDNK",
                "sP8rSbzHL4mDDYlHVQNsWCa97eDO8D8mM8HtrEUhknzQA89h8QC1wLfnM/T5PSjUtXtyBoMaH2dt",
                "bzQuIlRDtKUZ+9U9sT3Sw34uqrWxpMDJKH0uNSF75Op+nglmtdBYvF+6doUZq1imX0MDK25RxCNn",
                "LASp07U12TgyymwsWhOjfAtvbTbOia7/56oShNiszHXw/EmVJbXGcN+Uss7zmtGSvfFR3w7djgYe",
                "7Gr+IuTV3NOpYjl0batZM/3blv0gUkbMpOtUMBxvAUCmZanrmWHJJ0bCMIsuiALIq+BQ/gFcV8Qk",
                "JdhNCA7yO4yn2nciY+02sQ0xfqxkrCDa3pDZj7RWJzXMvSymUKHvRRkTegEO3NkQxlf8MA59DLau",
                "zwxaOtXGeaQnToIAcbscam1AIDGb2yTIbYSxlRIWL6vhFN6/nd8rTwd9BSvhZu863nzF+h9OlRRw",
                "vYC6m1B/LGkSOQye/rN6bdNacCg+tuhPJpSEQJtAaG7m3OJXdFFi5zAExolqQ6BMWoBuzWYhc0Yg",
                "6GukJwdqOc36ycQ2HjyW8E7cnDAjJbp+qBDW0euBeNI6XS9v24tKwhtELJTN5zPZXX8P3ctg0fWW",
                "0oHENrOri0OMFWB2ZLA74jbW0vVYoXUwUbdK65MGl/cE79jf5HncwNCOu+tdahF9fsh8/2Ex5p9h",
                "4AyOAuiVYh5D9+fIEvs9DfthSm/Uy/wjqdv8UrO/WttqMlfXahak03wULXfNQaCdteXTiO7V4u7D",
                "Zd8sfu/91YI3gfitxR2XLNoTwM36BIIzSlrVC9VyHUbcNe3Xu4CrpVqOPIIaX/ZKh9twe7vKyl62",
                "8TownDApbrZpODk2Eiu3Vpr6iIyEuKmkDU6EB9/hZctOMcg0lirXORqd0VXkxBItqLFC9OzyXBLy",
                "UHI0+pW6kfOKueqzoABmoD0VoxJo+MZJIXbjJrMByJT6zjZjrbRBwdTI0iAgvXd+MoAQrkBdN4iz",
                "LpxpL2ybgp1J3gHizSEwteLSFdQun3+eo79eaWB7k1vp7FcK58XzmkVa2AESxEbkPXtNAFhZQYjv",
                "jLpR/s2g4U1KdnS8llLKc5eqBiRnGkI6D5Hm8AbC0973ic3ZK27m0jrLvc6o90OHPEZotmVumR3r",
                "n6ykNqeQBIpeygWFIHgCRdYHevpOE5tykSaZDWjtblEv5HszwVfc\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
