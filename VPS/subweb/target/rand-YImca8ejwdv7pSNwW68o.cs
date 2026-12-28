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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ELvj",
                "T4o+ANZtRUfDe1KAWw==\",\"nonce\":\"YW/cqvBIoLR85lsk\",\"authTag\":\"sI0Cy4jjURjqVab0",
                "O+BiVQ==\",\"ciphertext\":\"hSbx6sVUdwVkkIeOCrIQRYkvUo4wDkXHfB30zMJC+XYHe5Y9CNlz",
                "yGWOdNz+y/y1kFQYDv8Hwkum6qlkljc4yySpjaz5ooixcinTZFQHBwoAssdKO7mhIvBXOBcwF9SV",
                "kquqfTVzYmHUwnsESAm+yQ0tZCs57IWlCLlX3V9oJxGXl4N0FeeUHAEDOkMs3bkyk74rmRcZMCFE",
                "aUUip2pBpyX2nbFMUUKRX93l+efRh4/By8OSouvKvUoaBXAQsyTYTowwMZzSkixW3Z77WBtbEgo/",
                "CDpklZPa5I/ME5UC/tO4yc2JRTH4ipT5z+SUjpcU5XLUOvN8z2/A1DTgFV96CG7rsBlZ+0Ju0qkC",
                "V63UfVXyFSMQljDHy2UVKYqdf3K/CvBGqYubO2kzx8Qydpiv+6sBY+zanLokytwnDP0PWcrthDiv",
                "3d/xJNzHbF33UexD+cIvud71gUNumX79hjlT1qcsE30GemaR7eWLvmG6GkTuphKU4xJUSttbuDbq",
                "zGS1Jl3C9EHe1HZUr8iAog062kSkTqSdLThCSRyMA2dcjy7JOPn4VIE2pHjclMnxgl8HF3FGFciz",
                "AlY41JvVAnifL8cNNOjrJ9bkDhRQR8D69npR2wuk/MxkWcEtITmUjjiLG5Ts6Z8FbaizqqFSCVwa",
                "7W3j2sCKyviS75jQzoNTMVWYkJKbgEgUZeuY+NXrb+GbjVlAzB5ShoZyobInuDY51sAxwJjp09QS",
                "SbBBm9g3TTr6gi57sZOJyxoxH4P93adpVYizkZJ3wTx+U4IdF4oAixAaFxFfTgrM3SpOtvWqIDsv",
                "/vQe85+gJQQArxTY1q6KBBWZmaQTPLqPpFOPjtbpJln8MKaFk34MabyL8nBwOWWYt/AUqy78qltB",
                "/8fmTnOUb82jWM153fUW7Ake7OGc046+gKtfo/xjtBHVs3Ygk3+pRFsut4AFU+t7btNxi5uEDB4F",
                "Vmw1m0gedSgAwByFxgzsiFh/kdDb+1XIk3fPE5NbVhQ2SeLSN6Ev0WuilY4PaJ99Ps1Y98fQSQTI",
                "hIBwck+Uur6jwwDyU3VgoCfvGbLMN1rRAMyObtvdMtwMSpEA6bfTwOG1Uo5nMFp1f0Kx8war+dQ1",
                "aViBxPZG3bO/4DoWrIA3NDxqvMJ6hKT+zsgnLjIjNL1qrWlwKBnC/Q3mVZ9TPWm7M7SbXkB3O01N",
                "87ItSOEGpPJfmuBLp/E//NbyXSZ0qmM7CnSfAPPAdzxvh82eSS9P1APAFH6Qwx7HxzcxSh5q+bgF",
                "Id9KZuLsscSQVrngeshca84kUIenttpMOn6MQf4a7vQfgy2v+4Y05jDKsOUC0aW9zgqNFHy0AnRv",
                "er5FVW0HimMAX2UhHRGSRGZuu/8JLYFSZI61o7gHZ99HBk291yTBjUvoXhlvDPqv6hf6GR6mgPcu",
                "/kzbQaOYCVFhd0xFgwdT1VzK5e0B8kVVsXYks+VvGVgHqdk1EGD5AIEyu5Wp4z8S498Q4YK7MjVc",
                "xdYQHnZHJrloZRaR9NAf3oYWXqFZzroFKmDa20ECxoQWV4U5+IP7X6UsbEdh+gvC0MXphWunNZu6",
                "uZieO9TySSNXiE8a7hHiryOTEup2PTt4B7sPXKYIBC3/SUxNBZl/3xGZxaSFwzTv+8d/uDX/jTpF",
                "DQ+6rNXYvC48Cg6AjnZ+OdPQ7mdbwcakPORm16a3w4VdBO2PXnmbLFzzvJ+Gq9OqJalKykdi+S7c",
                "tbExwC1GsobujeX6ZDaMLvhrPir4WjTA3PYaDZrryZhi8ZBioQL1bFX5TaRVKVEtf1QEnUf3l4Nu",
                "RcyqpaDUzKi7oo06ve8bVZ/EaOznXL8QnKvsz47Q6OKXcd7DcdgAkr8hEgRtoOD0JVNRieVLzbqY",
                "oyw7jg/jPt3hjn3cnWTbI6s29lGUiUkYHHZDh21GOruBOVIcy9QL41FyR2wad7Dj+NzvWAEpZSA8",
                "ttFDfRqDnRTpktiAV3DIR60PBqdxex0Ck9/6pOlYogBuo1khsIwGY8Bto2XrnETTdQFEBp0D8CG5",
                "pNa3/0SHpdxcRPCvd3BTuuj3fYtPBm0ZmRxQJ8Pv3iHAR0pz6Jj22uA/RWhjYOJ7q99QCiJMyRlO",
                "Xt0naIuAKvXRPVugF9qkUHz8kc8bU8t+4EEENGLSxsHkaaYtrgF53dUWxQCTfCPxY8/ZE5kzw/CK",
                "z5cIYTRVIS5C5k9zC9sdonR3IyUUsgCHXKHuoHVzJ4BdBpVeGtHR5mo6BDLSpmfa3sNYIwHXZ0dJ",
                "CjZzV3AV6C1BMDKR4v70YeS5fMthEbS9EV5SlAHFg842SHTdkqBTmZSpForadBYMnnoJftvGAQnW",
                "Cn9CTp0vquqWuBT1Bzln3XIkJpjpMXx1t3HZr9734ZONbDvD2SB3FYmn3elsJSdzxsIhOjevHTDy",
                "viw8YzAng9Pvsco/I95ZJfv3xf3ZYnSCTiGn9ii8q27njr2vpgT+1f1QjpeK8inYThA8GRdsOC9+",
                "eIaUyWuhcdzyQ1TQerOYlK3k84Db2wdYWS9zZL1akfRnvYLm8+9GAtt5hWC/8SBXXf2D1h3k7kpR",
                "5yjn/j/ryME7D8qoDk95O8nm2g0JLnf8nitBkY2vvEJvddv3yeixMfStb5EY9grFOl2eja5Ti1rt",
                "FVmT3+boH2piuNXezXzdPOY9yPHXfsPusKPFJZKw9FMaWAwx/6DaEHJTz43s5zLS/aI9+0dYFyDS",
                "hXOD8A8l+/3xBx8P+8nvq212k3bOm1R1ef/MrtrmA7tAL2vCOQDXKt/Tt/P+gLeYabI62pP31Rj+",
                "9Z+4JlVWvjGHflbEMFAMDkcO/1oF1z2YdsZqUT/auTIfRx4qSfo+JqHSbNauel8XY2kIUIKc/KPK",
                "JMVYr8pWg24WVO4/HGUfOXBszWORISaN3EvfIPHANNQ4Ayr5Qanrvu+zXCzintfALApF++aX0yZ0",
                "YjTFW/3k5wRlkcmwfdJZFgyhtfENwk3D9VYaAk7QiSnKRGkOBI465j30G68imUzgFRqbMStTSSn5",
                "nU1+ScfcgTwGJtrU+EJ9HwJSIF/QBRm2lyqPAthxnlC/QHV0NKcWv9y+TKT7MkUodYGwWodcp5dA",
                "FQ/T0Lgob0mevPEmopQLb0ezky2l/eVmKUCplY2ZAEVVUgjmXr9f0xaPVLBS6i9kIMEfy1gBrzZQ",
                "wb7gKBqPLbJFY1X0TJQ2IcR45ThCT5kD09lVvZuxk9nGAK1oCSSW3Ct7BjGysq3MmVkNtZiJY1fY",
                "KueWDkzOq8F0ECBWtixskJNtLQmSuhu9yWN8DIzXRHRRA8bH2Gcx22Uw2m8qN8VJHQUUBVkk2MtS",
                "WKI98BDQprH4jz2Z/Z7uuS5DI0HPEEvBSBFqBXajVU0CIVj9PAtw77wzv4iwuAoGx/d6ssLlu48E",
                "GbZCt2D3SUspOuOo21Ow9XvpU9zhRgq7zt/nqmo2GlNqzJx8Z9DR+6ZkfStBQquCLd7VbJUQnbcP",
                "zr1Rdl065CHNQ1HukiJs79gWbErm2z39J/5M6mH1lsbZMqYnIBxMc2m5q2tl6rI9r2y54gco1xz7",
                "lJiVFkF7hOFc1xvkVwKd8ApIlElSuw8c9+9K0+LmnZsN0p/6UGGtOvNShJnC2dYFTqre6AuFzqCs",
                "B7mXK/LujGTtuGyOgA3/kqIeNRPWc6kurUNgADRnbjYWfHzjYO9hnATWG3Me3xpV32sL4GesiXn/",
                "bFEbi75bQbSB0AC72OHdCkXrweWRey10rPj+4VFLMW+Ui3/iBF1Nqd4ZccgFbPI2SS3XQz0By+Lf",
                "posAxyfZP2VxyPZxYHQBSnAULE2wNXuFE7Kukb4kf8GqlVr4embf3/AP5aOsWL5RvfgjmmBTJtPC",
                "8Q0GQZqGVxNIiSsY65REB32BR1E7RUU24vGfe13S3H0k+JwRZh5xTpo2NRAdfbMQpdTyWjEyXkvg",
                "lwGnXQgwDZrBt/hz1P/HC8dJSkqGRFuKS4LMlQ51fx0JlgGDnHR7TawgXB0mFrbkCaLxG6qumcDV",
                "slJ6yniaZ5tgTDojEpMW4YTCccEcfWdevRj3FvmFSTJBrUYFccDmzsjUs6LktnmeqDT0AWxIPx3p",
                "lE0IastA8EounVF3PcKleYC13//woeg3+r0W3ssRzwt+yrt3HYyRHJn0QyROXn9Mj39nsKOzCD8W",
                "KAkAflHNDiCK63YMZtB2qaNWykGJydl0D/cwm1ZH4/raoNfBWyr95ga6yW4gvwvuzDpCOilCVu6Q",
                "JTjQmFuDhgXK/ovIab/cb2/Hc+R394PHQ2divANLYiaQz6KbsKNMPSicdKNs0Sc1CMfgaBaG1Ugs",
                "+gELX0etONbkad/SuFzDw+cgg45NlAnSOqOyi2P+bbPIDcTjbI+qjhoW6LAx8/5pti5lQdM+byrp",
                "vpbMCXx8fS3dlLvhHvXl7oYzg7VmDpE4e0Zr9tb7eNtx/9GQ2SnK4ZLfPKbq9OI0NMusimJ4qmX0",
                "4lCU4h5GCG1wK9zkQBpQ4YB3aWEKN6TErBfx4tizX4mZCrioes7n+cT1/VLK0n/2bFGBia4H0H1X",
                "GY33tP962BX7ZDKmfQ5vSJr2RTvNVQkj8zSvn858SOVz0ml3YL3skxJ/rVYFQrrlaAxTqBzWJY4k",
                "b8vfGLnckvlZTqZMQujGoQQFbXzy3yrah4RlQe4xAhkzTOCdQ+GMYBYMlghIh/BaBMBPiX5hUFkq",
                "j/NvjRavJ0ALr4tiri7TqziIJLBk2fAn6eIjPfWmWnPJqI9CfdCgfW5zME7bn9rby9exoItMP9H4",
                "I0PL2YpSVvcFF5Q+dvYtc0wt518sVxuYtok5lZfVzmJDxaMWUD9DCGsDJr1mI+MpazzJ/Ud48Jg1",
                "cEoaYXOBMDnPnUUpeAk=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
