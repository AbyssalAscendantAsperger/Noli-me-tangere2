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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"+eaT",
                "nZ7YQGU6LmUMouYHrQ==\",\"nonce\":\"yutlAeY2zmLUFd0b\",\"authTag\":\"jj1P45WjhheglzTu",
                "W8g76g==\",\"ciphertext\":\"oSzMPecPLZHvYrg6xYZrXfpSU2xp0apQakG2ssNTbPxdSHYxIWu5",
                "m5idDFoTnNPHtu2FOBFwnQMGcnR9K19AlQfiassZzqeIfZflo/l3YkNT/7dDVXmbgJDPPB3lxwG9",
                "NC4Bkh0AquPph+0ljZlchT1ex0e+E9p84RGFyyQTbxLcTWAtxtoX630ZJv66eq2ZFmbyD7Qkrr6D",
                "OmkGIS7Ix/v4jVpt1RlVyRCzCONcwcbn59Jd2eKB2ammmfsVyQ5JBjM0tgRDGpXkS01fbIvMFOur",
                "kktE6b4Lcl+aWGAUPqIIqk86+neCWdX+SxR7GjD0pU4BnVnnp1i5ufwV7dXLIvGxCKSFFDRVXze9",
                "fsvs+ST+23kVMfcer6NISKXRJzfmQYnGPbJW7KOBh/8+EjdVtkrAVGN4e+T9qjcdZxBzag6lPJmH",
                "O3SYkaAeWWsg4io81YS8/Ph1fQM0Ba2nyIaLZhzuR45sNtJwOYwjg2KJzQ3eAOtwIRLh6hFx3Q19",
                "nvoh9a5XltJN/wExebJucu8W4Jli5g1+CpS8SCsK200Cgpvry60JYcniQx/lWqiKv+Uu5Snl3+T/",
                "FcYWCpCDVKYoOsIOpuV23zhq2bPUcTFLcZPfMs8zyQgKj/KdhMFRaALBxnd1yaotSDw3/5JnA0bp",
                "X7VhJKjEj3i1eWdCqcbZVSsT/M/nKMHsxQINHELqdJ2bcdWUo0vuyit+97FoUD4kLTjdXDutDYms",
                "F6SSS7MK3weFtwUDoAQ0LRYU+GD4S09HEXor+mvpcv3dXolXGHEamP4J5xvBx4BEE41Fnv1rLXLB",
                "iG3sf0Mf+I/idn0nrye3dRcJUs4cXQyX/hY0ZyuOM7FOnGas7az+z+4mUEZFqpryuFzWjlvXFOJa",
                "5/12t7ywJpNb95KqSr/cpHCz0ZVgNI5v3XqXDjsSMRMiQkPgcacmiGQCexxF59OeCyKg1KlrXpW+",
                "614engxkDau4nJH+M9m+p6m7qvpGl2SuPeZtCsKHkrSd1K7uEhe3ZvDXRn+J0Nzsl4VeqDsKMOc4",
                "Yxt/Iy2R51U6A+2UYAH8QCLDKZh3G1hxyDx3TFzec0CEXb/popenJd2rZmcpsmDR547y9x9IIaiM",
                "8zAuAPUW4uklkqiFPpPYnot9o3F0S+ZuJTjgTIkDUvTN2EKHqVTwkog+8sTWPCCb6ktknMOZG3zx",
                "Pqxr1yF7tWJVb/rajhy5j6e4C+pZD1MjB4Liwn+r7ve0dYpkKP3tZa8T/KZ4MEZ0tSEWHeMzUFDY",
                "/qNjKwT+lF1wOdHG1ZlmtZnOdjFVM8X9Jm8CLxnTspO35u0jmcv5iGwn44n6lRFQa5j7VCHv7yxL",
                "jrkiKJoVWFkOhJ+iiNnr+mxKYAHMiVVpNwFlX0KgxYnmCuD0WiW71j70o6kBhXqg7YeSRa4CoLA2",
                "i31hgbI5Lv7yRIFvdzjLTwMutGol8ZzXBxohWq6K+n8kF3njBvLAzlP8vwNIYmQMQsOHSllzPIdA",
                "5hElIbpZ5zYyRZFJ/qC+I7TcwXDUwd6V/NZ/LcuD0yGJ6at2CanNqIvFZwvgp54072oIcBi3kEJk",
                "ASLL7E9yDYyzdUI7cvLClI/ijwg6DHOZes+lSB5qtxyPqUuxsUAqwljMwR0z3mWXKCUvHtTuOHoM",
                "mTfqOkbkNNoZWKglQhLjlJt9c+UMVvUDjxyrjpWdPJWKmy3MpzuXjpaGu9hxa5kDQ24an29AbKqV",
                "UTVmol3yaiLC9JvI2VBXlvnfyui2uVmYDfInWsdzW/mwx2gvgO/6VVZ8G02u9DzKD/vml07tyFVY",
                "P4uDFS13/Gj4puK9+gbY+tdDkwJyny60koq05CR5X9Lq9NEmboVIca8n2l8c0b4KBjVJbC1nxtG4",
                "r6jUOnXp3OeHcjWRlwfLf9J9VHXDO2FVexlz57d4HIuzIm+vvr/f4UGVk/dXmJqbRz3asZ6e0zlT",
                "eGpUxohYNNDpWY3LZkOLwZqn8xv22C8lOPusOFRN2x5LGAbGE9MsiQxUhgRC3/8t3jEPscO8A5lT",
                "pOAFh4X717+5O/ioXtmtAQP6NAFndnujf6pji05hBLXPO97FmbltfgmI3e3KtghdxbwkdG8/qngA",
                "IIfCRuaeHHoSFtay/oCM7RbJwc+ISv1JlN6M52J+EcDrHTj6xvNs0IrYTDe33INo252Y8UHeXnGA",
                "h9iNYjx7lLk2WQPsPdIoWIjYIgV6EhDsljjUqLy4FMzu9zdTGBaHJxZsY3I5zqf1FHbRpLe68Jip",
                "7WiUp95LII3WgsEC3Ao3wx89okWjIyULoSQxY4moKy+9ve74e+4eph/oFKqDZTarZmzv8EgLf87J",
                "CXauMux0X1VLOzpr2F4O9QODhp0mg4ZCvX2SHlQG3UbV8ziXWqOYC0ghS6M=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
