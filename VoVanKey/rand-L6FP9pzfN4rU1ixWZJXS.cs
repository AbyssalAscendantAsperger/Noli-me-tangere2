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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"5hAj",
                "NmHdbRDbSnf+y76Bsg==\",\"nonce\":\"2yPFPYRCZLUijO/A\",\"authTag\":\"vaEbmKS3FaJxNWUt",
                "352yuw==\",\"ciphertext\":\"efeC7JtXT0q4Xu6NOyCHFxi0Gz5JSYhVuLMnHpzq5j5111ARotRh",
                "TFAuqC7qGBGFRW/rH6+KJv0OptqXJW7X4aeh/Pa8BDNHuuVmNTrLO8v62vBlfANpWdbT0amD4/+5",
                "PlsArkuAOpdZEnhRgaEXSga93J/IRY37z0rcktfPD3hyuYO9xcU0pxMktBuspMAXNHZG3lJI1/rn",
                "XRe9nLiy0NmIHltXIPGx5Fr+gB5TAo5ewRkHgPSN1vMLox3DT/EF7wLViUJZ7JFJ5SDsM4u8g4Lf",
                "gFe70D3MCUZiyJ2PMkB+ctCUyOG8SFi1kcuRpH/tmEW8fBWd8l53oGmyD66Q3YIU6GKv8U4lqWdi",
                "MkcNMipxkMy463F+4hNQ9HkrN07yAHD0Vn1AOAYQnDN1kgppv/QWn8CG9sW7CZMpG8tHswpfvyZo",
                "TShkSFzIvepm2HDkrEVCEQ2QOsb1OWnOTc4IOvc4q9XMJUMFdQHN1isMts9YGVLVBiLjoN1nQ9Td",
                "14+pELjpCQSy3stndngVE19eWflfz8tBvs0wy0jiymjEaIpF642C1JXmqmRD3UUQgy1T98FFyK+C",
                "VHPNmIwMemsLZgZ8eRA0C7ldifBVh2RQArdeOFlqN/GpJs+eDL+VgF7wVvnALalBKJog+cSUo+Al",
                "4oEuRFmDAAbGH41LeeoxTA3Glt3aC2dZtSlAes3vs3lYyCeGRdgcqkGqWc0EseN6HAt/tL4vojEG",
                "IHixRDq3WWMkV0LFn42Pl8QswyFgkX/BKO1pNcUlx9N5eHwtbWm8dpE+dP8IiFOvbBFDYnnj+y/T",
                "xTJvjUWYRx4Cig9LMneyhPkTDCZla3V62ivhPglQq5PfGrCA8PBCRrHrz++ZabaWdWjm6tWFmQDP",
                "Fc20JuWgO2GvAR65QioMZ9C7VCFpXp063CTfoC7rV4NfDFXZ+hj7tk5IjSCa7ATUqQxPlXClsb7f",
                "JPfahDxEXivQ1zJM4ina6tQiSwerxc0/adE6gDCCE+VKzJ87/6jrRyP9uSu6txw8H7kwvRgY7zSo",
                "ELXDrhNGcd9SKVxS5lajiAyYWSEO/B71FeXnLuIYNJWqtGhs53DNB5w3gIAN3e5sNVGDsdPpyrcr",
                "Wm21HQZwHdmW9dOLoHDVUkhRU0kUGmpguR2bZMWCXpFjoV++GHOkfonLliuJIB1juEpZev0m7qw+",
                "mf+3VrFmdlv/xsTmjh0gzS0DHcCMpUs2/vOWNtZUqySHeAB1+mMSPM+mGDJhq5VersWtb0jTLXAN",
                "HLSzVr3v+WVFRJPmaaJvaIEKKtDw1T5PS1z7GpGEqdxep5GMgwQKTLwAq6azKKJzGiz7HGVK9ncz",
                "sWRSOD6iq+FRSE7AcimSgbgSb5DaKpPxoZ56jHoaYtTi5W/XOZDhePF2Hf65eJNbScI7mviQUgOv",
                "Onls/lz+tVhvr66CjbrZ5XOq7k84MnNevFtqaGt82RvxAEPzSWEm23paPQHv3wVC43rVAA8rYogk",
                "T2gpT1bpAS3xXodIEofB5/uoI5zpXAQDV6yOXUu9hS6b+WROrnprNwk3o8MNfVjJMsxqp2kSJduf",
                "3ES4HGDol9RA2cL4z1JRHe1BuMdL5XsJerNGgjcxvXl6iNmXwUf1o7aJFERaT20ygnuWPFtxTHkC",
                "na8oklEAdXXklG8JEjrsd9UN3VnLRhY3haIDV5qza0Txnf9fOOarcbBAQu933G3tGyl2qOJixF5N",
                "qeTKkUr35ev1HkfDazksPbY1RgtrV0usof7FmOHB9AKwyGlUIcBS5SKwWy+GDIgpVc4NqrCRZ6gA",
                "YOWzl7FYBC96x5RK5Y7FhnVbg+izKFTCgPoWFiEtO/6o2tVOAUQGWMPL4ibP2idEFhNZZbtyFqk0",
                "o+5MI3O5PLOlYcnSaqvpYcxrpU0cYZRT2yDWKX3DIRhGCpzyZPxG62OhplpbJ1ykGK94TwL9hbLw",
                "0lNgqq2XBrPwL6g4Wwt9ORgAa6n1awLGBynqUQFtIdMPF2Wwe+QfG2/AuSDgf/g4AHv4XjAlz4Gi",
                "qOVPV/vj3vXtbodx2A4aHKBG3xhuKP7t9csHNT+yeFDc0/kZoQaIelbBGqDxJEnn+efecGlFd6eZ",
                "j6+Qa3r8AY2r00dSQJ42P0HxKmgVLRgw1fGH+gvVPwka1wrO/tUuqGNQLVmvFOMv5SWwc5jQ7oCK",
                "nXVTtrQHCjKOR74H6gnxvDR1AZ3RLdqc3TUiJJXyhjADODhQ2mwTj6Si+Tue71F+XBI8394jaWSv",
                "E0fWqFzZ8ZzO4Yqui4i+25LcRVcDvLjypmJYLv11LhQVeAZU183YYJj3t14R7KpYNQCffCVoogzy",
                "JlFagIliocove5/5a9eW9S1VzypT1ndGHT8QmMcKsy/GYsG7sJ42rNXkatVoLlC4kRVTYMFIAXTr",
                "YP+8iY/HByxNuUQH94T3Q1NOaNHMcdB1brRivVsXJb/M7OEyCD7z+B+n0s7UkU1q0uoPSMhdyXqZ",
                "9Ebh1nBQspgPpHfD52dyD1mVSwDS2F+q8HbBGu/gngt32mhWZBtzUdue7XWlrl+wrLIa+oxj/l7r",
                "aM2VUm1aNE3V8wBKfjboGkt90TuCUu/5AFy/LlfjWk8WII/t0W9KvgYnkBBaAlsqsr8njRpxe2B4",
                "19bigMaxtBuHOKG0BTufPasvnTvqDEId+9GF1/lfpmz68EcGtaTNMQ6EMT+3ccbL2gQbmAaDdqoJ",
                "qeRg5vcpY2EmKY61eI2Yrfeiyp2KJGnlR+8ECmAIGdP3A5S+tk/l9NXWP1vHivOrPd4sQo5uJzFq",
                "whuBZuUU8XDU1szwPMYJhcy1CxbcLhyHswzD4CAa9YnQR67za0cEv22mn+W/Sjm12vqA1UAjGkB2",
                "V5ERIVo0yLYI5NUrQfHTg7V+axKmD7YMq5NikjX4Yn7L29jLmwSny3ElDYn4Lh3CzU9Wp4i7golx",
                "ibMuaHLqEeydoHgnAUuaAp9JY0nyTa3TSZ/cRyjhnuTqJb23Sn/y0Q57TWxUtA1fNiSA8Fdf6CPe",
                "16FFO7DlsQrkQYT7yK4TYFEaJbzZ/Hyukp2IYSDbQ6OCVkj7CtDoPqtSDpe9NGfw9+bxKF44J6Lc",
                "VXKKu31TLbTg9dCOYI0DdR8rUIPaU3PIEFYC908E5OlOf4o3Z/h65c/ATrHVuJWmhpQdyi63yvo4",
                "xM6nw+LfvvaSqZNWN8zVdAgY5736MsuPrKaHAub7gF14TyhFAN+2HxOWH1PLI4D9xjM4N2gQUu61",
                "hht4H7L7rQI4TpsjvPMl7T9u4UM4E/vp/ExMnG3e6ynaCnUBiNeGSJXyqv/EBYm9NNNgYTcKVWy8",
                "lJAazIqEjyaNA6BtzU0ThYHMph1YqmedWDU/4NFRAVWDKVYLwxz1a5imPKq1wSJSGs76i14VybsZ",
                "1KZxIeUYEjwsHH4z5XsxybimZJwIa8EL/TPx45YlDHjVuBv11XHOyYLKHRzhRFwtNsrL8itoUMkq",
                "uypKCFjeduP39LjylpWkgseq5+eBkbiHm8qQ764f2ye/ir+l+Sxy8rbYJMQsTTo/FJkl7DxizHMd",
                "DerJCZdFXvRgzvQRN/ynSiMSn6dFSLgFGz+AsU7eg9oovbYoTWrNq4DHcvMMtaEN8hcY9tWvsNaV",
                "v61HaQNYn5+hfIAfDwGHMpVjcyR8PP0QI3IzHJecKAOfOL5J4hOkOHKJhk9DkH8d4/QukYH4YRnM",
                "gai+pSW3mgTaxoWYeSo2VOUfhHI5Vzm0IsAjShoDeZLJ4lGQe/FN5IjkC0SB3T7NG1xKLoG7Rqp/",
                "ve+4gwz3sJj7iI5M9YfUt0fCdRElW9tnP7GOqnVsWX6TUfcXGg8DH5oQw50A6Xjffr9svrSt3En/",
                "A+zmTnlq5E98cLA46HYdDeJxhAtE5g0bSBowado+eqynL+GYxrSCmZur/ONXn8Ih+nUJA0ip0JXt",
                "1ugMWll//T4QAEgF+uB26MBtf+KDzEGWrvvXFKx8bL4k2Vlprzmo9mzpZyCoB0x21R6/sqDH/J/m",
                "He/oA+WKrBHJBtuVqGDKpmWdl/gnCJsfgKRO8EY3ghZCdHacDGHlHWTUIq+2+TlplMUxoyD+HyKR",
                "qNXF5vrBGBYIzUYvmBixVhFyZhKvkFxuP2jnmxW56gNDG23ssMcSSgD25FL8wKXE+oeIaiK2Powp",
                "ycp9NeJ7hiE496ahPJ5mdS2bRENKIyOKMK5O9UzxhnFGa461nVunagLJMjEGkPylXAftdvdDym/C",
                "BKIki3xn+0024eN5vVuDtyceTQr+B3YQS4S8sDy0J34FEqYwJ5WSlZ+6fbgSFRCFmGnTHttb3MjV",
                "fhyRbNkUySIqvCS2xUHSZKrgGiswszjMoEmSeOEj57lBDHrdzwRYZ0YdR3TmRbUX0bk60Ojtsob8",
                "ddckAfOM7llYzqSJLHMQfR0qeu9eZZ+wcs9tZ3pbPEU5oadlXkSWbTBspTiDIEW5jRIwIwI4YmBV",
                "9iK2C1zUVx6x09JUqAKVGXXs4vCgDo18GbWH7zY//StNn228BzagbKMVHMEBqYc4Ju3wDg0agfcB",
                "srZareHlCdY5QAF7P0XxtBZUZk/weeyQPp4lcBTPL2ZAoZ4r65q6J0k+8TSRgvhfRf1lxxMliq9w",
                "Jn2Hkn1GgqGG3S/X8UCBR9kgaYyvECglDCofOSKpPuT+3mznLFyKOwCpPHO4vhq1XpRdO0TKxLEk",
                "651Hq5qRan7ek5P+fdk/ryRLdYsU2AMWFL3nRIxGBOnAzaSEMBmfAin+SzqjuV5vNEraAE25GjOF",
                "N5iYwKo/eId1ZevH92BfFbjMt9dy4db1dEpVNgdMsJoWt3NwhI5ETTDuscMJQK0Nh4QGzAeDZA==",
                "\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
