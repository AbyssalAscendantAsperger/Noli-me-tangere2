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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"N8ei",
                "GIzQ0l9PPLSa5jtriQ==\",\"nonce\":\"4prWAE2nPc8jz8G3\",\"authTag\":\"6zQhtD9zpnuO/uat",
                "ZdjBoA==\",\"ciphertext\":\"R3h8IViQEsCVpJqqXNEeD9lln6WDZ8stH2h8XPmstr5xdSyxH6ib",
                "P0GdNsPBsBFLD5W1vzNDBjR6xAiTS/3cfeDI6ntJgI2ytnL+6jyqlmtcACJGBe8a0cTj7P7TRLEQ",
                "Qdj2fQL1vHytP85jsFDa0m/7Rmw/gQvCQGePsYWj8otnsKuMuRWhQonTlZ+2cBRCNqY8UEbvkAa5",
                "egFjqffw3zfM9IameKrHC6lvx+Dl5bkCp6wpMh9Z4E1VRoDdHf0AOIzjL8c9P3JlKqCcymDaS2KY",
                "6rUEn+nNrSVQAkecdmuejpc+kpj1sIB8GM1ESmokhcn1MqkJd/DRXUczdPYVfF+O/viProhMGHRC",
                "MX7i3l3fiD1clYCLUCEtCae0bgAPRt0xZxR6YRIA1AwdsbAh+JJaHxqqG/kO7zDvTs1UcMWzu0uV",
                "VR6FSzAztYSl9kf0rTpucxUbVPK/G6jwrA523fTq1DYQORILYmFhPe7Ykw/TRPvLRegeFkqlUWuP",
                "EzefmLToFZiGH+0yBd/8HUFU6DWXwZ6IErI0qyY92E1/YMMhA228QgJhQNLoS1uBGIxYeKk+mQzw",
                "DV0wxHR5E5DRC868Jk4+xh7qpdgcw0KwylwOMnQIvEYdZ4DGBjeHEWwgfMvC5h35lkuKhurN2PU+",
                "Si6ESmWvdMHRy3wV7jGswOwpgvz4Xlfwe6yml5A/CxSpyujeDmlCfW/1my/2LCd0K4pxmRF/stXc",
                "zWEgtpvsrqXZxApsPTq7bSZIUJ2v7b0apj4E0eAsGjeRzpue+LzsJNjeF3B0MwO89F0TXRKpGbz1",
                "dYAH9107FJGpgqazKm03rta4ffcKf0qu6PWEKAT/oZxbEbYeVvNr1H4AGf8j8cdTPg6tGupIswOi",
                "8iJke1TqCRhw2ctivOAJiyQUL9ST5zyUdKRyPKjhYxXqcgvPXWMLCGGPqoo+aRt7PEoj9scvfVms",
                "yalOfhBbFaejc399SqY2nMJmYRJplj3l6LqBaHm86dIGbQl2SaulKLvcbr3OjXv9KJ5oDTL6HNOv",
                "yEGZIMZUfD58euabsFrEqN1EJMbzzfO4I/98WU0Loz4NpJfHZ/0uguw7jWADpb1kdHGQXgDb2TmS",
                "CZ4pXzZwmAzo/s6aAcuMvAk/XGKG+/sbug6nKMrGkxGVmSeMh+qjpQTKbm/jOZ19R6g5OKuesjsb",
                "Mjk+ZVVX/IlclXAs7vstkUlTFyvVbc7Zo3SjUJeZX5svR8RBK80/8AQIYotWrPKcQ8FYF/+kJkCP",
                "kp04JdL52iZ4ZU+TgonqzGtJw1WfglassgR1vgi1Z7XvES3NlbwWx0ZoS1e0xyX/XDdp+9wdsLqF",
                "2WleBDHAht0BN5+1F8aS3LGfkELeovMKH0dXo6u4eC6Slwuy5QHPwZbh+GWR4EDgVQUqHEJfCamH",
                "2LRXOkTgkCVC+gtI0qYo4DUrIN+DeACK8BuTjerkYtFAglOe2puwUBRX3umf/tbYsB5sVyzKlLXP",
                "oxnNLK7FpIEFe3bZu1fw1iIHd6LD3ja/SUG5JubDFnh5IP/LpUf6gxX7yhafwPkKt74kbBj8Vpfx",
                "6Nf3Q7AzDmOyvakzmkn2weT+bIhVanHF7ILhzcsN3HHAZiLG1rwChA/U6ScOZb0d5YiCfB2ijuuc",
                "MD+HhYfqZez37bobPKsQ1wSWcqPmUReu9GOpfZQ2\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
