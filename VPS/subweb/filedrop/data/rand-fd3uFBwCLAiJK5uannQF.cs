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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"v6DX",
                "Mh258ggWx8C4m94qvg==\",\"nonce\":\"/MjMa+mH/u9lTd0i\",\"authTag\":\"KCVWx7GDbRlRjZmn",
                "tNgxjA==\",\"ciphertext\":\"YPp1wJfSJ9nrytlKM4FwNkMWgqzchcsljek8fbKVncX2N5AQWeUO",
                "panE1iOLqgqaD3ocytumhs2C1w0AEzN6THlu3UoGnt0Z4b7IiDvVZjFwNL46a6dr7Ae3EJpzj+Ya",
                "oriiZnZZb6BT9mBC2DWwyoJaJJkMi6p0uAmUasQovZ5Yzg1kwrB7glPPn3q7c0/aWvxbQLwUAp0W",
                "WNK1pDxaR6KXtoVbk4Ry5cDyqVr20sOgPRiqfTRjWfKuoSJnhiOsy2r0YpUIXc0SrvvgIXpLI88w",
                "wKfsbc74OYO5bMnUNlIdaGWZcADEc75YqmYJNJCaK4d3cx1fWNsLjITN54cELzLCue6javTdHeuN",
                "xmaGoIzBcZd9SkFIxrof+z6IHSXITNIGxgnBr/1twC4cen5wkFALXT+8dD+y+z2gmhwSarAME5Jz",
                "UOBmVqvHo3T6rBuwrM+X9Yx0pvNIM4DFhbEGgcBQd9SZaHwwhG/tlgeo6OPTaJ9ideM3nep5vjx9",
                "TuhPHssNBJQ2cIR18+JDh4RYdqHtbVWC8b+2ZZThX4JOCIFm1pFxocved29Dbc7vu5cJBzixLkXe",
                "VBrhaRjtFPfYaYpmwSZY3wEhsdtWg6/zmaXpMH5eWQi5O5zHqQf3x/GiknceOIjF5/XRXCXHKo4y",
                "WTaVBN8085ROIvDM69OtBqQHM4inB2EMAUrfP0oG1Y3kWgZwcFJRUZsxZeej60bwcO/RJazS9KLa",
                "Ppkg7YQiId0VJqeKbP/oriKD8FqQ6LB0+CV/QeinGse6G2jTu0bGCtwMzaLvSvns7yo2cmMF66+S",
                "A9n46EaEi5zfxWbWVgveepTPNn+1DQf1PzMYCo/lYMMEoW08SUPFSx7nUpdzlKqYz4f5d4j6UPn8",
                "ZT6g7Rbesm9MEFtUUpWXIWmhVB11G9KlJykFzY2m47wE/VCtldyC7G20LwCYWz0eqRXtMKQkMES0",
                "/7HrzbkksbOIlZfMlOm36W8Yz65Z41pYVgXwv2kIy6C7d1jcB7otrDgwFjdWF2s4Fb+JgwAtJAq/",
                "OvSZhCk86ZI4ATKqoLt7OQGunO7jdwGfe4IV50qBmiUHIRTK4mioYEc+7eCHda+9Fao7PfKhMxdr",
                "uRc7bgv3Ip+6s97i4soM+hBQs46QsJcjgmnNWXXmHZDVO+dBakxjL5YCX/OtHdzufJUpcd2Glnvt",
                "ksT7LYt4tMfihQ+K5f0J/oh6T7Pn++NRL+TIRSPbststLS/ueS6XPjqed9WCOjg=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
