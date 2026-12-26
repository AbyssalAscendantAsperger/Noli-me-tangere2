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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"df0x",
                "76Tcq6qEPU+oW1rOcg==\",\"nonce\":\"+bgmRuCZhcSuam2T\",\"authTag\":\"IQwqNohwjQdAEZaf",
                "5PP2ZA==\",\"ciphertext\":\"i40r4IO/frzahaDLgjwlfJ0vM4QQS1QQabaKJ1+/HhnMu3G5or6W",
                "mnAVXY91NhXC9pCdNMSRRgNM97btypRwE3lHfJPrFxikx9O4jkaNvDsbRe0a1LVvTPrbUjm8o5a+",
                "dab1xTUQHhEexgQaOues7g+EF/CAg2QNJY1yAgnRtTvpeDeMWTKvn5c0AjlLnGay1nlAoc7U/DFh",
                "VSdKtOfRfIqRBN6N4Qc3dJjoSp+0iAz8efAIkLkWJU01reOqdZ88xh1oLna1+SyHAqzcXU2aOWza",
                "V2gaOX9TISz1emS8yU/FfjE1EZG/We0GEP9trLXVQQyYaCn1EnZvJGqRW43TdZNKmGTuTZmPsf3H",
                "0HRS9u1z1/0o/6N0xwvH/xTBHE0tWSD9hpvcjfXnKJkI5UJTaRdahbZWLJ92+PN5mGfzmWnvczh/",
                "c5/U+LcWbtDcPMx0iNleXWOUEU+pNIKCW6Pgbln82wBijUQrEZ0ZXIFUGhtvEr5W7TyTUny3YYiE",
                "C012TFY/foS765h3i1P8O++MCT2jDBLf11pBiPc7ASHHDYSKGzQSnOGyfbLxNDs/Ku/DWyYu4Y6f",
                "sVLtApD946NbfzH244k8jUsdoAQX0V+d0NnzOZAOB73gRsGLmJU40rGNu0O6n1MdzADrlw7TnFeX",
                "zNUSbJJDIPsc8IjWJVRqvgN8H0SlheoPEpiUxd6/z49ZCulYG1sLXqDdve0Oc0mgDmHb6LnTdn2w",
                "kh8bs3AS0IqWzzhi3HyVb85sAAkEcagOgJ8BrQzUBeMrqSRFik7GFitjqr8yl9I/0qdzogxQOOFU",
                "/J6tiDVtI874+oK1VTCkuYujoqGPA8tA9Jj4hCwicy4Wy0Mk2YTs+C8+PO72+UGpfJS3tAn5cw0c",
                "DV8gnPWE+xrHuhokckhXu+Fvh/qKr7HEw9Q/TAjJpJfhEgg/cGAUFyRUbXDgxcidrXqhNbelPoFv",
                "GKUCaR/XA45998iWQpGb8zyK7mKi0od5fUXXblsKiUUJZq3TU36kIfTpyA4u3+AFgZf747DGiQef",
                "fsFRcBJfDxY8bgkw4vS+by5dH8bXmtcbJzRf0mVZYYNCsuRzppCc9NhnagVpHxFru/GXjiQ1blKn",
                "o8cZp97MbruuwFtxquhBForgZvKya3meLHFkIcE/YDEbQjtrLULViA2yT6lTM9hWNM9e2EylRM9r",
                "FRtMMlUzhMvPWAIDg91s2YmscwBA2hYqnDHXOlpGZXIYwrVW3oAEl+SJiaPBRbzff0GVMc7xvrtb",
                "mRfeCPLlq3ZyyIRxnGE6vjhj/AAUG1EtIVRjMpMkSFeTc+1iTVPu/QKqQUSRCjOSpJeA0YrgFU7q",
                "MmJ/tThEqEvwJBj8wnMkXB5e9rNUHMxnaGtodswOmPA6tnOFuMLYbYK660tbpf4RIffH88e2imug",
                "AQtvnBjiyPwr6EzBndB6eZrMUCueXogVVs9WMM6OpCuy/68w3cpZ97iuLewt6g9ciSkTx15jkPpI",
                "b703YmK58p7FUCOz0biuQOiI8tVrX0qY4i9uAPIBjCeBgI27E3PU35w3nZrHgsY0c7mJKjxExNiM",
                "Zkhgi5Hzx8FZk2LkTrVyUfBauq/b8hr0IhZtwKCmpBpZ+gslg+D/t5mVrOMPFhpKUVL1TTojhF7O",
                "zEH5mrxK5sOtKSAHu4KYcmvABdyADVpgLJ2K07MJUCDyRPnxPiJW47tPMsDv+9E1sB6Tvi6kYUvl",
                "gT/Jk/aJd94cSpiHjQc1GGdBN2cFRuPc6aCpWTTNEMHol7UybsD4WUz88T1li2vpd217+O869TzW",
                "mI9BWlSoyfnMGKa8nakov3HehNbCY3mP4McVk/0QUKK/3jdByuO0ntC81wiBaGUQRIwlsHGrJ3AF",
                "uEbzaMQJLpStr++XPF/RdYqSarAISreiPqXwyAMB9vgEb7eSjnTJhVXZuIIe6gJfdVDvVF0K0v07",
                "jwCmb3NEkifH+LRO0tW0cOHGDIPv1CwwfFlAT+oOm8lsHaUGszw64v0FZJa6pKehC0Q6gzux/20V",
                "fdA/hFVr+N4sGbCVPxff3Dm+vNgKNg73TuxTxh/6YQceY1Z23x2p53HyxnRR7MV1LP9TNidqvjc9",
                "yLMxOPoWAI3z+xP/brJxvPCs7JmCqDruBRE6eA9Sziczc9b+fl41a6vmpNFerBj2Rkd7Uq+Zv1bb",
                "cAc0+MsefwrCnjvTUmilSHXa2OIMb7FHn2nYxQnA/0UeF3fyfM70vEGkmjZzGAEAmWUfwdlSaYRu",
                "u6/6f6wx+Eb/onrvZ97MafQFswp10Ao6+QnXglQn0OofPU39vFMzLHdP0PiNLr+MEPzA78kpHyxC",
                "wEcfBA5liafJQhjmAWgd3fqKB/ja/E7ZTC9iolab0gvT7NOZUZ3WCm61PqEvfmsAJvzLWEArEiWU",
                "K6P3BAqzXIDUVA5+6cLBIZ7Dnokei0y+MLVskJAT0jCfg/+ERPmNFubrYQX/S7lj3EDIglZZ4q4e",
                "nmKAj50b5wHFSLIAYT8QiQ7DPQ1vhk3hxxB8BHYvJdq7GTPkLnc1VYQdluzZvEiBR9GX3ybgERZl",
                "UQbvuYEwSSUR+erEraZebU6u4XJ2d2dERsWQUdyknrP+17D655FgsBe2rbDhYOYVZsuwtFcKSMsK",
                "2UraGp4OF1mzCbpvhHGTLKvMTNqumdWKLl4/yQgwFTpM5E+Kixscf+n0sNoo5lA5W3T2vmM4d740",
                "Bv02IwYb0Ni4Ag0PIJRLkIqUrh3esYA3qMSLRbKZ3Oz8s9isrLkDFNpC/su2aH4pPHHVU10b8h4A",
                "KaxWzi+RX6gDFDPLPa7KT0MkQSryBBsqey8NE+HQFLouxrIBkSveFJv+OFrjT7ncyTYYz3ufAoQi",
                "20OYNKkSH6dsEamk01GvgeU+yCaCt5LBFOnOQjzG7MLmhjZr8/xGzdv47bxqUZi9QYcA4nx+ghSm",
                "1gmOftABeNPjDjhLPGiL269S2qi4x1qGhcgNT56Et5otyyOP3EhGhiqNM64hX3NdAXoP80m9KeNl",
                "5muWDZwkFYPGQPGoIC6+jAUkpcqY8WFxhgp7zwxbZs850w9djZWrmZaXcyBq3OOvLNULqzJV9PP8",
                "t3OTaFr6sfGlsWkt40/0e8RPubqXtagaduRHC5ybh1bICJc7IrwHtmzXWADbKs1mpzqO3NRUQBN9",
                "5Joy7IgyL2i29FDwmWFwwvQpglHghemkqVTqkdWuT0lew5sbJ0T/bHs9ALV5jzm03tdG7a/AH4S6",
                "m0mG/bMSRl6/41BUkdy9tWRYv1KRPRNlDwKm6ejPa5RpqpYfeahh2a8+qWF2M87q+ONZti0suRc2",
                "qoc+tIedsS1rkHYnSTxrwEtUbTFh2zv/mFCSc94DV8zxf8KM6iXICj62q+G3kWfv27bKQ3LNg0nv",
                "06LWKS+bKi+W9ncjZnI/bIetInNLIMt26RYnqjYY5zhCdgkBJuXOlXDQrb/vXaLywZ6kTBLtM5v5",
                "TCLWKs579dfaLPG0HUMm+b2HPLCXCzWe5Gdzvl71jbXh7pfW5alDRScr8ZNOSCRaS7KbMQaJ5NGt",
                "mNFV2WkVegLQYeuzNHHatnhIDBib47XqNzZw96llvdhWcLcpdOA7ZAfWgI83G/BZX9O32HoMVV11",
                "XZe69hz/54N+lxVWIxtxi8qCSq+VoX5gElBVNwe5eOMez59i5vV8ujETM8YcSP6OQdbv8am1iIEj",
                "0J2sE2yVip7Gt+XBJeWtippZEgrK//a9eYHknZ4VNQsxbKSFY23ZYOi3AnNfSigZbPe1lG30Np9V",
                "3Tx3gPNePUCh+JMzdr5yq4a79vG3G5MhmvrHaDmTnwKwJ43nver5St99xU0TDzvwuta+pm1qXvFd",
                "fRBTwl8WTJFGYKB8ARnZ/PeXwTC2uXGwkBvJglPt0nmihF9QLz/l30CQN+K6ZOJ4rnioBJa/iHrH",
                "v2a+cXPbb/hl9EReDRI+1A+mC1+3WJq/0o25EDLYvf96dmzym3hOGTJECI0WjDbbEmyVtmnyMkSe",
                "YRfp/YIJHfqrHIx3owjLVCnSMC46Mk3sbIvHcnHCdxbEBGYTiW4VbgsalpK3nWPgqro2azfZOO3k",
                "K5h1vnAFdexl2x8i3/ujBzd825MPDzQkdaEG8L3ztYSkqj+NXZGZ63yCeCJpPAK6OKjO1o8up0aW",
                "4gpTU7cZXeZcBNtFV9HfdG2ae5Fvgc0wfIUrDVG3NCLOykwKts3ncO47e/TC+imm+SZeankekDB9",
                "HeNa+eoyrcrZh7bDHYhy3ZFafgFYMEcKibaTPLkyF+RFMlLx4eckwb//tF8YzlexuuzgyjbQEY/G",
                "BzIwrWrLG9UJhNEI7F4zb5lfrvUJ1cXNjwVajn2/gA5izC8qrW3fudfazN45RMqMXYJMA/CJk2om",
                "6lVc0KUFwKlTKkSjvOdzOqPdTQnnduISyaTULZVDUEtz8kWyVPWrXCoHVtYGO+eFfIdMrQwIS+nl",
                "6lVl5OTwP3yDjoXKwM8K2m1KODAJwldlZIBNg1vSWuX9eYSyqY8ETqzdA4/4QoBbwViLGNt/0JN/",
                "4yCVgs7g9t8bwKA0iVF3vrva9MYsMNwpIXttCGXtXj6X+RrOqUvGVLcvSIRq1xY5fb2vn0U84EGt",
                "ahj5UPVo7Ctyg7Z1PqwbAq7jsPAOtuxo+wuUxmBuK5e2tUo268nasSsAczNkSkUokif5jicBM6zo",
                "ssQbsMkLPPIGeaV63fEpmI46ml9T7hyrZW/bLkhDaj7XdibVGON5SbaB9lyP9Gi2eOsco3SdcZBZ",
                "5uLQ2VhzXF4gEItTVk8CrJOFt1ZckDeNGv9xLsgdOv8CjsaVuKJJ+UOQZct7+61+uZXWz4k9ndHH",
                "YUpK4qblaxDbdoC+VWYVK+nR6S4D6GEJ1oHPmr0kiABHNBOUU99kD6BT9QMmK0cgarKSUjEiruh5",
                "D2tA9+W8hKKlNn625LKWM5gSA+CaRzL6uFCIfrHoqW8298gbobZ9McpEoakBznjLXWqWAAEZmj6/",
                "nz2zPmZ33BydHyYyfQqIq5JPHI3GtsTa0XV3djcnvd1POVCBTn3lnlyct8PqhwlqHGluAEpOYXEk",
                "w6dGDIZexpMthnSOUvJZfhG3nf7je/YjZg1FQh0H\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
