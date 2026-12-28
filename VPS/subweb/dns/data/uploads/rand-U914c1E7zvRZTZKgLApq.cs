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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"4lDH",
                "8wZtH5NA4rpuuTwDhg==\",\"nonce\":\"wuH3XQHRucA4Vj3T\",\"authTag\":\"87lh54OKGnsZ9zpg",
                "i3i7/w==\",\"ciphertext\":\"Cs6DpkWJbOW05L8u4PmE4Nkc8I2nbgO1Uu1YduCMeDDiSeDr77Kn",
                "OSbH2/4BJbwarYX0zpv98yte0ImM6E5WxXsZrRUuIggobZ5fOccb5qaq75fZXVvDPWMocxO3ODBl",
                "Yes09hNFIYu4KkoJv+VZKms16gnf1fjh9yP/+b9vIuwNV3q8wBwu2bokpfm12Lvw4+zXuVm2AHRx",
                "OOzRxGYZcPG8uzYugjrqEvhDVmkfGZF1BtwWEZPuNqteJvwfwR6+1ck5/pYVjAjUVdhNB6XZvckg",
                "w0t8KAejDYLwKn2wQiqGzGgmphRzjftBQ0jgf3HbG91MCyFlhOXWb3z2gJAlTS/vLI4oEfHqmMfQ",
                "lWYat+Ii8pY2l1maQ1PemdjlFy7JbvaCLIj4v6F4L0l9niLVI51d1KFbTm1AzapC5FCqLiORl8NS",
                "XHwi+x1A1vITmV56WhYLp0fa7aEvQNsGD/ASggSob+zdVtnXQpM5Il3Aajm9JDRVctQIw+u9aNBI",
                "Uetrkel7Q0OKbXoDxdbp6Q6h6wlQg5KjsaBOrUMsiwnXvfVVQ8QlFlQwsEfXNbyxizMHMxx9zTwv",
                "jY7v1BKJTrKVBPmbyFh7yLonAizDaLsPulJRgGEROjIVsPNqUkxRPCn9hXnnDkvTGfMcGW+QtrBR",
                "wFQB7Yqsx5EsUMVR+8BybsnXlGFG3WU1eAktHyQf9VErM00ELLIA6coBs51dwjpYZ5PbYse0dWIL",
                "4TyanFyD7a4mpLkQtImlJYJtbsCg5fxrMnha9EFfqmoC1iRup6qX4m2JuG10oDLkyE9qmUkGcHnz",
                "7u5kQPECWxKlWCDT1JGvi73GLCLZsIFzymlO5+3Xn9mLrhazd07lFAN5G7hBNwCEBaJN2h5dKOA/",
                "i5/JrV/cf36x/Qsz/VcJHS0o0m5+0NjCrHxAcsg9Me/s9uu8ZNFkFR6HNksEDmvm5qZHL1qD2wgB",
                "K41rnoSx4K6VbaclqOLQG++CowehXCGhi/KZkcvugpt20cnD89BrXOHcTtqelDQ2sOKtHvnypBie",
                "4IfKcHTrs6n4YiYyJopsuD7I945eCuGLJhqXDp5czs4LQ2aGCQn6r6VW4xp5uQtoquj6j+KqoV1H",
                "0U9+ntIW/YcXC4EKmC51uhm5CzWfZg+UKJYg9QOsVhlWfL1T1pe3riu+tH5jre1QUj/nmeTsMJfu",
                "Gsu5J/GmBnsdSULw7XzdMZaZF4qDZBLhUJ61bJMPZss7ocBIqI1Ras7+o11qMcRqSLQdeSbKRbae",
                "gDSEVHZEvB0gntUWgOduZ7K1H1sAq2U9qA8ib4P8yVCHFecg9N6qQN9iSHOZR61U7FQUMi9rrl8S",
                "BRq/XgGk7cbDRMYt1B+IkBxipHdQ20bztLUfUdga9R0WCtts7U4MlFKykUoGbdLSyZ5oriRPTI6M",
                "qLPnvyEtN4G5rn3ahpdF6sI7P9D4Ezx2Pqa0O6riBalb32q8KvnMTckXbwp/NDdRa1dzzpU4s2K2",
                "t7dLDE/E/mwUdHUwd4k3WIu3AEJ6hYPAAcLMr/OlAegrnPlq0Sq/rOsFc+jU+RzK7F2oVsIomymB",
                "a0Z4IzpX/isqA4RPpTC7WSl7GJ380oQd957cfHWn42sFYU79T0CUeqcjnh0EpkaOCmg7Yhqbw16c",
                "NmX1rIHrzK9cjEthCDyutGNskAiuuT8PGH3dlQeySNgFAsYq0KJXQWgun0UtMmnF7y3ia96pFf8B",
                "GBI1DzYRTKfqt55xHyRR99+0679u7Cy8/YEmAC6q8C+SXAEirGOq2IhjQgm9Bh7rbxIp+Af5tIia",
                "RY+hf7W0ROpQ8vKL1xgoFvaymgtnrLox1XveQoV6delJlFY1HkFnRs5dE4+54056otUtR/vcTsgi",
                "2YFqKP98/A46KuAI8ZjL6l+xOoFBo0khlAZPcM7KpusmJrOw0JJUonUrFz+/tT3b8d7I/g0rau5a",
                "JrHVD3iNs2iYqxB+tEC+V8VhNOdxTkdZEhvFlEOA6lmEOfR0nZy24pqqJgdrBQI9Cu7v3dypUGXz",
                "H3Ft6NYjZLlBhb2e+m16pV5ZnqG6BbvwvLvvau4sCVVTpwxaRFXAYNdIslgCM+8t9UcHz+KrRPpw",
                "S/3RZJvQTD3ul2nI0dnENc+xqLYJL/fL4cm/qmXU0adZG/XR80JtLoXHjvyJS8pBfw+ylsmIbsdP",
                "voeWAW+sqOHh1ZmFInBQL105yHggsV5irH2XFP1Oez6x/WBAQVgbgRsAoGLl6bZRGDXrSo/11DO6",
                "0O79s3fJ1eQDkA67cI+JIaM+4vBFOC/f23cqFLsDJ201zu/4s+ZXseSo3PmxV9eo12R5LRA7itjP",
                "Ihs9wa0bl4gl63goE3NRbys8nxA=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
