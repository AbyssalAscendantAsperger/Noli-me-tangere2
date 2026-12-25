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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"ewrJ",
                "I2Y8JS6MpZauG+iorQ==\",\"nonce\":\"/UxEQ1WGwYTQ/0cn\",\"authTag\":\"ruiqzRNd3hUghHFd",
                "JK5XWA==\",\"ciphertext\":\"GN65hkp5A0JkJXdJJiqSZL9gwli/MV4wTcpHkaBe3FhxIfIs8Bxa",
                "gqselaCvkPjrGJ37LH6h0ZDC2YABaUQITx1YwpOg8kr1OO0vq5bH+o80uaMkFL7AboLRxVOS74iY",
                "TKKW42whj0E8sAYB9G9XIzFWScUpjvpFZfdLt4Jsut/TX11SMi9A8dR4GM4vmcGK3LX52UQq8F21",
                "IQZH+BywqpyA+xszgy+ICXIpgEDDMZ8baRa2OZ82TcDIu9kW3Cox3rSn4bRnxsGcjRgKO0ousBJT",
                "86FgDHuMiA7fo+S0OvTDLhfR9T+ddzfbJwdaTsVdqsLAGqbZGbc5X+iyerRnwF9Qar+aZSW88jZF",
                "92t/Pfs5KOs/vRLb3db+h54Np9BgRwtWTYoaf0zZ4ghPUTsa/Rs5kyRc0VfqWT91sPkCgLtjkd0w",
                "9p9OknPo8ekFMTBRQQOVv5TvcC7Ssjt8+nbFOBNGLzBeFRkXPR71910/xQ6UBG1/kesP827/OBrx",
                "sPxUiDDja0nRmd97SO30k75K7FOhQ/deOihVcxxsWpZI4SzjtxVhiJ0xO10e6zrwa4SfGM3myFUo",
                "8RP1E2n173t83FQEb4p5SxNHKfW59pV4GZrjs8arhI2EmWrjWIX57+7xddgEgO6EgaVq8qKbeBc6",
                "uWPS5RRVLmZX3Ni+b0/59s+JZI8GPskKSQc4g4wO5oqtiVPJJ98LThobB7lKwjR0IZa0uTrq2xXJ",
                "e+lYTZxfkuDREtqLLvDrnkVM0tuW8HV8CTmWbTnR2uliGRL0+zzwmFQUnHEBx9txJv6pmwkJ1khG",
                "YCyllQFYxbh6lU3V1YJQ6JwC9iDmzxNqp/J+iIyQiFv0xD+Zwhk4yFvuJtzpXXCkNgUQRVg4SxwF",
                "dIqV6bs7LoDZQElVl0ttrD58wOvwk01f3aiJDDdtATH5JtOdkQ328JbMpnSThSCsW/J6Eo/jxP/n",
                "wSwLAQ6TqpspVR/WkroUQJJ4qFREY9Fxy/wGBDQD60Ug/pDopcEiy/aiDDGVVjpPwt/Am6qLnXpe",
                "l6Cu5gMTapGrugKJUEwynuY6aqy5kIR31QThMKc0/xuTG52JXOwZ+BP3RegxBF93IAPJzk2eJi4d",
                "cw6rq0sIuktCKf0EsI7seSyYLgYi0AAEC2p92sizcdfQlDQEQErDsGnQjlaVHO9veM+v0iZ3/qhN",
                "lSJj4mW93xqZL5fW6gJXyIhfEOWXQhleq+RyJQrjO6oDZz1omzK+Fc5ANS7iAeBCqjebxwDd6RwO",
                "ulZcYAyWonRDqF5NVKZzN/tnZPZlqPxVusO8ouEzg4Zd3g124uHn/YbpUft5121CEP/gNNKflJGc",
                "1XXet11pUOixga0EaxMot/C59ryewXL6Qzy7pKC2wcCjAjsQVbyq7Phwa09Vnx2bQWej79wzD2TC",
                "6cjYFrPrTem5xbkAC+VzL+mHeBBi8SEROkV63PIL8jnGrARE6dmtZT6oibpTgr8KhKKHGeDNm9X1",
                "M0ryGKziJ9G7ADnQm6DKN5aK1xacRnfj+juFjCiDfHHgKtZkfeMgE82ytpnPijb3klYW43x2sdiB",
                "y+G10X5yRck5tQ5nd9iNK524cqZS47bPYXsbpwHM81CMOPrAt8TtP7LrC+ghSAo/VQPv4zFwacjZ",
                "5DlBMUFCUYkC7FrEhWBOm3XAUpvZgMnDd+c//loYHq03V2U7MW54ZF5Apcd0TyZXl/H01J/gQ1mw",
                "/1ZwxCMv+Hu/nzT+fTzaam5hMVN7k2iIV8wxqCMnh/qRnKXDiN+5TG7xKKcGpEJvsVsSLglUurib",
                "ZoQmmOrcw/SI97acVm/ahqF+4cLRQyCvfEUUIr1ZkOVwdOE6YfkMruRbSzvpyMZumXiIzi/NVfCX",
                "/iVNHWFXuD7QnPa6JcDcbzGuzJCtZ6PdzMLRbZfG6IKOgqRYb++MoMtvW3li8S85TrxCR+s5MdjF",
                "wZo78Gan2X0YzDfFr/+aFPriRaI/OuUolOxUUL1w4ThxtzmC7s7oN9X+B3jkkKeS1bWEOZiPsUPN",
                "JEgfLrW7cDq2wK8MaoB3pcWxoSOpCvj7K7UrGi2gFihuUxTPDQjKUEdoTdY4/JEkhPecM5vAdbaJ",
                "YR5RlSeFyM2qGd0ue/TY5ZS96g9mhQ4uWyvsmLlmdwKhDt/5sQgXm6cDtckACIh6RAyKwGwCwuW9",
                "dKfTnezFIrZa1OtzwS9Kkn4LCu7+ntR7yUZ8Aj/XkhgMa0SmXTk+L8YL4quIM7IW3Vxtko19CLab",
                "50qbEfWVC/Vdu4c9ohIyMSeD4Oebp0sUWvl0jEXwy+vPKKZLcrjgeejAG1CM1WxRy/2chzx0X9JN",
                "Crq4rlhxQU1IOxG6TA9fiA+ZHQL4gFDTojNzPqwW5dLYpiXc9FMg0oeZu9LCTWxKt/1F+hCOTiHk",
                "WnlzPv9ClK0gY1WAvuRPLvz0Sz45RNsE2+unbRLTaOLtsGmwmxPRags+kjvKVVYP916suqTg/T7N",
                "TbA7JoW663mMaxP8zBZj8tSmxJsfAtspwmNKByQGMzJFdCdijuW3Hh+5q7U0vMO7xkR0zYY+RYV1",
                "qDTzfxForj1WgEoXXopAxJbhuhQ7s4EAEfsT/pfw8esrZQOot+z9+LjMX08Fi3GvVCCW/RwZ8Q/M",
                "IPkTUFahm+3lhQ7vfnDe8p+dbzKp6FgSvaKTRoi9lHkpOsaZ3R4ir4n/QeRECRRwr1+kHnM40BcY",
                "vQXB0nyMgvGRyarQ+NQ6cDNo8jkEMffam/cpC4xY4m+2Nrsz2YSR01DgQQD5SaDVs5mQdxWcKKU8",
                "IeJuk8hOQz+isEOyM9ZC6Dm1SFzieqpZXxs3qO3gUSaxL/3nqZu1NprrVvWix3l6fd/oXpNOP+1t",
                "e7RcTHcH+sjrWyP9HlItWqKGben8UPj7gZKoYvrrREHhk0YEsjPE/+B1kB2FGSkknh5hI5X5p9Dn",
                "LCSEhhR2l8hcbnUGyjyzox7XLsyeUFguVdpZUDBLdQ4lat2PxXGuiYWqFiMfAL+yImu5OmGGy5HB",
                "LW31U0RiDsdpTmzp5ovvH+gt7hQv4H1YTTVfFH0ycR3eDx17AZTf83v992M75tT5pWadxCfIBK46",
                "oOwQMNVZtgRcIh4aGM6MpPEFoLBoY9cz81RO3czHE9jKsZukYxgl1McdPVccO5YssVa8GdrPemm2",
                "06NgPqH7HNrYdTGy/y4+ny0pCaPhzUIckwIDLggtPr3tb8oS7t4IBgvOE5TgHSSml6CXIvk9E62C",
                "W3OktnGfyd4aweg0tHjk+syXUd629VpW1ndzybvXMgAAdwoJpYlAlpnkm0zpb5WH1Jgx7XlYwi7s",
                "QUqFRoPah+DlfftMr4zc9TnEdxlbs0UEkl552bWEP4hzscpkq62IHIbks/FqPtSCRaXYsOCDiNnz",
                "OQJy5Hd5DmqaLc/Hzx4mP6Emdz+M7dr/1fU3if2ax6gQ+9bKuB10e3qPELQA3BYxKXo6v4oBoehp",
                "IidFY6HY/m8iHBBgzwRbXa/dh0IWbCBFFzn7h3R6FwABk2qv4xvPzsRi432z79fvXgRjPEPck5dP",
                "uITXA2ZHTiil9NDTndfB9oG9kmaPOi5YTzEA7vpR4kVBDs+6AXhlbTvfEthgbUGLg3WZLLm+MMKr",
                "qN62/sSF1AOKoZF9u8uvKOZm2twTr0wXpfUcjN+qyJ5kxgv1DN11AHHtN7ZkEGqL2MfeCS/2wVPW",
                "B11ZH9sbJCW5ss04WZHRi1/EXnaJFcYxnb+0gdGZ8ty7BMIzAQkCwJuvDezGZBDiBIhsHyMs8grm",
                "eWPXlxcOeM3EMVuOMPywqqMXB94v/8V12nmNK10oVc4hy3S3JRNj00y04/65KM8L2TB2BXM5ZGVO",
                "DXb+Vp5+HhtWg0ZKUmTML9VDJ370VT91AwO02DOdBaL3RML0PlJ+pVyRy0XuX3H99zR7Y0LIO9l7",
                "svc8lF7YPuMEA7UZRROPH6FRFlJhwmRm4gI3hu+q7ll6ta3KaWrmjZbfhGya5+YSXqdPN2a9HgIk",
                "Fw==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
