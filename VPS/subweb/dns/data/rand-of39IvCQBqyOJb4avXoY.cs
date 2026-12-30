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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"PwnI",
                "Qt5ByQ6CvXncy66ORA==\",\"nonce\":\"IZ7zGMpR9KpAOdwe\",\"authTag\":\"KSIX52KXjASAdmOa",
                "CaiSnA==\",\"ciphertext\":\"vecuY2CjgG7Wcy50vxeSUs54hVLgFATbGo841d62SfER95ncHWWj",
                "TLtvoO6jbKzsCWvzEYnrCjexYX5mZ7SJZ/9ZRsbrUsyuMIfWFUIKzdWw+a+4YzVHM7uzHS2dP9z2",
                "zkR5njfaCBpUjjUIflJofx3soQoRQ6wWbzZ/cH8MPmpqXg6r5ODf1WYRW2xCB3jVdYoDd2DRghcH",
                "3gZmUI8M/11PQYPsiThZvxSGjN96Ro5TfLSqOa4kxb4v6MxGz3ttoIx9ixHzFVOo2txyf/1iRk50",
                "fVfuk5bdnfDcqx5Vbu6rSMoxFy6am1Bo8IpcfjcHqg33Eda5ISvZAxoZasMiUkmiYGe045tIJwda",
                "eBLmbjteUiRTMj7cZFMGR+V/sOeHMipI7iZLNP0Myoy1BJ/bFnqKFMN9EUgd/kwSGvhVzgrWxv4/",
                "ilsyDumk6HU+k7v288OyTIZ1ebom9f1lGcx/JXB58XiXASQtJB1o3in32tnDZJhBG+Y9Xkv2nSXl",
                "l160x7BKPanrMfHskfVsD9EP+RPMyCehjLvwW25oUanFsahY837mF6VnduBjsp40tRKyELG/WA0h",
                "tb/vis9eI9IwdedqvT2Ffgh8WyP1vMGWYOsBgPIUUQy6YKm5DhLgJp5Cg1Bq7Pu39pCraxv/kH4g",
                "l8OtPsaiBJjZabfCN8KFSAjaZxsBXT2sPxKvl9b35M/YhnnmWNmDZos38OWxSIhkw3Noea0oDb78",
                "FoaeliX4FkyB3i4J9DbA0WOmGP81IP0DKDH8VYiCnhfZsAI0QY7tnLS2zTDb5/Pbj3PKMEbU0dnl",
                "o+kt8UIQmXw2uK2z8IEPKQR46ulzV4Q64HwlviW85bOkRKAUROySjappMSSVTgTbfKXTeXXF6fEa",
                "XP6hu49vkxYTh0QV1AcS8Qm9RV03tQyq0hFY2SFCzjvXgA7ttC3VbHjUeMZxs07KLL2zl+Am7Kfu",
                "d4RdVWVDyzqLZWxVOW9ZpIhj0q2u7uYC8FqtzMkLIW7HolGCt1JiHt9mWzVrMR/Og/3GlA/JAJJ4",
                "dO0THIAhPeC+0mYVw/ZBM8z8gPeWWVaBZ35ydZmSRB6/3/orTlVs+6o+EByHH4DZEUpvoUbQ9io0",
                "UThW3TzXoAwCv6tJQ9KC34ZwSV9E0xwNt4JS9gV7CoeYWhU/uhGcYcaeDKUUeVsihQ/Cv8aJC50N",
                "1TsTLa5nZnyECcWj/6ggv2xqm+ZaH8zbcEawRorlU/VRfwHQYGxuGRNx9RHJborTspI67zkjRyWn",
                "DsOLiysPjgFMjU+yECCD67cj/lA+z20qnDMWNSZTP/2vZHhkDemuNioiCq0PJ73Ko1iTxvZ7WuiF",
                "3qgdfoOIEnokPpoZU1TmfZtg+nGaHIfb0KMkIJwyGUEw+RlFmQBjOWDTO137OC2tPOOneNifPD6j",
                "cWunXrrA4oJ3Gs43f0yfiXW4z8/AloJ+DJuX4WCc9Rtu6JPt268l3BYZwwwCwHtfCIsCGQ4MnR8D",
                "/WpfFjZwCha8ttbyCB+3zst/vZbqzmlq8VIL0j7G5z9FfSpMoRsjaWPS899bA+g3/6bQYCxJuoOS",
                "nYMQhlo8qAIA77oU6O+u6wdcGwVTYPJ4me53ZZKVMh5Yoz++NJ+C4s4PrIuD/w5VB9cwgiFpVmFe",
                "A482mT8/D8bytuU0CEFDiwEae4yfWJm6zQ/296/6dj1674pdcSSnU3JstMoKrBmOK5QBAcHIo5NT",
                "xosWhu+7vfbmEcv/yDtH6SgNAoCJBYEn+ToyEy+kx/jO/zL7Lk1/RrmEz/TeNm65kASYYcWdrEXh",
                "ZW0X18YVqK3l+mx/JhOQn4dk8VJ48AxG/ovsgskimeWj39A5MFCw0amtFS5vwmi+w1urdQsR84cY",
                "0Vk9OXiQ/Q2pqEJB5vIzoZxqv1biGs7Isl+ZpN4YXxbrOw0TRWa0imCtpzLrDegFyVB6WCtSFAHy",
                "cmUDeejYTvYnT7RU6YSsC9Z+awe8teXEGm24yrzFeZNjXU6U5KO4GN3O3Auh2twUmRh5JGLrYRVb",
                "ibtxTil/uZ3YS8q+FTB7R51cvAUwMYJ8a889MkW+qpSsn+TG3KNkoIr9M5T4Yw6Kt6jjfzGS9aza",
                "w8JyQxRCGmUZdDOlFIsfJUaaccOTMSQyhYYSnI7cZaHeWP/7OX6r+pNfaxt1WGTZDOr1bgoK7EjA",
                "/ZBYZy9KFqvHdoYfix1f+GnpXRD9sl0cJzwcPexWLQzhSjic1jFx06fYMYQm5c1jQa34yTdto667",
                "srUX1JIERWLN+IndJh0JkOV0EHU6Tq4QZismyPAAsV8KfQMqzBtuwbtX8mx2pjoVA2+b7nXPIW89",
                "YZCO2ey9KzskjIUsUdIIZQafbaNmf05qw1iV6WZY6VL+8rD9qMCuMdkVv5YeVpuDbMBrz9xoEX86",
                "mEyI5grsHy4ON0QLs1GxNTex/xm8Y/2uUOYMUgd/e3Jc8SN85MxVgdMcaZvuxYypuDpsJNvya+9Y",
                "0Y6HUY59SEEoCeLrmrRfTIlwzhNAfgl6M/vAVEU5dES58v1mxUHy0V7ew23XbT+K9qLwW6bCvHx6",
                "QLsa1ep6P9Jon8qwUKs1mIncv8l36zSl035DJrJYBoficxjmZjqbHvSAtNDYMG8sEXgngOZ1F6GI",
                "TBeEKM8IQLmj/v/O5+XsG2b9vSccoGzRHv3BR4tBLAhzC4Fj6r2Hfbu1XrVza6LEhkNOE38mXBFE",
                "/xlkQY4f6sfESVdr9EdNhktT+q7BeGeLDjoNZbJCkgRHyYowjsFDuY2Umf/SoOBbceRpsxy39DlH",
                "vWK/H8Dk5VJww075n6UuN9uuT1Qn1/rRHTkVRVnkx+bTrs0Ri1Qd0Fd7NvYxlfgDBcKXhRtQf1qA",
                "C2zmHJ+2/wuEJSdG9uipdfLy/go5SPGkmEWxr9TCvodmu2kdslzs6TN+kiPC70i5LeMpka5SQi4g",
                "U1BpsdPZk7FSYqXpPKEKBpYz+uXFRZOaeVjyhFNF55QJODT/MKBB0N2vxsmsUlJtOgg9whPNJa70",
                "qybKJAPDxo5o2lLXzbTPi0NgnVRxSEZhjB2c8luXlRzgw3w4F1jlDrXPArjiqGfpcux24Oouu/P/",
                "IfqVS4CBAlXK4RDdW1eYTH+bXBs+AtA7cBReYxnaq9tlNUvwJJVtyfH6VxGqsGVYv3NEUZPFUACh",
                "XwciaeE=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
