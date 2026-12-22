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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"UD5A",
                "ganagqKoQ5oFvEohpg==\",\"nonce\":\"1SB/DN9HjUblzBGN\",\"authTag\":\"/+uo3Ef/LD8Bdy1C",
                "7yV8Gg==\",\"ciphertext\":\"bY4vRtuMEX7Tou4d+pmwD4yvuGhnKQ/SlGQipAyDdbZ5LV0nAiZw",
                "opmOMO4gJlqxj4HPGO7V6kp+j0PP/VPpZNfJKwXtm0mONq17B/42YY0rzze6FxhYFNYzuERR+gGJ",
                "vJjSmttne+4u2/GJO09EVLFxR4wzEn/DKkHeNDWwU5y5P3EyG9RUbwRerQXFJzr4082B8erxSoWI",
                "GSnVeJpU2Vxjw4rX6HGcRdztQ8FL6M33KiiFQS0n+Iej7cSIEL/JbrcYxEFu7tSxaXTFZNUdk9Ir",
                "dN0EsYFRUAA6qZVOd5+7sLHmRMoM0PLMmeXt7YvoLVWVd1xocoRNlxrxKGrmo3LLpnk8sPIh+v03",
                "C5zs3vM8QlmM8Z0IW60D/CSCxhbGVl3hak05jxslfYaPGoB8QfWvWKnvnKUf5xQFDZatseWsQLYU",
                "7KwS1/iNjDyqsmb1dua0e8k0VQ/ucEeWbCXxg9BgLCFFuS25u6Dj6oaOUC5kjzwVewk54H+njYP1",
                "wqH7EdL4IDMK4ynPZGcNv+NvEj9VqElc5rfY5AakomREobHjRlSwDcYSR+DP0mX6ONKdcz8sUhw1",
                "HL+HdblFXQLbBVeonY1imqnXOYekp6+gSqwlexhULEuby2y/N4hnbeOJtpsgs85ovO8CJ7dtiuVx",
                "RXrnhwgSOHJEBdIYt5+SrI/qbNvY+iOETze0Jo4/xvrcfey9+ck+dFhpcVdk1YvPN9oVxrnfQcIP",
                "oaEMM04CJptf71F4cmVenFZiOWnw9H49cYS9jJAoFscsZ8C6gq5mV59s9lDBapm6JW7m/hk2Mo5Y",
                "R0TDfoL+HkiWTUfJKKHFiig0uYU2sG+abRHMfZoOrg+LxBGkXMgoOPBNShz81netbKnrUt8itVGD",
                "Vewsf3QcQGXI8IdvVmFDWWAvkafoUjY4cFjZkgeKZ1FnaBlM1gsD/ZGIrFg7/bmj4PJtzl0Azylh",
                "N+t02kpODlNbQUxZZvIsLkoSU9i1owaB5STlQFXe1GWtR6zSbX1UFu0m2QjV58+PAUQFL35vIQe7",
                "gBPQhML8JaUewkjCAOu3zDRoo7Qy5oDQykO+tcEdZ49KEjzeFUnfGG4W+ENrhywxPCxLrEt/x9u8",
                "CjrYmTdlACMK5T19Siaiaw8AoSmYqnJUPkr5zFWJO8Y7I4Xc3JlK9E4twkSD6VTQ+Hl/9V0KDyBL",
                "+KZeizqbNgv+EsaZPIvFPXztgyTb69CII73g4R3SvBA5RpTGb3WjSsuthariDGu5dEX817MxYYxi",
                "ta0gsQYSBG6ZYYYJbx21crNGOBr+Oh5LzWy/1UBgIiv56yqZJ82E4KNKb8HhlrKHkPCY9ScbaD0m",
                "mgy7JejBVVEZIhgLg/5bN7BFWVbj88h+vBhoPLhIWCfKlG1JGGejgH186XZLXXIWzt5/s8sckvZn",
                "u4D6fKTkcijS9vVKSwx7huKpw3QEIQf3vLzOKSn9YJlCUERMyMTIRxk+J+p8C9CZGiamhif/aitf",
                "VrKk0LxRa0FawMcWqIsbWlHyTTzlW/zRbXLR5Y9BnPi73rCFyOPgKwfDJ1m/ylFYiYStuLgqCNlZ",
                "7jIaE99fk/EUC8gcWmC8CpZJq8Tc8EO3lyUsE7NZcobHCHwKYc4IpOJ7Aby0O19U11zlnT3c5wDY",
                "CeiGH7mELZYG3YBWFV8vm+sucoR5ZNujWiNWhR5FpyIIPa62A/Xa1ckPcIyE5Ij/vTqS8QB1t0iK",
                "vvj/dLg+efKf89UYKG41ARgIhAy+0KJMap/+vQsyYRowOI6PIwabpwp3iTqZgfSgDZm3Ua4WyVpb",
                "qE6pBH87bYT2N5aAcYpOnrJT/iJeR9UQQh1vGwyUxFjLFNfNBPPJ1v2tHGpDDg3k89+3X85Tpkgr",
                "DNsgqT4GDQ/E74lRMQ65DnvRDWeezlsQg7DIcX2tOtsWUmGOXp6D+PbAEL0HD7oarNjE5jx9xzxg",
                "u1STttyexbYgq/7gAHiozo/Gmp07eC5EOZvDHV5nj9vTua20LfSYusAAcqhmdj5KTEJOb9pWmFeI",
                "m8iPEOL3BDWRJ7Kv5HIf7hy0+xgToiz303+fr7TWkHmx4sVSRN8IggfwLuGMgElCH1Vgh9oM49LG",
                "njSlkwRdlauILgNQvhJzhvJnWJjtJJUmfbsBbISGFXlbVLjCLsQdE+f0Km5381Vb0eSU9dwD+t7d",
                "Z1IFomAqR+ktaMACvtHWiUNDrnHCP7/eWD9TzDVOn1veQeLcMXcKmIQ2VxFGYikzGRnfYhw2CnZP",
                "OsSM5bD50YEPLG7++FD7L8UrV6REWdFST8eAmFNV16aIr4DenEMVybdMEgEe6U8z+dd1jdXoJzdG",
                "Z0y6Kq6gTRJZiZO3jLmwuUEVVwNmzOuIuIa89CzyfzqZfSrx\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
