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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vn9s",
                "qDkdzjp52/o5JFDX9g==\",\"nonce\":\"74z/hS5AxC6bR0rL\",\"authTag\":\"Z0tT1mUqE1r+pZeG",
                "gSf51w==\",\"ciphertext\":\"pRiLBZVhB3wpXD9oXKV778+jndUFtdzbmIroa3Kb9nkVE/ehLRwk",
                "kmtau+y6vJAAddMago3xrJ/cgtK2R/8M4GKqfO0miZ4gK0ozevbJPPrGUpJnQuLH1FuHijL3ICyM",
                "rcOJR6SgWFUwkKfNNEUSnKSm6A6Y41SCarXFfYpDOakopxF3XGX/IkTHgP6Uda8TRi+WF7oMffrN",
                "EOj7r+hxvLH0dKTZ08s06/XZr9ydULAp9rKDidpAf+5C7aCVQot40LTT3tQ67CINN/oOiriG6WY3",
                "cbieRAAvG9XKRskeK/7R8dOKV/fVvd+DfuSb88qt8zxABqS4H4D6ZJJ7WLVcBXU16u4bZP5EUC0Y",
                "Y4Lylsbv6GSlFKM2uRXx5rAEQ9E9HenH5BWdcumra44fGiQDXXkwuKoccbbMiDOlfx5AIOffYR4q",
                "s2NOJ//+OsjTO3loyJPwwdKuE5PZMnExKyIeHAHXtbULdAXwEuf5pl+mnfosmfXeVT/E15T7JWo5",
                "HOMUdLCwy2wYF4J9i7EftOa2rFOitT9yN2QtMLcFXztEgq4mlSipW2x3m/oxlXEyLs6Vr+yae6gO",
                "nDQezRWj1HF1qzdJlDZVaNIkpO98dKuESHFMMjMFPljODwgn0nX0l0lDBNkdMlZV3pBSnfjGi2HW",
                "9ZrLi73/r6CjZx1opuljRmWEoinK+Dy6xc7OWgedyQNRSkFpqrffNBJUdYijVBobr5L+hQJqCaM7",
                "OezS1AMul6fR8yMyc9Z3sMhKpvMGkYBsarFFv4VzUh4F3bUN9iCjwBqMkfWMpz5OWCk1ef4+Uey8",
                "Qwq04LFjOAdGxCYEiVclwloRNgmnAlWwUL0+9j0XA+LL43Grgt4/bu3GEK8od1J1FKV6xjmT4b1U",
                "+bTYJrUCtpHIwwBn6nHUP1iTFli+FL/pgdjiee5oujBTLFvCwzWtBqA3jwNg2pvvH92HRGqN3cS5",
                "w2V8usDG8uISw/Ejb/WRDXM4y0Jt0/qQkgTUn7vLURqSLENSiFxOycS28A6XAUPkoH2OcsK6nDJ7",
                "RX3yTAcPbHcaF43FyXTsx3rl3WgvgsUeNzrcX3xa+Rs5r0zi+nrqOkCHziSQVLaEFkmSCFdzF2L+",
                "IJk7RdX1Yr+OkF0HfZQqipKxDX4+oLTU1pEBxdIPRqC2J3kPPg9H1mMb61WlFZ51iMqnoTD3KGAJ",
                "EjdTXkV8VwqEt8YDwuXC/Y+QH0HDs8Q+KOVBc4I37A5bOWrqUa97K6YCixpTDnyrUIbTrsy2yd2e",
                "w+LOX5r/V7mCLoPWPzOIcdpCenHNTBmH0U5ik9MV79kAEqAHe7/STEWVPjFmfkR7K3gPpZ4Mq73j",
                "akUNy3mWcB4iTnXqVJ1iGMEw8Aw05ProYH7Eigtu8MYlv/MVdUVW3Je0ukZfD9KsY5wyuC2JSyNL",
                "Eg25m+g6w0/t7KOd2kSFWjB8NgJdchJVFSGGm7yddkSS4ZUi4l9PcXU3w6I9PHIBDFopNaKb2Qin",
                "sm4+toCB0pGKRVehDnhxCHoNDIu6qXqCeJiL4zLgmVX92Q8hNTU5ArEwiLEKmkaSh86n2X+oCKSQ",
                "hKX8f0sLhFjUF9jhy8RJEnJ39fpTEStwwpaKFXyA+5BUg/XFV4vW8EgnIxpmaENjzvifbEtzwdkV",
                "KMLbwIKyhRbf2CXJAJ+1hYLk1NaTUez7HyXeKBse7DNG29evJo+4E3G7Skch5ECuDcgIOrbdSdHn",
                "yLfzlhlPtwq5lwbdKMXfyc1heVFPlKPJT+4BDiTbNYMJguyy83iK3mfZydUvW1jY405ScLBgreYh",
                "3hDEerzvEKWF8/WlRKVh6szOOBRV1LnsrBHvUdC8yMkSXSKeCrj7EsEnz1pYWBxOwCSZpiQMjem7",
                "o7YBwyXG4wk/V73WeykZfBfPC8n7+lPVyU2yMwAVLrIuiFBWgHJaiVT/NA74RhvKxESpHP21vqBY",
                "hrK7r8kyimXnaIVr+8NJLwrid1jVrmDwjUmZHl3Z68CljUm4MxvdI3NkU1Pl+/k5mLtI+QXD1oia",
                "q3V0iatqyk4BEr+Xi3BHpw466fcb24ox46Rb086x4XVMzgZi2FdqkHmYSnQVhQjDuWuOfQZmxsj5",
                "dGAvhypFiCJi2X4Nk73ZGT9PSxUvgBga2ebUT5sAn3+wzjPRppljjVVTj0iKw0smdGrr5p41bpst",
                "8iSe/jmewVJe9+4AhI3T0Ll4z6pAYPTHfejPlmkwfVB5alFOtnFSaaFAZKEG6/aYsdOuHtDGMCJX",
                "mmbE9TUL/H8yK9o7DrfbbQ4IQrMLg/KzfBOYLk+HnFFbmz9wAmNGUmMRWKwEGILwT8vgjGXfYQon",
                "NFikQ2PhoCwrCaN1Qva2noji+Fv+LsH1e1KL21OviCpBYSbFp4tkkk+a671LDZLTBbF1+CIEzKWo",
                "8ciJrwgGLvZX0M5b+i6FdTHLqEGalgFV087EFP86/5YwEDicTh3kELwbegH/4xqvcz+MdhYOciu2",
                "m7Xq8bzTaMaiR9shTcSxLkb6SlVv9Jua39bIRfUU1IRdtLrA0j5YIaOPHDmzvgodEQulirjcMF3r",
                "K9DQDLcC754Tv13nUUgRbP9Lqh56HNOcgSVw7Mnj351lLeFDbZLp+hfqn0XJOgRyVOd57/r1obgi",
                "Vs9l8PHAH2vexiYzhG1r4ZPbnACm6vM=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
