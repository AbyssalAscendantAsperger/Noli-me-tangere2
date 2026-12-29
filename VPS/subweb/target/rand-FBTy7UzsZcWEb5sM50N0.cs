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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ZDmN",
                "k93cNRqRXnon6CvdTQ==\",\"nonce\":\"3fgYZqmahq4mv66g\",\"authTag\":\"kEqfk+T6SrZt96Zo",
                "wSPtLg==\",\"ciphertext\":\"FtssJb+aaBuIRCmG6af1mEblmkkUlYxYAM+AuYSAMzdbj9cSuJqI",
                "RvrZ5kcksHDyeVrJnexnmFee1nKdiP/hqD1TW6BK6uqiIa656bY9YtJvx5DhoW34x5FAs2ciNRSi",
                "tTNPMLeNn0EIo8aWwpwzpp8Ydllgw5vTlr/FsjO4Ui1jmj3AUDvNBY5TuvRaKvRf2KAKh2DMnm3I",
                "9WXdj+vicuYXrJ60hSYZZczS/xCd9C9J/UzonrxTU5GHs+ngLsXpHFoA9FAzu0MV6gjVHk/7JOsH",
                "CNqeN8Y3kNxOY9GDJ0r1g1VcaY3bQzwHoqmiakf2/bXcxwh7cV+YqUQF3GoS4yDujYa4lnZXq1Qj",
                "0VfrcE0uAIpA/FAeoTcPcVf2kdoIcUojc8EoR+0tlP2SZKZr2Hm1tWRJ7Sv+8cyFXu7cTsycYn4Y",
                "NbxkjkcbDGnbV5Y+HyM8WuJPp3LLheSyq6qG2IRqRGUAL5hzuMA4YbarS4P2AKpUUKAL0pOvbLdz",
                "K+r6WcHV0x6sK/BioyTZO6Evag/lzwIXvzjlB7T9zsPu2F6VGJULeGpRlD0Uz4QLJbPrm+sjAFsq",
                "iYu3wGNZhjlHSjmO4Gdex2QiLyjYRzoZjP034uiqXcPgb4uGDaGwhHcVhLDa3sZjDi9Jas2/tcB1",
                "kVdWp/K9hwkMZhd5Lpjne/6U0GDSc2aduvHlpQVSuuraILMj3aJ8Kyou9kpqbMzl2r1AL85p9pGS",
                "i44F6oaifZKfTP2Yo23jLLDD/B9OqfmmzLH4JKwwluuz3ToynErlYZ2WJ2CWBE1vSAL9Ue/Q9QUT",
                "6KZ5ti+JSbokdmAa5WV4yPk0pCf6Hev50qdSLxySvxJPkIe/JUVxs3WECC88YcmjL1+Qvmk194TU",
                "f+lRtKfAm/mESzZ4AgAYK+r1ieXpQ90Rdh1VujNOJTbYVL1nGzRbytZ4fx2+VJ3R/dBByHxXTYnf",
                "yV0ICBIqkGgTMrvGgRV14fxWAQelmlpWVgdT3pr9iXhDAmkKnXH2xFNfrWn+v2ZZ0GsYqWw2ThxV",
                "IblhTUrP3p1p+AuKFzBwEJuml+zaWJsfmjvMZ1sSQ7mC2WCEcukC01Lx2qgdm1Qnz0Qpb7/G6BPf",
                "rSMmuongyO2B1Os0BImwI2e9i7iev8Z+JbXgFHC0X1kUzpo0fAcwRJb3gVbaroUPeWGxvGxo4mPk",
                "3Pp2MBfJzgvuy94c0olIhqjSLsECrVVsdNoWwQeJIJIW4eCM3228prSYvbc7buBKK338DqNzEOtA",
                "G83zlaF5KZQmBKPFlZx/HyV34ojxyzBNuzENguwLMjIlC+TJ2zBw4WDkzBG5hwdrxsIhYt9pcUZv",
                "m+7CpsL+tDcykVgAntuGWCOM5R8noXAEovMARVMKObhCrb54mlu1lAhdvZvZMpyPmjoFjmIDxO2y",
                "fYY2i738YdZUOgpFk4MFaShHc6FWSsJaoDNCDIkF6f62HjU7arz4f7K5X+DTJlWMqBG19xxNuJjy",
                "ot7WMyreaYsCHB0NrTGWS5SOMyxJXgVp3t/GpxDUZnp7Ztekr/axndTtWPgwVRA+0idTXTJP+hRi",
                "bLp7OHt2uxjVDrDdz3IsdVVIdP2Tq8d4ZjCyHC+BL5Y+jc9RudpjtI8yhnMxeyvAqocw6+hL1/nA",
                "wdj3EIAgupI4WaKVpnUw8b5d7mkaIBR1Cn4Ym977H7TZqUxDQs2xE6WgQOIAzhd1w9bVoK1o0I+k",
                "E1HCOEkeZu09jdQJ+QOud2THatreleH+rNoTFfyWk2MIDB8sLveFEqFYeM6fD2EJeQMZAdTy6vk7",
                "EOlx7g0BRIgtP91070nDH8VDfAhExWTZb2a5J2Y6fNKI4R0M4HznJSc1RubtesWOD776pokGviSx",
                "AFqPHUzA0mpNwbTBsk3R3gDJWyDMdsmzzrEozntB6UsXnce6UT0owxS3mEGXuwfOzfGn/pfr+5NT",
                "+iN0X7rOOeZYuS/gYYW8aUiDbwr+dKQlxRXijUJ8rDIylqOwGnhk2qn3Pu6/4hTnm7Rv08oZ9W5F",
                "r0aHaQCFSxVkLmZbvAfZ6ccjMgcMDHi+KZIGzxBj7fNOsfZ8lrkDYzVWYQ3JGvbK3L0GHrznNXsQ",
                "Bf5vbvoZmzxewkkXmZdtBxdHYFDCAAUT+yxHApOrabOWyyG8A/8sZF79wwPPZqv+okd5rhYabLqj",
                "HHp5AtBjOnVl8Sor13U2uQx7fcz+nsqLmrqQIa0lwPiLoA6iMh7b7O8xB8wvy8CoFDhIOEviQ7YX",
                "gp1/Vv5hafJ8nTyJJ0NTJBIRa/CMe9KP1JUznD7BhFBh9M4awoKilAmAsHJbmCuK9dU40oKW8XP/",
                "c0BmmQ4DLG3cZHQsuTOtqBbYRvJdPxYplJ6VVD9RMiHbbqQoqOi5Wz2tgN6za+RdgNqnNkpXvOuX",
                "l9DwdMhiBVZNFZ+zm3uZkMF/aybYDopiQZ3gMmnqCe64BPq6lweiepYyjlsuvERZT3GMcgGQkrim",
                "VPc9ovlwjROVdUhKNsxxkZC0gwSbOhN/Gqg8Fr/VgqdYuCn1A1bWdTngpsSr+iZr+18iCdd0+n1E",
                "ZHdxugCMFf1dknmHBtYQlw4kbsVBMf0qnITqKqw1E/BIZgQ94VP2HFm7qID1OEdvMcdcsSJhui57",
                "+F4jRtNXFhVgnVzfEZ5YHgSL40EwIKlpCwqy7pmAUWOnwJ+u3qXZhyYgVHNyA6ggxZyCdVSMncvc",
                "GdLlK83NvIzoo9bwF2HkuoTgkcePK0lfwLNurRlaa1QWNnc3N0U2fNO+vCLzg31SunZgD7C1FD3V",
                "fA3RbLmh1hB9sBQZniRQnLHTeCdNpk/bHDuvJRe6AIUpAs92UWibWs6zbv45uHzdfbCLGuRpTnVI",
                "nj5JIv1RVBxd1sTOPaWamQZlkAvltzJGjGjnWuWbNr+T5mM5c8q4zB+DwOtmEsQkJgfPsF2Z9gZZ",
                "73XxYatHuNAi5sQ7exmHymaYnirBuSsHPVx72shvc54qGt/drUybN0OEqtQCaISdUXR+LsSNKm1x",
                "l9k3lcxL9rqqZ2d/9+WXtFUUIQRCvOEDTnQTFisiCDVe/FjdJnHT5mdtBWrLi20NmG7HqVmnzf7o",
                "FYd96uPEGXT4jm2W7T6V9mh/wUrlaRWOegApZbSu0w/lR1mqV6FIPMQh/zCgnKg1tHQUaFqNK1T9",
                "zH9jqygJRLAoR5JH1qZad4f2PI13XusLnfxQNRUPidNuF09dguwMdhN2OubszHUFKFjBk0VnVzKT",
                "viDheNyBaw8LsDs77HtHYytYJ5VG5VUJ1lT7TesFNAEjFvBInrtt8ho4uBYxofv7JWsqIkJviLxf",
                "3eNusXLPwISw0O2ELzE0YmXdnXynrUBamB67Z+5eQwmcOILQ03iwPops/a76i2XcS6A2heLT0uM5",
                "PMIiIJ5b/h4ZGFlT2OryBKy9iNraukHVja6eEMs4g3fYLYzatXYHuiVJlVCiPpOMBoU6yWfZoaVH",
                "jJ2Tzs2AMKdvpSFXnbkBc94ayim7hdsaX58UOr46BsvS7OpBVt1oc9EqHUAYdfUhjOC2Ugr0M76F",
                "9FzofU2hObFXkdkgsm8wE2lWXSqbWQVDFfjvljBRzUvtHd/aAN48Vh0EXvX6hTZG+hvBXGOx6p6I",
                "y4hUlVUpadudBz+RNkttkKhA6snrsaLqeBy+bsTDAh+0jk7MbKRuJEDb2ROG+ijeHHpY1eJ3UopT",
                "dE67N7P8vuTEbd+Qp5y3dipMIKk3Mc/bZaQj/hMvLbOc/6UxxkI6jqrezGs4QPVxiGz/Y7wQpj/x",
                "J+9sUHSWp3I+RNsfmQXGAmHLkeYD7ABKk6BgLjUcLDmPmQFw+EXY9wRyRm9TB4EyOZAjBUkBgSD9",
                "uVjXgcFrlkNrL+NWRP4BKJuJuZd7BceAlSCfHNGm80deyhghADtGxgONzWAOEBa7wkyGIb8qn4fy",
                "8PVuhe2ZSnxVuHcRYTB0N7nj2uQ8CCICVzpftmx4lMOS1lRC0Rpszqrlk6sfqaZc4BjTCefdWrKz",
                "ySKsnD7QQAbf0s1AHqczT4FJ029aoOTKby17m4dSmjFl/ReHCam5bK0uIKBYyqO+s2lUSXOpoQHR",
                "sOV1jnLW1lApbW2Fw4hbzxM5fiAmdAii8SgUn8RcutPQEGf1Z5Pq\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
