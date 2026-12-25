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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"sPrn",
                "2Lw/cBCvg1god79Vcg==\",\"nonce\":\"P67e5vsHyHQsCsmY\",\"authTag\":\"ybTmDZ6p7xh6VPx8",
                "D6KzFg==\",\"ciphertext\":\"qjB9eDCagxfoAG7PzEvPLuSxv0TbRaOgyebOC7auLMpckmc/58Qe",
                "wArE6zI1rTZMDJc72yULWnPj8rjZG7BsyAxVACEIkGruW4R9hTHc0DAsjQCA90IEZL4OvVYOLeMu",
                "PxtahmQeHiABZZG2SkiFOyzxhvdHBEr0QVodn7lb2lUmyyP9Z6ZlBePwoVWBqFyEzJ2dHm447FEz",
                "RJNID7eplRDtfmL2+J4CghjiTIs9VulK7cXAoYrAw28zh61v8En5/aJxS0BJ759Thmx3DXQjuvjH",
                "hi03SDrRMs50J3luMp3m+cVa/VJOgKO6NsUHeCyZeBlQi8CwU0WFxPWjnwbovcB6APok6P8auPqe",
                "BKK+8Xg1+yCnPv/N5C8+ppnkQrKNPwEH4ZjNj36D+kc2osUTUYCKJ/dGCmkxz4Vk39gBRx+IB1D7",
                "TsxyTZEga6Z3gNsXr/ts5dOi1FgfMy2okYe5ntn0e3OKFay9jf6BDzb6wQ+odQNAKadUy6TlXxcd",
                "lgYWPKEyPifaouueZ+fHofSFMrO4G4Ula9Qoy+t8icc22KcikE7qPpj3qrNiJ3WJoRGuM8argMtk",
                "ZeCx2+7msNH4q/RRG/syVutyUPqepElw2APvl1EN/eFo6bUW14ePfORuW5Mko00KihwNZFqdeF2h",
                "MxkayxrJiYrbQFj/CBIljgGhSuoFzkCDqD8GG/aa/jdqE0wG5+et0JwqabanINH7LQ9f8wi1G3Vu",
                "YzM5TOLvi5/+qOzqXmIGJ9ylH918TKNJ8JPlyA6/Qhwv8Q5oXc391brzb25BcmfmNl0NmCUQVBE+",
                "2+olu1nl4DiAlKFtBLbh/ft5VAT2xmPC71V9I5P1dv3/rUet6fuuW7YWylWeJXtW/wAvs5W3fxPb",
                "HW8GnIClMnANS67aOC4yCUxoVRzJo+VXls5BhHquDqXf/ns/0TILQqWKoQtbGAnlaGOAfTti8xRU",
                "S/TLsEBkH5h7+lCorfIHe1KggRgDjbYClzNFbqlPeyEyAPdqFBxU3vPa1l3h0F5q8/9IyC0NfhhZ",
                "+Q4apIzaMhRRO/x1fke73e0G3V9nnQfC12fZZoLIzQhNygRF4QSR1s5iLjBGmmbGDQqFjMUCKn/i",
                "G3PyvUPZ5lgv7E5NI4MwNUVRcSk5EWpkhpZMyWzKSY+gLZSw7cKlJPFfLOVqunLDyqWjjK1bU7Pe",
                "M4JwcYDvMeZupu2mllKWO51P3pu9dr1LgHMCaOxgHp+/Gr6gwFNYD8kzeevtYqVP4vPi9q15yt4I",
                "07CURe3xe2UYh6A+oWagob5mmpwBwa04GCMkBmKOcfDanl2wqGuUgHIazBeI3khx41hgPw6OZK0R",
                "3aFfnwdiBc4MbtrFzOJYZiPc8554yTBpXLGqfkqYBOZJZZwUXgo5eqldn7dgA6ZQQWhUK0LcHZ47",
                "Y3xPOBNJYVbXMD0X/d7Gr8E24OIIuN4FFVEJi6+ttYmpKKVxMSj71K0aOZCQnRRUCN+8pyUXoAQQ",
                "Dce0Q9Tm0NsGLBClXgjWH6nqONGRCXUJQI45mAw4b9uGmveNvZc0mqPHpN4VV1eqpgeiRMmLcurE",
                "J9OUsXzPGFaCZ104E8dW/hisn7lo7QWPBv0HlU2cX6vieh27axAyqYEtsrBO0gkZZcWhVgBa6ljA",
                "CGR06L4uibooMkDJwkr03mrd/1bAsvmU6S8puwxdi4+xmPuId440idBAthswPdtQ7BdCzkOXbb3m",
                "CXTN7GB8ERJIwaCVB4GghPmu252t7YaMITega1sjBW4cAkr/RiS91XnYajwxNPEcr1lcZvK9eHaL",
                "YPDKSfakYNrqCDr1ZQ0+6HqQOr2PUpYiSqKZHkeUjv9JgR1erNu7Wo0qJrQc9wzDwRlyMU9TDgML",
                "Dml1peqLMysT/9+d1+R21MJyAifmsOnWImeRemW34+s9CCoUWonThHs/bqXlPCu4BINmdTBw/KT/",
                "xurkImA4e4nydAQf7rSLNBcaSU3ujOPOlGoGs2JcTEzxxRtgojTcYThFhFAiDmrZVeca/TrylERw",
                "c/sev6zMO24fB/im6AkmTHIKgmbJ0mev3ayo2+16Qn7lqtYXBwfI606MS5fNXY4a7qKM4pbGzn92",
                "U0RKSpvhMoZgR17sc2PBvjXe6Y7ruef9WVSDUHPSFRyB2M4S5sV7fSBSf5xW0splfuXYUj5B5tqv",
                "xLldjncEqK429yUiGWj86hevQwAXbiOIuUmsOg/hchakdm7X0TwsJgaiedH6SYTXtJ7qD+EEoMjY",
                "y0fsBom2RNPQZYxno1pVg0wJwtCGfdyJ8sMa/5RxAElIPzxRPry0aOeTjKb1EkkjhdWJC2pYMkwx",
                "6zMDaUxO0U+jU67g87/KmpnS/5aPPsyP+kxOfXhVjxIG8V6nvWFBimRaLzxbTVbmgCjc45bxeIVH",
                "tSpYXeXCUw+Qbz3VLY3sT/sOz7rjDczj3syOWWLtUol2kn68cqCoDJ3p/IJwhx/drplEoKefDufu",
                "Pv3jn/QtCgLxr3YPVSulIefR2iO5ypbSoDPkXmMcA3o8uwuNZje65FFO/wak1Gnd9hYYn0WIZ7L8",
                "/R9GJpAkFQCveGW9H8AOeW7NGG04qY8fxp1k2YDPG07Wa80Lr8+afNTgjlbD3agzmgEYmEahr/+L",
                "b4Bt0hbuNKGEfWTEpOjtEEg/WQpgyUJpY4t7+Aep4FN/D5ED/Zw8HShLCuwBwtqJ1sM1fh6GDC64",
                "l6gCQCQWLv3YkzfW4EZUAvIEim+U67QlDvfa9W1ZmqCix61dU+BKID0aH4zt4OrHeRpJBSrSzLc4",
                "h9giQssu75luUL4HEgr0UoSZvk5INmi0lQQMNupCnK8JhGHhnxwJbYcPtRXR/lIzQB7QJP/acnXR",
                "mAuHIl3R0tzOE8gdULGAqWYYSv3zVQSAEvPQJLlEu8afUxJFjYNjjhb8dqDRAavftWbc9Ssei0o0",
                "AOFa9wUzVL/JgILL0l+bkGt5QVDcSAt0Zy+OD1CttWeKzB+2Fqxx3uY2/tSQ4qZpkpsCEGG/BPk2",
                "ZpEGsxxasdoRgDIyy5+JRT2gijVr3znm7AIkhmVZia8lpOh54yGYlj1zPDlmFuzSpCUC62yldAQU",
                "j8DppEPMbEFAahhANAIpmzKQwgcVxXpiuMvblia7R1NcH+u0zmJn9LfdHxxGfr2aRnuM/GCAbuwS",
                "6CPk8RrugdvjcN5Y8b3GnkBIjsBtHEqtIhaXLcz02esR451C/zhE9uzAOiXEcOQcN+ixheqfGMlO",
                "W7EApv5/fHqDw8wREDX9EaZN6fXPaswlkMr8DckDtqspXVtw40/kAxw1fNCRbzNVxbBAA5mUXam5",
                "bWw5hqYMfay47gWby4t1mcvVTfkdugbya2+ajF6uC6XaUXbguAnyCM4Xv/9Nz6UN2dn/XJLdtI7T",
                "qQ10fyOqdMdSYOAHGLQYXVMeeygEYE/zvmABJEobN8csAZ7LlBD4SKwFKZ4AytiiHID5ZhiuaZkc",
                "4KWfkyAP6PMMqN+dneaPfDwzaQ3jjqP7NXHQ0lNauBLqMcED3wHEMZrvuiooE12IclrekabWDaI2",
                "BmUTFgKiB/+2yuPxR2WQqnPfdBuj6Ty4Gw==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
