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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ilW6",
                "mIOqSDy+xROyZbgvRQ==\",\"nonce\":\"r+VOxrLE1gc+c1nQ\",\"authTag\":\"ufKKJ1JibB/c4HYR",
                "N/DEZw==\",\"ciphertext\":\"TkCKg65WMx2Zyz87IS9ui7LiQQcj+sthSxn3094U+MZuOgN2CEaG",
                "StBjRTcc+XEgrBWeupfLQoPOMJniMYwBefS802QgCCEmkqS42Ai8yYwOOWrhtcz8GxiRWoRej/C6",
                "EZ5iKbWCABkxoLh6YQXj8xNcOibFxL5+GrFwUPvgZYgmiz3zggkXcXuljHr/AUjyLkLsNtiyRply",
                "iCRco5Nomg9OADCknc/PmhetH6iYkuP/Ro5xgJWEyOK/CRhCgHabGO2KKochGJhEH0jG6I0t9Qqt",
                "uuuYqA3HWkahe82UFxmWeCEttRr5vxiD2hjayErOVoP29HnDsIFBl5RaJ5SY4RGp+Q6hYNhmnbhj",
                "btN0ObwCtRgWlwKhWmCjs9NjJlMUdpgU64MZOuOwG/uKjhLjS/VUE3ecqK+YXofhThjdBvKTKTLJ",
                "G1FiRbBriu4KHON6EGQ5nDaxS7kbhChVktMHW/hMy80aE3rGv6M0JJnVbCCWd/w98/VLKFGjOGon",
                "gU/3py3qtDPzodER/cT2tW2rlAdQZle4ACSB7fteY6AUB3BR8ggk4PEDrplMuJh76VO/dQyAEjh2",
                "t+0kMu5P9LSoaH5vKzBx4f9eFfm6oVv8bL7HC0weGJO2My98xzNdgwnIY0pQXqTS8LTJqLYQF2fX",
                "dunTH6biSS4QcOBXpqQWpNprAxgesvsK+ZB0mZzuMKJLhHmMIQEBfmuXvRwo1RpKy3EA5CPdKsTy",
                "rEL6D6jTU8oGh8uK3OUQYsXPDIGThHBS51snst9NvnT68TnPQm8LaCQ1kz9+DfBmiCkSqHIIcl7E",
                "lsBAcnqX14vRRLKXbNm6byRm0YhH0+ShDWuKNuDqLIoFOWa1NCIUs7jlZTiXVYE+oBPy4JDmOK3l",
                "Pc2yBf4Fg9XkeT4DqNw1rUJrzdzcbbQeA/J3s4ntkfeo9fYthyfPhyGA3nbG2cJCZ35+wTRp3mFq",
                "m8mww22pvvgHUhNlEpiw/jxjLREaCk9T0sV2h8zxHOPN8TWETIJWXiZffc96Y/Pb6sy5wwpciGmC",
                "tXraji436sUlXqChHz9QwSgLWoJ+ybmmI0jsXVE6rLc7+dt99ZjDqkbsZQLN+queTVFpLI8u4efb",
                "gcIOC4bul44HFqJ9Yj3PpozUjwFk+Fw1+TDTHlepayuXxGOHWBd5mu054fpWKIx7UpTKms0dL5np",
                "MwzVmAYt1KNWEHKHj/p94STPdVJx69qjGKf+ORph23XJrpLdU4XvDAvQzG4FwxChShDisk4q8DdY",
                "3/PVUU7lTi4yGQiABnP8LKcDoe79IkqRBEB9ilVoYxOpHvTq2LyRQ9C217SV6oLWctLtit/k7MR0",
                "LgjM21k0uiy/GiSwVgozq1syk7JuuaRZjrehNr2andmAZbUuvJ2vDCHIdZ/Ufz5qK8Era08aHMIU",
                "0OkR1WRSFMPetJ7sz7AIq+VWFM1pyYaCY5N8R+Ws6NrhxCxrqGBFHu32yUtd3i9VaI9OcCx7ExkZ",
                "ZpMOSl5l7hfLvIgjHTv8MgaXjZI/57bpnnDeTJsvHe81aUFBvJ/Y7sIIKlmoLxh1tx2m4x6T0ZR9",
                "tj3OQsQaF2U7T4QHU/bdvkzty5WvyqJdgs0PDX+uc9M66d2ZxH65IC/82lTCQ3pd8BEsIpNpvBoW",
                "MvsenW/kXUacz+JIsb0HAY5BPK/lJEVDOOVD+Q1f4HRhP/smM1pSmDgIgyqddx4bCDsFDo3P9tKF",
                "jgvRbHG8Sre1i2GJz0/LHmSXokyloJ8GPzAnbLwRxGXtf6qLQgAyn9Zkxj0DhkvUKSapxWpPpeJI",
                "v1nILyZyQY70diDXy278m2QKF/lSj4uerugfyoYzMEwN4U4rflWYgkVvvbPbAV5wxnx5JR2YVqX6",
                "9gqNdU49NRhUht5Knvof0tL7VpNhiFpsY3/rM00hypiKsjDejcTWhA4MJRzhS9rhkygJqXfqMq3D",
                "TThTHTaJYKL1OZS7T4pmPL2xatj4pxL4JxdWuC+UI2KRAmJdggdZFwddn6AynWQbc5ZX66eg3Jo2",
                "8bXc/sAlOkzHxtaajjYof9TIDLwZ8p+NCB8VQAcreDj5ZEVWDhOCEpzK2H1B6OwhM/75hB/9IauV",
                "mjiaJxILjodL2kDsFOs8Y5PA7p6zvSOM83ZH2nGz1L6coHxQj1IA3ZDrELjYQQuq+vAQekRPVwPt",
                "FbdlcoY4nRd4WmTL0TKDwMd5kFwTVzGLVoZhmhp4baw+/AaCKQIfP4+vssw2S7jvCYyCN22v08ZB",
                "V1l8Anu7ycUX4UBB0hhAuO3SCdurSVXT5kJxJfonw/fVEJ4HsR89UhHpOTIvIAqNnRc9XcgwIhzV",
                "0K+QYTEy0sRWnSAjfmIhFQdfiack+pOYwY4BztFXY6cYnPZaciIfE9OosTivE8m5NquBlvydfpXK",
                "thFSwsjt76QD3KMg/ng9Kgcyx4tzt+dRW5ewsPuX28z1ncmsim4V8Dc4N1jIn+YOnMHQqzQ2lu+f",
                "T20dwp9W0JTo35WD4uFINCC8bkkE8NfBetINruKtN3Kqmz3137sdldUauaY8O4ASjsTGJMkb7ay7",
                "TLFSjtt8I5TVLVcLMJgIOitBodC3cygrSGGse/49X3mBvj1Y2SOqutXmizgQV6AJYnqb+a99ei4R",
                "7xjUwIUqP8eOaSMIptL4hM6aaFPgPxrULdu5jVmN5vZGQvp6TyxSakleeH56UaDZHjRHbo81zDFA",
                "S/5o3RNUBS2Lnh16k2WajtbnyaKtwfgbbWFDe1lB1ZhMIsIrrXcZBHXpe5NWPuknJmzbf+cqnZB+",
                "uFPYP7bzqcEgGlVfTs/ZYEjnZEdpeBvGm2DLSKGvCCzzXrOeVgzWi1GNv/uCqVEtWWcc27e3+8DA",
                "HHnfleB1puRmXwTzkstY0n+yz4foxB1OodWrAv8r4vZPfsscTo1qlpNR+tI1tn0zhC3S52IxGTJ9",
                "xZ4dBJ/yUvafyRsnXLTh0yo3uZj6xwdAwojm6tjKNhi0tyum8l3MfDHlpX5kqmz34zd4+e/LnqQM",
                "rrG0l9fOv6yvETam8fZW/ROFpJ467aLyDhbKvhhf6ASmiocRZ3/vWG6a/odZXMRf+AtfXdPdbpwY",
                "cB2nz9fI2R6fo8KCbF6HyGs0bsqJcZ2YEhLc8Tf2m6wcrt+7vdtxkraHSGoEXGF37UY250/voxuj",
                "sNT0fVHXMKBPD9KWvhel+rAgRDMbaU/iN2dDN9SQrZcXahSnfrAyiaiOw4yrwgJ2WiHvyp8D2qcW",
                "yUfx5e6Pajjykuq4Nb1sEq2yPbUA3wp92ZImFTtJzYOy62ZQHDhO1BzBfos09BnZfXk88mux8yvT",
                "hyQ3UF/C7I+H2Wla\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
