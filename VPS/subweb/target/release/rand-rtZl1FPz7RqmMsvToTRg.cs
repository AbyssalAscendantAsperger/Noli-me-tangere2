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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"8Gpt",
                "6eF03FJA5g3TY8TT8A==\",\"nonce\":\"1BDman1Yr8Smqjty\",\"authTag\":\"7Bk4OY+XG7SK0O3K",
                "KHm4lg==\",\"ciphertext\":\"SZQ+gQtK1I70Tt2c7U/kSbXoTBodEEPei0e1ZXuuRbH4e231Vv5P",
                "cBQqvB0nG1/vRU5HRSZZW019heEhd8xGjTObEOmXPd/CnZ7Q3JZcshnyzUpue2ckTTNwt8mgbkRD",
                "4hgmOuZz88yifBiq2l/aHmqaXlyVujcegqzCTHK4u+kwCu5xiUoJ1NnKcGCq9EX/Dl6fw3AaWfJY",
                "Nw3fc9wHscUJ0VYCJ3DMiB2+1POAUwY/M74Zb1kCBYF/u8z6r7J4oyK24py6cCRpNACj2RiUm6NE",
                "yIfcJXrrXDDY6AVWP/D562Q74phUGIMrc9ttn4aWWb9qi7LiOPnshBaeZEnF7g0DoQpwCnfWbZaX",
                "KkkYQQTFZtWsBB4i+PyeSz5p3UM0zD5811SWcQG/AO2o2FpHfKH6WZYU+JggxmdwQb0al1rGbdTz",
                "l0RHbiGnz6nVGKdURrxBFNERLboQGxdIp9gPKwP22nXH3VYi6FlAcsbntSTL9PGlfukpFB3YRI2y",
                "Cz0dDqmqKQfa6s8zfWc1CAsEXdTUitEvXXDwKMZQ/Cv/QNR0xNHGT7wVFzbjUy9aJy5ofyjN1xMJ",
                "cXGzOfN9jh40ut+9HaFXM5sgQUJZP0hpgFoygJaZo67M04SIv8LRpMb2ZmhD0MnqrA8SvBx/UT0I",
                "M8+m6mWWBBpN9F7MkwgVCSg4ZIgGVfs3+I7d9nUmdSPys/G2mp7OzRekyWOBAW/Z3NlH8N/aYbRB",
                "KYFbrLfmjEh7lfLdrKxF1dcDxVTMXelQ3C3JEgPjDGkkG2yObVF9znTZsyqITxY3wVs+4ZTm0Xz1",
                "dguUvKtlVuLid8vUOFFy8GxY5WtofJRPEAfT3Nyr/bv1T2FQBhAc7X5ks/rUtcpwIw89wLeDJ/N5",
                "GabiInkmlSD39xaBMotVRhYxohH7vOPhBBis7Vw3abnbBorkkTK5/iFokj9GptgwfLgxEFGeSST4",
                "WM3kKZ37DQDm1k4zoTDFfHkAZwxR+uSUg5U8r4qa6dZMonkRAuEbiN1TGpIicSEPgpxCtMNxoqBP",
                "g1Yuyjf7jiU0UAkZ2jp+CjCb7rAr41eS8Q3Pbd5Sd//4igQlno17Hm/G3ngQIfRDKmA8F1nJ5NcT",
                "K7hHsNZ/qCz62UctxPvl3F+teSrZZ+TLXYfO1CxSF51ODXCc63l0pP/yAnFhwZ+LKYU7m1Xt8Xjh",
                "Kca8TSHQpPdtap/Sh1fqhBSPMM6C3SxNZFisMVhedVIdwEztkrZLpwIvB8G1pqWUfkQCcwy3FUnx",
                "fD7+jhmKz8yUsE6tZ0/tMiKiY+j9AH0mA8Shbbxz3ZR5L7VYhDv8pdLsxpirHvkKsBqY8VqjT7Kp",
                "Y1GSLoguLWeR1GVqSvQt4+BNKHVmu5oVK5FxO+DXnVNwUkh1pbNQxDKH9yDYM3xKEVEijSGDlJPr",
                "uMXXad60TVa8M+NwtxeAKCkEhEToacnavTBXVrCzFpIU25+uFnJ8oIVKfM89PbJ0BA7rWwW8bMfS",
                "Fg7LrRdAaNloEOqbWHH6DhTmedzc3xuyHx6e8j4BidhnD8TdY6xHgY91qV5xHfTXUG01eOFLg02o",
                "WlSEEQ6c6Q92QULCd9Mkvjenk1eG5ENtqqu6O1DdaFoHXu1ivRC94ifQov6/zes6iyxiPzP5I4X/",
                "G68i7nGyR+7w8JE4jwdXZN6q7KFQk/SYT6iHfb06MCJ+5KEtVnpSSyzrJQ2d6Bnj39ZEtcXNGbam",
                "Vzhke6vo3323G4g3aNF8tGA3YSeWWA7rNTEUUg2iMB6ZlqzCs7Qdy2iU544O+MpPCplD1m193dSm",
                "1SSOL+V6qMO1POO+ZoFwhP3vBkN9LUJnu24RAgIwjEzwvRteGRYbG3P69wIldEXqJFtfeKeVkave",
                "SQ7MR8x2A2EIWuOQ5NxV8L8stuIWsGk7BdsLVrKnfpLwv52EwObfSNL2hgP8g3WJPFpp8gsHVCZ3",
                "dIKhu1i4znERCSsi3JmzxO3RQgLFdAeLXr7yaNwZmnZiYGBNcCWeljcyZ/LhLenl+3dbxQq0Siuq",
                "jA1mizvCWvb+T1UfBsnqgRz9VZPaFxj3Jr5mvnP15ZJg93GPvQmIxpF48xBhdWK9uVEZXWblRNtT",
                "JppB2SqaCxT2LbbcuRsHJ4sCm1owXF3ORBLvKNV9tlVsHX+KdSFOBr7TjcR5HyNyb063/nmyhFu6",
                "gM8WVyYGaPnh3lbeaGSFD9T/tCbQGVCBnQM6diF6K31u/LD78WyNWRFHnbrOygPZ3rBYs/nfaqQQ",
                "S2d05tyn49db1pYqH6UFuZZgfHFX9G/tHaiRvM7VC/RqM8adUA2XassRA0Tcy8pGyscUiJGE3wNj",
                "relYnoDJO+XacDreDgOdlLQXUPQ4PtDW4LNfkCITSWpUn4g6/aBL5IL3IgBjNCd4OMFMMdZawVuA",
                "IXhQSwT+8OiB7aw4/exdskJfsHcRLO8JTljqARMDYiOw56ybNwp9JxadsRvm4T9vzd7oRRAVEziv",
                "fIV63qh+gYyoIGkx7hAfA8CHZYiBE/Vgb6HVuIW/wiEaSsjICRL4eeACMwJFHlU5YnHk7OHoCUPE",
                "NFQDnK1aU42Ra/5HFyAve3scHm50r+QWdGkpWfA/Le8iCEuGr91okB/AR6Xml8aoBYlT7zHYW55+",
                "oBjqqzb9zh7RW/i1knvmH46pZk2eF/wjuHkTwj7C3bREAPwesuD4JxXk3StGJ2WO7rYzSoYK4U3r",
                "FW8NPSmCGOqxtf9pMxpQoQkJHb9AbuOeRXWlfgWmUlEjRWRF541I5vxJgM5pg7HyMYLjNknb/5Ef",
                "pcR5EIRv0yJL7gYfkE/agc6wdkNdVcrn5AGCPAZya4f0mP9NqGtYebJ168d2jJDaWlPcNNekBGGE",
                "t8yDOEofgXzyaz/SBf89dDXR1C3ZNgGxOFB3eUNsJvUPhQf01ZAa9D/HJYcJaHx5zcN7QifuwWww",
                "RFnF12r0MIhEMMxIGb7Wa1YdliialL+tIYrvunCMsBBkcKMY5R8aOWXTJfbHV//UrqzuiKsI3d6G",
                "AyJsEkx9ZRAbbBDRbHReIRLfDyqtSIsu4G0IftwEfAKRTpYfG3+p/H7Jy58JcrpgFR8Owj1l79uc",
                "GG/Gl4/2YbQKeTh5HiPnbyQ1EilW9BwyDs7vACj3HRTD+ZpBg4uE/rVirVC1EZWlDb6wjdr0xAmJ",
                "hTHyR4RNGoHixdinRh2MqUhligDxOos53j9BtCiWul5QtCNWx9OKkA0JajkyEFbIn7Zo2TSnZq3h",
                "F17izizjBFR22aLMIuq94bB3Eh7wQU8ZV1kI1TZx8FSSMT7OGqbkPKsxMoRNoPX8tq78Nvm4abbL",
                "iuud6J4McLFVeh6ASVXhbpu0GFkgeKK7ugV8WGJDpwbDgHjklBtvLWo6nh925lAQ4vuX3dItmCcK",
                "L7+NvLrYfKeDk7750GkxR1RDDWbxJZ2/k9ytYZ1WP9wYNKw8VpmU7rCcGhqoF7kkTZf2l7UeNB69",
                "LpUYA7P3xqb5IApA90GJUNcGpuiFNLjP9uYwvDJUqqORn345fE0xz1uK9z51U1PpzeTcuQFlTbJ2",
                "3ufXgrKWG6tHxsuNK606lSArVP4+3X6zfqhvXF0QWvv8vv4Ahqfr963jVwgHagbhgGjMho2B8Xw+",
                "tJr7MIbLIpOtblbT307mbyTkd0iHud/h87jUx9jyn1MXnQnig/APFMGeRhYnyAk9kRR5aISL7Ptz",
                "8SxfwnmhxJQl/bNl+RUxWSTI6u/IIxh7WLYLj+g5Qz4ZUPQgjrkEoi9Qblu5JXWETcX/arFucHB9",
                "Xw/Rt5If/MH7D2bQi97elNhmPIAFUJAspTzuyqh+RJSdml8zr/XDJjw1lXuZDbBtGO+rZzW6cH4s",
                "BvofZNREFdMsR+HGiSXAYYXNS0wgg8aQwBJ4OtI5q/X6E/qPgvj6EWbBem01Eaw2PIj8HEvXM55o",
                "zK3WgU2MHuS/V8u2eGt9pfrT01Y7/bys0tvVkgwDwJ7u7FyyM49GLxtBH6JoaYkS9W5v8jONZv6H",
                "cq20wEjqqH6iTdJnW8w9xgjGKCzypQ28t+rOLMvjFDyLHYM4Zrw2vyShH8EMuQn58tczApZeJ3qM",
                "6q+GjRbaNk4BfQ0ECfUQS/srgeI7iltyO6zy9K708qBqugeJGIYvaTSLGwIEwNbFJipovwk5ymBX",
                "o7xS7Mzqrpf7/HmBGzS2nx7wsoLGS+ga1CbYOQ7EzYCEOKuEAkqrUnaO2l2whFxqM2stDj1r+KuT",
                "yvtfz6gTCiuc+UDx2iaL7q0q4HbVVZtnX6CUs7X3mgis0RfApapx1b7l0tUUHJLG/qSL7YngDxsl",
                "NLhG7rLLHoGMpKew9rB1Dlc48pZcnIS0G16xmF7sBjxDBbPTpOE5DmNygAt2TCxr/Q1QJTFSVja2",
                "0zthoMXZPRnk5ye2kUXsyKjkCcKUkNuazYM+81gD0JH/jO04hsQPo/ZqSYXZC2mb4JM4uZDJsVIE",
                "5wfM30B395BVOJ4NbSc2O9PHJs6FKZNnf3C9DyJ59hdHRQ5XOGZUZQYdT1MpC7v7kR8tGwoP+Kk3",
                "I26A6e7d4xeDaAP1gaJKcDf5pnPE\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
