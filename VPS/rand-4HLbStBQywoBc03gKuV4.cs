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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"64NS",
                "07GbJ1zAuJf6Fcp81Q==\",\"nonce\":\"GrAkz4xttBYmz+gs\",\"authTag\":\"pAG+x+k1cyHPPrBe",
                "RG6cNQ==\",\"ciphertext\":\"OBnqTsSAY77UmVaLfy1kBBPz8OkG0A5zq6FbNy3GlxNjMQBmDrV8",
                "/+HQaVXJ/IIFBb1T5h3CeG5ezTE9QANKyuu6FsgEvYh+p4ivY/hRyDPTzz3EYhPBenz3W1C8R257",
                "YBvjnhABs2DscWfBMkpXX4PudTFQ5CEFFj4666ChEThtdDr7itiwLtxb1JcAXxSUyCA5MA9l07j9",
                "MyM6Pa1opGOtNqd6ji2JxqfzL7bf4NVRummtw2Dn7hFWhdRkM4RphjOTNeQ2AYhaekNiZ3l6kbxk",
                "9AT0MlbG0rv1ywOBje9XjTpuP4gkOQGUgtum0JQyP1crSwbBb8JcUos4C8LaCufpc3nEyubUrC8t",
                "x5SXcvd4Dscy3II0D522AcXNynvOc/oRj/0d5qIfEUBc0txnPNzuYVYVFENYt4hEN4CFoy89n2nY",
                "rFnrxskOSfTYU8NEBFDD3c28pqyMHgx0eaHvtR6qbPShSoCKFq1pJawcHKdWch/LQWhL4CyW9T9S",
                "4SvgagxU7Yhq/oeCvdzg7HmAxUpUPihaK7Bo0tEzTOmKvhC1WBtfZYOCufM4T2C4PhfT7CA0Po8/",
                "Q05eN8ulY0Nemar9+b4dTqjz02gCllmbJgJeVZSuCub4LtmwMIZma7fYWtvayXOo0PkryF8GXXhd",
                "BI31YHVQ6Vbqjv9yLETE5K7nXlGa6yFR+W59u/qLOxHJ5MKQ0FU3v1IPCSYlISLqAxlI96lX0P/A",
                "AH8D22CRjpyYNJAOf+XNZD1FI2Chnj7lHqbnfLxxqZmkW6R3+giZkrAL2jEvKEoXGOW07gmXL+MD",
                "TwkX0yRwSuEuH1VxvFcXhBvK6FVriyFCHvcpSka8x/IHDTXOqgqwSg1o5aqGhy4jhjRZhAlSV8xC",
                "04Yj7BBhHTdj2CSh9aDbkZEgPz60GAcghT87Q4Sz2PBZ4VjB2jKGWKrqLF+2eobaMyXcnIhFeYid",
                "+byJIvuS1WTcYfnTGUFLndGdC+y1YlnUd3pRpuZhhbLBLNjCeuBhwGMIR30HWDnUM/Q1E1wV+GCt",
                "1qWyryzJ9P+0kknFZG7hOSc8v/1PO+aAca4MtUJaRCmnzvLSFjNfAI4rXUscJCOkSALKyBuafr0f",
                "8gysxStFFwkhUZxvcotw66dkvgA7hy+u6gkayO5YjB3yYO9vYjmKS0WLMnh9pl2SGZ1XXMDV1sWt",
                "tc6mWqYyuKwZefHCE4TF/vmQlp5pyO9R8N17ecMk0wclHYrAHrg89kfTs3wdtzwQ8jW5ygLZPoyQ",
                "gwUDqxMwTzlmUgCI5cogo9Oa1JgZoVQuJR9lSj4jgd5K51FrRxkkxoA3F8M4OpdLiAN1V/oC9kg1",
                "JCxhpOeI1itVKKP2GJgOzfXTa2Q68OikNqIXCIk+spch1bx//kUaLppaw6MqpK+C3vVc48LbIT4p",
                "xb1Eh1kc83KnR+ddS/XpJFeqQwuFMdy8m+lKEEdphePq4pdVT7g2LA7fBhZSHYGkMuOm7JXcLvK5",
                "bCbxOVYr37wxK3Fj7QOol4UmV+DrI15ZceOPg8Y22C9DRPANCbTf4DMq1jomm/PuKvbO5BsCu2tT",
                "5M+wz1jGhJ7PrE8WCbbVdd5/k0hSxHUFh86T0y8Xpx7FJ4Gec0P28tRvNKWx4/tOLIdZlvpuUsc1",
                "a9nt1QrXf/13MPIhF15sHrxvjExj9dzrdOFBbu6ajY3lQSdv6b3rJnVB3u1uRiLx/bAguQ5VXMC1",
                "NtAXll+I3dCPjhEEk7T8Q6eG+Ewo8OOhouegp5U2O/+A8XvGa6n8ZwiGPjeDFbppyD8uKryo0CmT",
                "9TrAVIWlRR2jydXRsxp82F2zmKXlFOoEMWNnJ+JGTYutvAP/qn1jSCiQWH+IuuAtc12nlOJmW+ku",
                "k3r1a3C/L9vYIR42bCodGlIHYE10ZtXbSA6OoydvXi9mk4ZyuANnbV9vJO3Qq53oSx5fJ3v15M7F",
                "5IgGqMiGALl+prCBXaOlKjELK+Yj0SxUxmmBzFCPegfqqXpTHuLjyHGxB3oU4Om1EZmqp9iWxfI+",
                "b/KWx2AYCQHd4pmkwK11NexXtaJxF/lEEtmRbFJj4q6SjBDkPHUXXyGO111ZzHUUt2buQOrQM+PX",
                "Ko37+EtHfHgtuaTP2JolAZuzJTtsRIMix41yjWhE7qT6H0C2Z31OPORstb18cFlIK26/WOdo5o5Z",
                "19Gqph8VB7qIJYL7KsF4SE2RJedCqebymBBCx3P+YKweRjJFh2Gvd3dJL1/sJqutyCtU9cVTR0/f",
                "gJI+NihVPH0gQN7OQidRvMFXhDY6oTcQM+EiWrZRt/AxMParrL6gLvi2F55uJ7N7bWDBQWsX2HV3",
                "46ShY51Xc5WfNiubEnxBoVQt6iRovubpxd4pSk9lHGMlsC0/htWLT0uU6UJFm/qHnE3igrP0TH4e",
                "iF/sGV7/vRp14SrGf0fHHcboGb9Bc4STqj1er+pup7JRPh6hv9GeYKIrrBspG1suIzogTYlWjvIz",
                "upmdYum8RueLcMEHImuJs01pXBPwTAadIk/BlM21WmvfWxT00TBXuWIIrnenPGDme0CHDBxcgHVy",
                "elpSmPYKNIfJEHrmNlbX1/2vYOToueOoh2/AaBoEPfIcSC2IZfPN4thUoHJGfXeTU0XSKp0RMruf",
                "LLaWfYKVwxmoHJci/7cOrhoftNlngRf9Pk8vQ6nLIHT/5xHesaJ1mxqFSdoQtWeAD0aS4sU/ELRs",
                "ERbVsHYbr2qZ7qN+8OVUKQDsrXugFMa20RM82Z2bLLQJKOiPaz9gzPmIMl6qXg5yTqkhjQFWILBd",
                "yrO6wzlju6/S3NDWWwD51un5BCzvdVhLJiEmgdREgwPMKaaHd/qGyYprnCDHZK7VrVhy8C40m1e7",
                "bnq2UiIHfHTOMF6sJu2GIoMGTi+LEYLbaleNeJkC0JO13St/zda160RC0MmU2eXudplTLyDWLVD7",
                "F+btzFHppBEr/t08tBfamE2K9qHaENoHPjVB/SnQ/NwEhq3zziZZKjQ4dTR5y6rbdZHNzlvW3zzM",
                "jwo4jHpthxX9GgqyD+5BLqt+40Juf5V9HsvfNmQ20bzqEiSfWFIDd+nwaywSG0ByfOUv5D+TKhlq",
                "ZtN8NlOa+493YLEuv5gxX+o83BS2da42GNWfOiJrU1uN8Tkfnpydf2jDtS+fTIDNSORDUHC1Ucgv",
                "tBEeTpY3nZ7wPliSVuvr8KcLE/PS1RkAUQKkuMgn6vbm7w/Kn0kFMj/69GBQCF7WxN8GlyJ3iqKr",
                "PMFwO+ex84AOPju5et21U9J8OYlgeqX85/pFvqRN1Bzhw6T8DF31kbkSWC876QNLJApXjBxX7Qkq",
                "2FYh52FZbj/dicBd3wVZI2/uHdRSS7pICZ9Iyncd68+sa08QPG06p2g4yuEZjODTkOlP7jJ4ahJ0",
                "Cdk77j0XbnszfJNih4CA/iAp3VNmXjqjJkX0LcY/KOT5o5X4O6F9ZxaUIGtAEFU000IfU1Ko3JQU",
                "5nUu92aOhV4n0E13RkGTlmwZ5xXU8Mr5Z713NAAaJcZY1K3OtNSWgNOC4lYT0aTw/H3ejk4i0lN1",
                "HssZxEwgBCexA1RypP8zCjg9UKf+wi3tQxjSMweYv6rRmGhgl/NUOmrf9d8qTMCNXo0LUHU3oPaH",
                "TBcQKZklXbmGosGrxGSmWLYTLmVH+wNKD7LIksiGsaXK3MjGypiNK6ebK4j+5MLpDb2oEadkOwh/",
                "0TSJuCKuQWgvr2WMyRM1oExjatJanmW2jKl6auc0xor++flZXaghEaZyfWOd8lpUVbfh8i2Hfg0W",
                "jPjFSmxDJiEODD99RWQ2V8vHvxSjS7vpEHoMBOsTBC7MzLNSGoImNJ7N14rLuYaVqJQeTD0nmoQ9",
                "8fdV070pTOAz+MCeMwdiiFgTC2k4Zz79wBlMDnlGt0DOWba2sFwgsOEeaSexNvxDmbeEsuiQNDT8",
                "Dmf4gdeTS6222Dg5kS815y4sGBms9KzB1rL4KHDEqJMdGGP6GgflE0cIC3zfLe4jlU4WKKORHvwX",
                "vZeQjoVzVfCiycu+cQPAXPooLbbVqxVyt+ndcNa+08KDDfPpvO5OBhciIorw6/kRJ27OxsOsZXZx",
                "0YHAApMtDtfOU4YefQMKJUF+hlR+cd+H7JaEreIiBsYbDYujSY7pXJ2ZUmG56rdyeMwJ1Hsgd0DV",
                "Rb2Nl2g1Dyeemm+mhIu1Ypppu2NYz2RsU4WPqwBeLACnok+XbPvtL2FY9yJgl3nRGeDVkQbqMzvE",
                "Tn9tNuLYX1BbUsS5RvSMGVs8RDTwwAbC86y/Xq4Hvvog4SAwSgIyud+2cez1D356IaO2OqGwhDEo",
                "XJIo1tD2xmUCtWmjTEs5o/bFqJe9+9X+vOEBPopTtMm6s7CpQTVDFYC4HQ2V+FWYZqGVoX+IEZ/V",
                "TlEkRzq9pmgINMxHMr5Pmi+jEmy5aOXC8lp+oyZ5pyF8q9/qPyTyppe/nfUwTQXO0JHYFRfbiXL0",
                "X69XFXGSVj16QIo2kUKcGxEoeuKPeyhpiJxRRgvomMZ7hmxsc+k0qAkHq2LhrXaB61jsHOWdx/xv",
                "6SoQ6gYvaXOa2sU9YelfhsD09hPnsyjfsOz2itXYAL509zE4UktLnJ/Zur5GjvWIHIWoJn9E7/f8",
                "7azAKVT1wfIEJG0vLV1tVg4nwMyfEHue29zJutfLAFQylEQEVNdprmph7fVBZ+KCJkhijJREZkZO",
                "BnwWPW8j3SDGGUN8qVRMgoK3X+/cLgVt1FmyME0VBKYKwHjNtJw431sclMMnWJyJznVTGM81l9De",
                "1xB/kqB01Yesg1fJXHGl8yduVXr4dbFP5mx1gra/DzvfqOI8sQxJOpoOgWkZjSUxFXeM1gkpAHia",
                "/b6K21fY9JlopITmNWgBrOjq/YMEmo17HEY/1lYbfHFIMX5aKWtasb9CsjrSf87eoI/NoH4eMPf/",
                "BSMhm7TQf6S34WLWEpjA5MDxGzUch8quTNHJAGtzL8M32taFAN2ZqTEGnvUzwvxWr40fqHSoeZoe",
                "GCWAlcGosp0slBmLii0e9Q3FiZp7n5qSHQ==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
