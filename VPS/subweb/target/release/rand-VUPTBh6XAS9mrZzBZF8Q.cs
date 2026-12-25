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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Tm72",
                "Vl8VjgUbWVlaVFvaUQ==\",\"nonce\":\"f2pE/2dDdYETuH3e\",\"authTag\":\"q/NRkv9Nv8g18lQ+",
                "iymteg==\",\"ciphertext\":\"AMpnQge/4ofiiKr7GudJanMY8apYK2d5wh0DT5JCEiiGnQHAYZHJ",
                "eJ6TyziDFV5coUWcC98TKAsqlfe8oACsZOzmJdm8kw1RDeP+v2Aw6nPN3U5XpFMO9FyyhshOAR3j",
                "0enCg7wnMio12Tmjy7RqO4loxNzWby0xyldaJq3sruvDVcszMzIJeJcpRv+FG6IwlgZd7PBcDdAj",
                "T+sFPx9pkYVhwhiyqisBDofx9Mz3Gk+y0ZNo9tANXoVXL17hrWC+8sgRhvDeXj6LUUjALAqIxtiT",
                "9qh3ywIKDe+dyib+yXCu8naA+H46kFxwPkZtD8FobO6RKRUU/a5FSkIiMrA9KfQbCc5xpZpSu3iJ",
                "HLq8PPnCArx2VBjKgKYZvFhXadtwwcBm3EyrrCkT+DAZKK9MGmzD+AHt9dFMKHMIWKgL0745ht2q",
                "BdhQTeQpe6bMDfb/yTSuA0dzgDhq+V+Scfut8CAGmhVPKdh5ayMRKmYPHlzC+X8luZrm1FAYRoXX",
                "orgkfpBcRqBWiWgZK9jAx5LvQShcvIRHcspR/Ij7THaayOj9TifZTFr6bIYC96/gux4HhTRnkiyd",
                "M/8n/+nNMLeLvcKHilw5BAM7cdHNl3nzuOqbAhzzg4zz7dqiKdkhxqtxTZdcsUneZ9y5HIGBKghL",
                "DpZI1Nli528Og5yG7+XPeOO8IPhwuKVuN/EYz5bSxrQIbgsUrhdDIx5VkCC7nTTYE0qnvNcuUTwk",
                "p3wP49+V/CGAKWUc9bbfAt3hWjSHZM+RoKdCfhuaO+XHQ4VrDKOLbNg/zeVzmPbrmRnge0JQYerR",
                "rDiBXM+R7lcVzuY5vMxmQclcn0ZQEg/x5lpalBrA2Ywb9MyXNIy0vBEo8rr9s8OCsAnfihuCC0hS",
                "pBV45WLxoBe8xLSGMnpAMnOPa1uJ0RL9vtra7QuElEKo1gEMu1pgMUhyG4I7pi20AOSMdqQ2Nxoa",
                "XO6jMPjZgSRVmkx+sKddO7h0G2CLSfZ4LQcpAEeHVnRQtqUN1Xf43KDCZm4eKKRwOfmv+Q/E60fk",
                "+3NuRBwA5PRkglsWRmuawuTAXncW8EAInM+agYkrsBisf3AGMQOsz3PViNyOGmcDHFqbvgtH5Cw4",
                "pIq0/42el39wGkmOlm2ylSuQcF62zCbfAXBnx6aL3dNBmnZEWILWEH13RM3Qw23UTLZXKJo+4D4R",
                "+9NXzW6sO4EF65aodG1EJRMiQjyVynbzuPVsMNMda7TsZL3WbLjX2skwfMx8H+pgbLy8Cz40M/lq",
                "jCQ+v7pxu6N9p8eGGQlTdVZVMn9OM+rae+7MEwaVISU9U+s5CwmeQZ+WbnGE4tpekb/BH2alXKI5",
                "SXW7kYhMOHGOv+vZkASriT3rYFmSQpKtxKkSopoGTHLAunLndUziHqxaKpF7jyPcBwa2q3E0nyKf",
                "+uFVP6M7we7XQe9BWAwQR2Y0sKbX2ZJX1nP4IBXvLh+RUXILdCeGaw8E0584cMdsiCGVSi0v4e1I",
                "goCYLQTOO+LHjwhvQHoqn1YiV/Ocj12mo9eoToAnxIo9HgyVo6cLtAYjX7xXqVZChTOWhHUHI+RJ",
                "vSrTCQCuI4q6PEB2sITGQw4S32ixHSNy0bgNpUZhEwRu+3jdrvG53lzYyhfI4n7YDckmUGzv1iKw",
                "Cvbun9P9Q4not0pGXEkFSiUuy0V8wus8fUQY6ooKuXfNM22e8WdH7IU7l3QufY70SgX5I9pEA+vg",
                "J8OGHWX8EofoG0AWaZjQ4PEF3TYTUEnI8kniom3jiLBje+rgcRhscYwXcYrvzyf1sWOhRhxYPqig",
                "D+pcryRQIFQP7i1aS2hZgG54/BZE5zKgLj0rrdG1lqNls0Ezux3xnpSeRR11E+NWJetb0U73wqnq",
                "iHfZvWydflqE+keNfddqG59cdihYqRINtN1plSr3P4M0X37A9kimBlnm5b9iHfVNsqo2CE7PTpx7",
                "O/zTbK+ax0/3eSgbZ9RPyF7d/VCd1hLmWN8QMSQafEv6Ql+JMfqpOhO5Rd2kLhas5YFR7ZILjE6v",
                "pi1aLe5UMT9N93qbwE41gJC4A7MR0A/8tmKobDH7qoGDMwUvjeZEPsrbPvctc/EvNUbOoqtTArIR",
                "oLGNFKWETg/bv/296sOdMHmpH/Db2BeO3RMe528Xqb5m6kNJAQc/Msw0jemNnN6XuIkpmpmUAp40",
                "b4B/6SPdaQedX7UL5zeYnNbHkGLoHkz2AsdhvZ4pUfEcYH3ZNOjYHfjZ10sjRsty82jn7tzXVPVB",
                "cX/NXz5qzQq0ycUBD7Z7gRHZ/1z4UuVNyrJt3kaHUSbg9rLNTPY+qwIcJ8DuISckN+leJQCBLTJV",
                "GdBoZD+/bmXFuyfMnaR81HzBFSQinA/xmkCa7001HDS/KcJqSk+DrzlfQDXqmSVVgLu8J/n/Skwb",
                "JyuuBCSO1aN/chJGxGzpmRvP1jPYP9f86wlbdRvIwacmAvlzQzWZAAGaDfk1LegrFMRtTWYnqE61",
                "4acQZ+LyP7CBPVKbfegaNQwOE6U464UYkAfOG/zCWluZS3M22l7AGz0QptksSu+6+ELnv+fa8ZJt",
                "Wpr4SeU/4ezg+ZolC8NGnfsEjVUSAJyu6iuqCA82KYmfXKf+i1eKseyP1q383MEBJSwDEgvM3bOo",
                "vx4CIepvQX2nzLSdgBzN65slkJB1Xe6tY8hOpcW+Mn1yfnUJjGZ2SG8bbQnP5qR5Eb6mxj0VjiK4",
                "s4deD/HRSrEFDqgcRBe7+Ti3yoWqMYbp2rlMGDD+jWuIw0bJe1Vm9odvMMBYMNqAwszzXlIbBFls",
                "dLt6ofxHVf05QwfV6WscAJlVmGXJ+oUVZ2QTEij5/RV1+Nkbi074tyqpSSE1ds2SXr/ioI971jkM",
                "HfRDGW2sn2pfBaLU2ONfIKiA5X2+CAF/alo6hvW1dBlKkUuZn43w/zqs0suDb+b0vxgHnSd6m1uK",
                "n95L66NihHd5E7be8vRvOaOkWYVh9nTuEYUWOtJQHRblQ8TCGvnM96z7DUQgiPg7naP45cYRA6Nk",
                "g2M6QBpq+LOnTeDSkJANzlKhpFhtUQyVNZPaLbUeaEcDj5Le4Cd8OiocuyZjgQcqb46xiTdBNMYQ",
                "ttHzi1q2d4LVCeLLpBiqUHeM9APQZMDiixfNyfrjeSL0CK5rwVSsOwAzdSzGFfLu9igNDtwVKmmK",
                "9CqMc26E1uPrVRtjzFCtKzN9JMb+XlJY+MaxwppT3QINiK68T0cCg5Pz6SzX7T6Af4SGEASpCp7X",
                "na+RVQ/HvMd32/GeJJbrlfGEhFs6kQVTS6+jMKvIvGzQMJbh8LYPWgRqaswCsSgAwnKN0ymCmqGE",
                "nI0mfc2yXO+7JDiCn13Hb09wtsdQls3XWabjMU/IqZxIfxy3YMDIzb+XdOi/FQf4nOU7gaA0quP5",
                "8IQGlAV8FLqsTAImZLtIEe9+fO5vEgg8X4idd8wmlxjaN43l3sacA3fMbVMc527lhU1gF+Ai3uEe",
                "de7ig4Yvaz69lSLMTKaOyIyFlXp2Ir60qa/zVxHKEQ2VdlnLwBIauvhK+lcFI+J9edZTo4lrWDgU",
                "Kabj4f9OnL28Km8iD7K8xcpKmRUlXQihXXXMY/aWNVg9JsWfXyUs\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
