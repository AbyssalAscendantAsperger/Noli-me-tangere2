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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"NjVn",
                "BrT4Vz6+kuZnOEGDBg==\",\"nonce\":\"4wx19hZX3c08Z+eh\",\"authTag\":\"/vL2z1WqM89SwBtX",
                "cyjaAg==\",\"ciphertext\":\"LxKfAdw7TFdiLXELuzo3CWrs3Yp2wki0aqRdNmZ4ZXAixrO0VOj5",
                "E//Y5oR685SBs9FLJj6rxaxouxeDWgplAedl9bRpl315qh9ReKzIjE0jajW9tanbLyY8r3bKKVCZ",
                "labcO6VNl3I/RWnkB55gUM42MKZrPnJf2badVpUJcI21x+PP05uMkprHWba+i7YNzcFORHivvzDg",
                "9bYCFthNj0YKfmc9hfjC8VPHAEgY38/iIPAy3EAN/VKSEhdQxrcXeSnY91ShNPyfgip2/qRXgS3f",
                "DoHHcHH/SK3Dcw8P/YbiQjoazkOpkWjSVwG6pN1ZLyakZdLpLrp1HoXJmAVbc107N2hoV2NlevFT",
                "al0jmm69Huf6pskstF7Qh+6OAWfxdkARmDtw0civKH3fKSVSVcDXOzaIiEqlZQWeM82DTIa5SIJI",
                "A6GY7iwBACJqGceka+4xXpTyImx/Uh67vs7jKV87sMSOxatb72FVZ016IBYsMzVNoKrqo8nwkhsb",
                "bG8hNxYF34R9PGrclmUe2t2iV5ypFOgANTE8fxzmeT0h9VT0TRSfB8+lb7wQQgu61BxAjHYL1rr2",
                "Qsz3D2SxnI2msd3dmcxO7iU1FcIpwo3s0ZKrn8gJ86Xwt9am3cpT3T0r3Zg52VaxHUOx4HTFtk5E",
                "+O8QetVSXTeZ7/Me9OiW9ICJugJvkyz/OwCEmIJCVl1V1dn4QT6JJJhr1o/uRnFRvXWiALNzWqij",
                "4EEGbEIZ2IU19gNKGdKLGToAhPLmrFFW0zpZaNJFJBPD5kVNChn28W5XE3oA2m8maznC5rvRDIpR",
                "oGf9wPWKZRebR/VruaP2QFvWVeMb1+be9Nlx0Lvpve7WuXQ4TZrJa7q4gMgRM27Ip3QRoYaEtPwM",
                "ZlE7dYqvGyRDqvCHlF80C72uarmaaRW7bWHDOcP8FbANw8cQR4qmlJ/tL8+U6oDXD5dCi++O4G7d",
                "bK/7FLS/ptQTNznsCk4qI7BuYi2+GrZinpDDPwVM4G54r5lVTDarG7GrGZPQnZo09Uw06+kaYK4q",
                "5CaT4w+z0OvEbWWpbAoHJ03/FYrUedXzwwsKEHr0ysorFbZhH60FT0GT4sOrYDsHbI0HILyAdVul",
                "UCAQxXjXkJ0mFdGYVcvSkKGAPwZ9xqo38xDqoMLTL4obaNgWl8qaf752Mm2UVQPbY/lXUNpNxbVZ",
                "vBCLqb4bJSmlYz85oA66nA4WPuSB0Jz0/nVY9Xz6R1JR8ZiYFBfTuW6GN+uxPGl+Fy4Rt3kio+kP",
                "Ug0NA4IFY4jqVJyAjQQ7U5lLWqi23jPtBN/7TkFANhWkXd3VysbRGmIoY7iY1fA8MZjAT02BZDM2",
                "6ZgVihsgGaIGOwf4NaitzHD1/O6g6EyydUB6FTk6kOsy1fVMSsA2tvPWD5V8/Ia/ElMnCclKuNYp",
                "pJPbYfq/qKKvmoH1lqqo2N5TWeDc2o7kbo9ssHBxKJVegYMeSh1qttUS3n0Beiwzl3OIzRnY1JEl",
                "4j+mUDfzohUFRJtVCdOUG5sNzdrT+GKIKPMobNt7HZmUOrjPKp+76oRTauB+v8Geq0owjO9BsqBx",
                "xcaYXKXjxb793mc9c/HiV4QHtgWa9bs8BXuysjDmwgRHYL+Pkjgh9UJ1XEr2zNpfxGoUjM/qnf4U",
                "SsT9EdRw2Gw0Y6ZOHvmMXbPDW+86hRKZxLCwL/YWr+xDwd5dz0ITYzxV0VnMRBft04gCFy/8bXSK",
                "CmsqRhHrXQz0u570PlfIWLdje4aA9GCjTQKM1RjiyZ1MKbSNgtJKYM9PO6cc0k/37LPH/MMxlq88",
                "vM9uZVxQXyJm2XOGJINyt00VbtCUh37bOFAdYIYcF6L4TWEmmkQic8j9y90jq5t7aMJwZMVl0UA7",
                "cx6DQLydDlSPaQYJ4k+2p1U3axdAoKv12juYYLNpH77R3wwW+7uQy6WVXBz/vsNb1divvtOtEsRq",
                "GNM6iw6gBTHTEzuh0TX0/ISVYig0U/zVyxX3QV8Q5xqZgfGsUVUk7plnKnthYU2WLwZ6+5CYPC/y",
                "sdUkQsvrYTprzdUS9xb7cxt06rMMl9S4sA4xWEuSkRZNY0gu2MlB9JptbiENkZRpjzga3MMiXxjo",
                "8yJegXO+E9PvCXHTsQXZolkPM3N/BnSh832Jz7b8tmb0br7QIRXq619eNn427tofQnQUyV81S6ss",
                "MF9E/8UbsdRg4s9zopfoQBRyvN4SDTxzTRzp+0O1A54bEGn/VKjcbMJ3OdGJ/gOrRWwETYkqHcZl",
                "O3tv3gjuQEfQITWxaMjUPwDqBsfF3D8mrTyV5NaIZSrQaCyPki0/KhUSfN6JhVmrCKAoyt7TxUR0",
                "r6D3SU8ADyXZoX/u1PlJSOWrqbSFwBSfN76CNzhBrZy8S45FgaMUeVfaGiXDGFf65VCPl8Lax2gV",
                "xMaL2n9F3HaASS/sN5cBzYq6cUckZ6rMEYqf60UbJa8kkm1NWDhak5Hd8bT1umsgpRE0ycxIo2HA",
                "U3wr//bIDk9vp/f6KgWynHGU\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
