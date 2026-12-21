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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"EFiz",
                "rqgvly77b6J5LRTs1Q==\",\"nonce\":\"DHf+sHs04Z0I431N\",\"authTag\":\"I9Gh4p3defhx0WMa",
                "yysicQ==\",\"ciphertext\":\"/bU7b4Ph08kTcqBkt+gB0yzIgU4n3KQczORHiV/ow6IMqL/HyxXu",
                "d1v//llqczEYzwYMDBPcLgclWJHO0FvYjgNQng/z4JV+V9hAnpS8Cq39i0JPnzkCEwgR7BPf3daN",
                "xYzZdh4RAB0ol3IEng7+JPKt5EdThg6rZlv7l3+FjohPTc6GbD2kaDRN/RiknLjqtxMRS7yNOlfs",
                "NTdgzBpkWCC+ncucPFQAL4RhHYQfHWBdJF7RM3cAi81QgFT0X6zmFAgbe3NRAc0YS4HGiHksd5hd",
                "Ouw6EW4FxET97WvWa8KzW+3O6N9xcIHJBnatbzl18YX63bd9Ny3U4ZJ30lMEsgrG7dlAJgsa80HV",
                "UEtps9Iy/dj6bndpI26zBQct2j5IEqV125DXnbsbo5DONz8HuJJV2EN7gu1tTHRgU6fBZMgpbqb4",
                "qdsL4SJTK2Qkt0TbLsuE4cawSuqN0+w6ZqoYnGi3Sg0NjGZ+6IdvFtLHVXA6Da8o7nJeocs0QBRo",
                "lIqGC4wkrDXzMqbNYcG0kCAcwb3o/VeoY3KpNktzF3z2g3UGVLyRjn05w/b36WWM6Q08HEcn7quM",
                "LIx5fhq1XUkr0LpvqYmyXALWUhCSXRb7oe95SSqygX2yY9eTh0TTbQYY4ckPu0OTxWLdZekrnrdG",
                "gjIjmULfAK7O2cKASWBPo/IKnU93FprH4ffME+lIyZ1GvdiNFT8UaSjfrMnJ3hS3ZvZ4ubX6j+HD",
                "UjiwnULdysW/ubFTJj4pMYHrUvRUoS7RiTvLkjHMr+HeQ7JdmLY0CnGQr0qv39oSoHiEIQxsB3Vi",
                "FVoSqxZrmlylcrlilynfgBGhwXjj5JKDp/DQ9Q8IqyS0pM5JwC4mjPRiZK1QosFaWVlab+dLxX08",
                "dzTz+qy/NdWwz4+23rahySYuECJuaek+ynk+7C5GnHxG7UdANyxoceDOvmuprTgRcNYb+Y5PF9RX",
                "fFO71XPHIDcXg5XqwiwCwG2U/ApZ3ojCXMvCVs0Ud0y+LwNqDPj6vfXNvHj/8L0Psd9XQW9opOUa",
                "jcGhL6ND8qtlaUNoJYTdetWll8bb8gf62l32Oe5exN1m7gsMBX52BPHvAuahI9b4fM6w0u224DNt",
                "joYjwKqjA0mqt5VfXvlIelX0WCoPh7lrMNLovg1CbaY7YTHR5sc0TAIoDp8avYYPTEhUMEarTsqp",
                "UDIlktVtJ+xWiyToA8g24S/GK7eQGG4K76jzOSu9wgVL+EBipx0epJ0iFfyzLPPdBoCXmIEHu5Ob",
                "ZpXK55EBEL4jWSIN4IVUwcaQHvYrIvzDbRdJS9sXmpZsH1vXztncR1Km/PaP9oX7TVqgpLiiaKND",
                "q4ZyuxqnG39EyRUPf1lFlVsmNn1YdbRbpx+1+VTzqVlzEc1gyT1Dt0ySzT3tAJzcIB30vaCITGhI",
                "iWF4P6e0DgWxhGRYpaZe54/ojik7wrOgM4Ceze8eSV9UcqLjZd0HYvOtHE47yUP2gYuAV1xAYcio",
                "Tu2oy9+IXvFYzrl5gpLG7Wzuqdz0tzGm2lTWZXEpz79v4rpuPCz7Xo2YNgoZMifjanCDL+hPVWYp",
                "3+qFNtqOgO9bdgYzHk5IrgRWAxc95wcdlC3mNs04FgkAU4eTPCFr4UgO5q+K2xZYV2sfcfqdtxy+",
                "SBS3DyxhBY30T/ogR1wFQv7JfgSCSBNpwnuxYrB5S/M2g5lUbCPdYrMQBJv9AMi92tkHETHF39NL",
                "SQqBbb+JIwsoefq8G1tH055ISphR+t0L3fjbIZNNnHV38gCvIqjQ2OyHYLQ3PvZQTl4RfGfoP2G5",
                "vSqEZjjGiO7onOd1qITkIQ2e1Bz/ZKqlTVVD/Zf+0Qp9tfFAG9PK0MzZiQWn2EF8pEc9lZPMPmow",
                "0kMIJOJ06ArxfjFcQnqbpERnFZHxRrGTpjN+AHouot0POgr2WxL6BCozw2NgrW0n63AjIw041Gm5",
                "2LL0bR2UC1U0DVYZ07mZgSwcFpT9XN9lSa6ESpuIoq72YVGxk3TD0HnFf5hvkeDgDmom4p0Y9Uvp",
                "DlyzGNyvGhju9d71jgZ/V40r6EiJW0IVoTDkht1aFuCm+eglXMC0dBFNxlseQzPgJkChdXNIpdFb",
                "XUMPeHJYv7dpe7mcxRi5cBf0ueh6aCE/0FPIf2J4x8P3r22Y8FnVDgAaQq+zDHsNT5nvO2EbP6Xx",
                "aGqMpUwfA2hmPbWw4NeFr4154h9rd7tXkx4S0dNR8M0dOWKK2wMZ3xMQ0dY7dL4bCPWhmw1hj9zl",
                "wMj9qec5aY+cyUXvJ5ps/2bhiHcVEPPvdZyYtZYGsoX76iucTP1t9Vwt+PL/4UMW4aaUZ5X53ZHH",
                "0xL+LvxSLC2mLi5fVvB3+c9aePLr0Q3lhzVV5AU5KMx+3hPJ2i6OxlgdtzddVaQA8IxvSbmUenzt",
                "7Zlnz96H9jM6W+GOl6DyOZMxRW/SOeGBVVUsKDaLrkkVDVcTIYLw6pMiDEcbpwrm7TZYi0RGuON+",
                "slJ9J9W5loyehIM0h9uLo7a10eovGUPTm2yiQFeLBWTH3xWecmtGh3bcuNO5iwVRg9tv+/Pdg3xa",
                "hoknKOYp7H6w/vZNmpNtvJkM3LtA2//hETMslq48f8K4m/kAYHcnbvTII5iWEPyDmVqt/QD1VKdz",
                "xv0APave6s32YJ7VK9lINpFMqhUer4RejYX5ST2CpPlxr6HA0Kh51caS2Tb9nwgTgFr7xi7900cg",
                "J95Gqyzv3q7iaCZQU8NYOdrOGR5vhdGTEJOfrYwndSgYTkj91GjzWQJhV8GfJRdahZnZPAhMDIlm",
                "+CZCge24+Vn5krI15qMYio84FLcYSXytyiX+g0vJmDJEnApsYaMzRDPFhyBFiSQYkFIgYc4WKGBo",
                "8wUuNETXfF0WZM/v19S2PJoij2Fc+TE7dVp1eB4ggNg66wbO7u/CR2fBMJ63QtdMYqR2dCefxydn",
                "iELyA3qC/A353avt7spIbiMVkV07cK1kI6jYoHQyg5xDY9/fJI0iot4VTXPdpSNpAVAM+bwWbZ0C",
                "QAzUweZ5ggnnDjHRfhStG7r2Zvxa6d6x1GKGcvYBfri77Fx4+JcYuOKFKBSRfP/4qMh9GPmV/3L0",
                "WW6J17HdjP+fHWTsiy7AI8Yvy4JEC0RE3prM0pcbDM77/sFhrBxajS6e1hQX4RBPQZnEl3G9oP4o",
                "V0T/Jr0wmzcd7l0V0llbGqi2z2/i51pqD84lpnfiDw0j5ykDbJIN6pwB7QUtWzsGcm9BS/oOylZE",
                "L5ZV6C4Kc+Xn8lwgubQkOtl8UXy0yZSGEXdQaPit8ADDbWXJ5QaqfyB3anwf+6y2pVwoNwT8MfAB",
                "9bO1eXocmZtXZWItJNQO2d2n04LsIiDFz73wpZL45eoKJkc/X+3aVD0ogZWAdIt0ojTNyEFZ1mVa",
                "QEtVF/SxCQ3RdAe6lX3s7MLfIE8XCu10lk8FoD7lpuulQisKQd9hWhwAF83kSrhNpUzh8ELBDusO",
                "3NAzvXbignCUXt2d1S7I9Lzy1w39PhG7IZgJ6exkhhWW3qSQIO+vtIfk5I+YiA+nJWV6MnR1Thp5",
                "asCxQljWggG+traZrxojp8ePWvSyRooSVj8VOF8uyIJ60TwSWZRyGsmDtWN0hnf0rS8dstWU2rvl",
                "fCgCwo3GrN1ejk6jt9XapvNQULDzvhF3ptM5HIF8OMch+52bjU4FEI1O+ArNEE0LMmn99MmTiqjj",
                "ybzRX/vTYBPOim3gp8ZO5Bq6OGK2ZOLGNvJ7gxSXsKvxMuvmCI5Uc9I7bg3qrq9QMb6oRTUrQBSe",
                "/O0L5NKAXm5pkBhcUQje32oS989vfqzB2A==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
