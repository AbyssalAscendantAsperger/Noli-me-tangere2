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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"c9MQ",
                "PCY/DOAZhErylq3uIw==\",\"nonce\":\"eK4RzypRMDPx7vjw\",\"authTag\":\"bcE9W8eo+jrH9GSH",
                "B5A9Jw==\",\"ciphertext\":\"W3a34LlQpuMBPijcNIBrhQquewOc5Zuuq5W87mojy5HA33IqyCGG",
                "pWosND1IOSblaemSJUgpTwzAx9FEPwtJM5Vj5rzRLshuTOcFsuW0U5CnL2y/7ZejJqgexfXvHrbu",
                "gdv6e6IvaAvCJJ2Ckhf7dFwBbLUYFsCJ53M+uxKoFD8UPrznM3978ikjL8phD0F5jdHjqJ4w3eLZ",
                "D57HX+XtmIT3b/rcAdgnhsGL9bTNEYKKtBv7VqJucnPSUJeWweyfQpU8jtQkNZMNul6DBgLiyOzg",
                "2aYJxe/aVFEAYq0M6K93PpOd9OTZOqbgzhwcM7lM28INDPRy6xRcBoSr7eQzyWKUrZToCa7SCLV6",
                "gj5Dm6MRT9uIXLZUOtVEjuDJDPu7o0kP26pfxKRa8Vg0WalH2+j3geDalmQAi+hpDN0+aaT2tje4",
                "uLuHBQFIUkEBxcuOJH6mDTH1MpxJ++nHFA9TQ3ni5e9yiDVAsPuWqiOTpHQ/YyihpsMf3rW9iGg9",
                "NtjUaW3q8/AKX3EABr/lmwEF9QWCFR81lt33C7SLUaomsGkC6F95VyOLTKvp+hs4TvRVct9X8nz+",
                "ukFK54ap3ZPwCS7T+CuuhMup78WcRGS2gsWYKXAH2fwJ8FXg3vKfIjrqwDPqBUzWaWS1tTMAv0iE",
                "wxJY4CQhQ3ZwECKjGiU1KxGI0Wjc93N+Dlpg9YvyjeFEtvn8k94IP9K8SMTGQ+M0iGQ4g4/1rlaQ",
                "vbPj5z6x93N0XPciF6i9FHnTgYU6of1/F9DPGof7slpUIlPzEEwem0e1UdWpa0y/sGDRpRAJiXL3",
                "yTz83M+FyDvX3thhqjXmF4t8ZQ/WvXdtFxhBW6zIiC84OwohfY1SBKKnpwXZ8JpQK8UmCXItAu73",
                "4SiLKAKvYEmvkHVLSe4vhVYSxY6/9uXHDIa6V8jwE+iZlCfChICw4xZLztDiwwW8sx1/q4g4S5/L",
                "nRJ6j4JPKmUUUT2o55WT2QvQ+rNZLzfC9+DWYNYld2SQ7p4GnZXhf4e4mjlTrYtpk8S0Ns3y0+il",
                "pJVaFZLB6SxnVeFkZPDLFqGxrxoahXUnLZFrA+DxYtCR5C6sy8XdeS6FTf//qHvm/izbamcxTGcS",
                "OXEcOsoLeTlMeNTLrxFgd2LeRaLaVX/jL2u7EFP/o8db9kZ9xww32SWvNfidoaWUE4fzG+g/u9mZ",
                "K9bRkAqnUSmHD5bdo4NrRFriYRwaX2n0G+uOBvlTv9Jec6d4fgT8sODJadj5rVSVAze4S+n7IXqE",
                "flfSGqDMzWAW5wJv89RofL/yz147iq4Pi/I8J2MzBbAGvf1X838yrUZXuEFBX00rf7Vox+7Ii8xf",
                "JOlOFHURu72dyYoFHTnOAo2za5x8yGjKO6tqoy36AflApKYib7a9/2mp64MfW+APoweQ7qMLjheN",
                "kfK8rFBACTx1EkNk7uMlwJFiKHQmLQq94/+HgBEwviALEOuC/GcNoFE4mpuBC3WiS8Yzn6mCG8sg",
                "WR0ALTHsyyxLW5kx9OambEPeEdyj7jExqnpm+KAZDlm4jow+DnNnjD3r5JPH2ouqO81EYOvW288T",
                "olz+Lhbpdtjh2FDWFUEm2kn8cRCdSQsltoxVsjg5fiU3AqF8arlJn2CT+FxwX5y2q7h8OhKQN527",
                "IZn2bUMH9eNFH+qzs9+SD98lnzdlm3neAJ2pyGhpjcaxKhMee5OiAT1wGWDIgtZT25oQm078bzxo",
                "q9ype3WvRoRkuFzfnLCntj4mYwC9730P6LRQrhSsEeEOuPBDE/4wgPxKWwWmvpDsQbg16HJiPBKr",
                "4LJfjgN1MPcvpGc1zM7W8g9/NJjOltrcV5kKf7BvTkx+aiKV7hQnS8djJULlMkijFxMiaELGzQ3K",
                "gPOHF9DaAODzQOiCffVW5xpIim9d8L+ShhsXpZGThMFATTQPIxYzhKtC7IRjHDsZDUb2DyA65O7b",
                "iPgH7dbSXSCFpjLtPjAbJE9fOL+nXtNtdpnwSZi0bfD4UTHxzXWKvVcvrtMDlFLAQRa9merT3eA8",
                "ohlkBBTgjGuuhX+9m6U+gCeqHUsHxTTKUKz6vfMsMOskV8OmdDe/jFd1moOqb21hjXc1gYlJgdxF",
                "4uPfi1LpZiqpyOq2Gapta0K6+0WGgFP7Esr7dNQH9DxvrTHnYbvDbj5njd1F87r9+fp/iLcCY4f2",
                "sG39s8XRKlUG2Dvwb9UvC1e8GCo/aASUzj3Pmg4bOPvTc0Phc/G9zmi2BgoPD3JWSNc8afE+ca6/",
                "xowVMGTdUZNuI6K5Oj1G3Fgx6PHX1cCWuzJK0Y3CAj10XDv+sqkDCvlTVJiXDye6T2LPljxqMbx/",
                "IJ5plar7+ubjEMkuRC8mvzqh0MGhs8m1QP4xaOKAlJ4NeMwFGTIBStUdYJJNEbPtSqtM9iaC752W",
                "L2AL5j1Pzlb0omUJFKegN/47z6qhNMALUi0h3MYc9CsvVFLmTdh9LiwRhHkQfRExwMp51JHfj2R2",
                "APfTcE4d0wVUKKrEpWBXCiSfhqOS0vj4lfct2ULHWdwHtglv1XFMFQBzW+2QJaLZnlm0ChG0GgMl",
                "OQiE+MrIc5ktlKTD1NW5/WOERLdXLghphVoOV3lVFnUAkZVA9XMEwfVvs6Vo+wEA0V03JpOKS2jT",
                "dAb9/qsa8SoEVfpsdDxJDMak7IowOe/1Q4Sod2ygv2DDLkcRfRKPo9OnjjaWcLzunemCnibR8kMs",
                "hJ9TeTSI0x9amufZ7j7klN0cuiMbpYW2+puRMMtDTsx+ZGZg+0oUpirUdpZY68PP9efL5jKl9vLw",
                "U4uLg6WQ4hkDSNqvNU8lMxX82EFICbEPS0yQ3ggI8YXnKC9L+Ra64uYPgM+CFyow3flyXrwIxhHN",
                "SkUP9zXoEECTP1riVj/Ba6uv/wiVjys5wdMygdx+n0CNka0v46hjhLegbOGjK7dNFm5iwlCYfAAg",
                "G+H0xGjOwAmCqXRclX6rd60wy9r0s5BwszF7yVEQYL+AvNrmkPkVpn0yORkbBTUjx0EcxXfMpdL8",
                "uyDkznUKP8DvhA5Gh1VNleD3QqRMsOR34bnv3MQkjPpMfHza6v1M+4RGo8jAh5bvMpOyfYh2RpEh",
                "Ql6y6OCpx9ugN5QA7QKS3hkFrUVWjYx32qj4S53nmbstyW4xxPEtxSJYCLsTAmMNb/Fpa4i+xypT",
                "9QpHxXsl5hogUbXzkovEcHCq59BnFc1jepTAi0Lm9/WJk3+GOV+yAgNfmrnq/aCEovlMaPUWZ6qQ",
                "QyebCOssqQAOOPT294Sj7rpnQCGIRptnF4ipNbqW3hPEHXYUYrPlIRULmD9t5RNjl72CdmbvJ7gy",
                "a4gD0fTqfDNtljiGPzsX6w0Mgnd98hUI0c3QTEx+AvvNtMNAp2M4lgNDTftkpIFHMBFMMxzdntAx",
                "vcX6MJzIkY9aUSHst1P9cQQsHb7Fzh6fE8LrZOGR34lFR7BWUvYgQ0ka+NAFSgnduOu2tcfnzZ6U",
                "8v/y0BJ5jyxGz/2NBxMXaC8AMLlFk+n1mK6MSq6IXdpqhBDlUCkrgTgs3ri58vstS4XHVvpgLNbx",
                "/iz3+pUxiCmrvWIthQDPfFT0/Q4nM9c1rigGKTVYGg/CU3eu+wy+a9p/64BgSIXlyA2zlGwWI6sO",
                "9X73rg4FOhg2RS5Rwuy9NtsZhwmYpI6DnBKrXLyFmwDZfBmRrY0OgYbho0oAGJjMTX18C47vllvU",
                "TM5imblOxlCBGO22vqVuuVkGEOow9EesIJ5bE2ugaFuDmxciK2+X9hOeloej1plG+LWGmMNSXIxh",
                "L65I5TQhjUGaTyjNvYFEot0aM5eYhH2wtF61+NHDe0KiGBUwdU+KCAYLbaSvTQpiXht2OoHGH3k6",
                "nsJS/33Ja6Y9G1lHeqewqDuYA2+2vHU+KKMLw25cxLenTuKuL2jblK0hKwrJWuznBUs1nkGrqrZ+",
                "ZYA9vSzdKLXxTq7lL34MS//CLOzWFA9dnYJrSrO0n7PyPyVgwM07kz1eLphqLvZ/s/PkniBW17Fs",
                "5CD0MblA1hgTctNQez29MtR4dKGfQHphSIvqZpQn4Uopj8shQtfN2I/BCVa7j7GSK/30gNFYdanD",
                "2M8uHWkZ5BuwrEqZdVB/GMV3f6wfzBj2CsTW4PmXo/pChooihfjEEbTkE2CZq3HlSNO9NS11qN1S",
                "jwk94c0NDQpDpJmDetY8wpOxa5pYR/MYhQnrPosHix3hQ++xwsHk0HD7OipnoX31tobOWTPIN3tn",
                "TXTJTTWIRCj6AHddQSSGQBQSKUGiPGVRMSoP2hIJBHsGrcKaa5vYai0zhRkeXKjAKTAha1D4d6Km",
                "uyw3v/SIg4NLaeJgrG0MCtQn8eG3GosFJyeXEEZiJbrLAuZQ7I9R7LbT4dRZch2DOUUkpWUoyO2T",
                "towYLkBIQKYQkYhdxdhi3J3v4zkrknk3XegatiaHAxeCDXQgRo6CuFITO8M43uUjqOWoGoSAnWH5",
                "4S4OWicDHqnpq4Oas2nO4B0wA+WuebC3u7qgzl48GaFE5Vxq6uepsonQ4cx6BtRy+8Vsjk59e88O",
                "3+Ga1lkFCYLAmaQ4WhGB/g3skxDB+brwXIXE8A==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
