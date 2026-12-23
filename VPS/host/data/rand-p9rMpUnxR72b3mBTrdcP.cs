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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"NIkb",
                "r61DGCaz4gUIqAJX+A==\",\"nonce\":\"Pp4PAI1oRUOc6cpt\",\"authTag\":\"QEkFUv4KG3ZIra36",
                "S+CW+A==\",\"ciphertext\":\"eXgRULbVd40Xx7tY3E/Uu0ya0wuNDLfPvaJZLR4QusNEEfbr70iE",
                "faBtPlukz46hDcwQT9ei1EYkdGKLZrm9QRuxTpjSfgIOCknMu6z2cZ9Qyr9lxhL1sZCA65QJiLlf",
                "Qsf4E3ObGNa2zkmUTmpcrqkdgt24O5egWmb/I5f4RBMo3fev04U6e5V4WGXLQk1148Ue+V5FJ1LG",
                "j8u/fmIYXMdiV56ZYcVFyZNGQ5H8Da4ItzwELMg57fmTy0OAYUwfSn5V4bnFgZn4mB1Q1QLp8p2V",
                "wLZ9sfyzv4c/meQ1Gdd3aUjvlLldE7FunI0WbIBHQ8/TTse+U85HciMG9Lrvu6EejFz45hYyf4tJ",
                "OJLE+mY+Zttp/NXqYyPQ4eAcp1blBn/fk3BEJ3+CVoHY1d5aqiZJUhoSI2B+CcnjI5pCasatmWRS",
                "rqNeDA543sdOAgEStvTaeTVxAcrHgC0Bh+EUcQ8cIkZfbjE684e6EH2D4Szf6kkIVgrI9f7IxKNq",
                "02JTb32a68/RFtDbivyAlK0P4yV1X+FLTcO/BFPDu1Sw9k3yiqx5DMPCrw41j1neHOe40oH6ChL1",
                "5tHnFlaYSmbQmUAXCvy+4KwgzVsYnhIz3cp9aqRi+3etz+nVIlvZRKS5n9ymOYl2e+jGxa+D0jVU",
                "3qddPlnmaK8sfrUcIx9ybN1RxGyry1LQ4S411OCRSjKnve6Icg6GTuv2qTD7a75eMyCS5hPWuIyf",
                "ZzHEJBngMLg/YmBOW6m7qPZPDSrWGcrN4KZSF8hxrqid5ggGGCJSrGU1ZZnNbCNrYeFTrTiCTC+x",
                "425WUKRysy/Xd3nEUt8+AU7gug8AJ6HfuZIbij3yXd7o/ZfMqhUFGLsInGdieutqqDHs+epo11X2",
                "hu48cdENML9k+Cuo0j5/QlnFQ0aIjlv79raLHqrmg1bgQNoyCLSznPcWk3+UuFvUz6BbHPlnlH0a",
                "Cg+Tdz+73MY39U1BpyxA9BpDOO7ouvbSZeGWlZVvEREEpeghnq7t3dyJJctvdKXltaSD9XDo41gF",
                "J5y1YhmpOJ2gup19TIlI9nJ9oogspDD9BCn5IWidmXyJB1Bw5wHNWTHdgfcEwd3ZslEzbmQx3MU7",
                "rN44ywsdWB3wuKSpbBEtLMrncKFbUQ2dIMeDhTV/jR1gp/1w9RKGuiAMFAozm4iLXbfXK7VEHMbL",
                "bYIemY/3xrDBjfyD1lY6r6FtI8AwKzgF7Nz3Sb2PcSJEkU22Y7LpeQtbeABhYuhGvlsb4LqFuCT/",
                "IfbaOnAYUUKoXmisacS5t7k+u9lmEwdKnBJK7MHyNrkxOOEY4Enj9giyttbaik6BAO7Vp9Fu4/+n",
                "myoqokRa31Uv/q9C3Cm8ueD3pLERx3fRwYlv/5wi7FY+5PWwxuRfvxHDEYkAmdXx94fHezgq7JTX",
                "+sLfo+mhlfjx6L6ORYroQFbtPrT3tkX1cOZzMOO32Vv1lJpjROs7gv6ojwcFcH40lMcS/qdYUMir",
                "Q2SY6G2/Yj7nvSh7pn1e+gUOMUKo8hcXY3v8WQVghkadgF/RoQCTjBGkswh+NDQABZ7LDYGdNYwn",
                "ZWqBqbJfaTYShYdovyC712gH+awchGwXMPrMDyxqvxCP82+sCVevjgM9qUJ3K+YYX/4vYKIJ1Ar+",
                "SCN0/6qWaAb3I6dlw6qitFhf1K69dqqwtqWzSTwV+ucQpytIqo5E3+tvQm7VykLO2muvk1/zlKmF",
                "Rihm21ayfhf/kB+Kskdf/YHVokGsAAO1ezwQkXuUrdgngRRW5PgpAVpL7t84ISbX+XiUhn6zWbP6",
                "eDv+TgPoAQS1YQsyPonYZTP/Cya+pQLuF+++VJ9VzupS0mDbbWIXjQaGOoSwB2qB2Mk711mrO+H/",
                "iG4n7Hr/WI0ORyk07dLO34fh2vtfXveKZCwj038ot9D8bjY2u7nHtkEs0eWZzkeF34WZS9az16b5",
                "OFSuF0yfQ5YPb7CetNTSwdfA3x95/HTQIBUV1gpsEThrhG2H3KqDd5TGnKVOJkQ1QxybnV00KabW",
                "nDFV4mjYjFkTHh0wqqPf8Z7YTUOJpBipPtl68qSNrEH728NR+oiiUKrDUFaFyGAWxwHgzhN9wOPE",
                "on2pdzuksFxn+PF0pGGSJ/wfMMtfWQQK3GmV5mjCVZuO9MT8n8Z4LeYQtKM2Y46oh8aXSIc9vIr+",
                "pZo3WCoPbLN8I5jjAxbEHfSCrR+XiXqMqfzBBr0E3HwXDus6V7WTIoY4sBdRGzj7SJoJsvr80ZHe",
                "wXRRf035/eHryT8DSWF6EYKegUvJr9LruV+oOoTefubbWnZEP0Ep3ftHgLUDtMGvrMsBY7nIeKv9",
                "n1POc3s0gwvYWcaMxRXgJI1wjwRSGhoywR2it4745ImXuONPu5NjvFE9od26GvdaM1F1d+sIjBVJ",
                "WGXf/EZMu8AbOxGkAKfzBJfqvsTdm+v4i0SRCvLz40O44mUhJ7NftVj1daIp8JQPNVK3DZKOgsu5",
                "uipnJ3T31cCZ5SCzEH67PqRqvNLcoMMKcOGtqHFXA0DOwI6sVsarZduff5rpQygDcz8rguhuEewG",
                "sKUlT4kA4HbqypkwXS8vsonIOz5Q0Pfs72y1mWSORCZL\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
