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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Modk",
                "dfCxoUABKDxVgDfyAw==\",\"nonce\":\"vXbR+Hi41oiExwVR\",\"authTag\":\"k/K5UnCSVtXm0u6d",
                "+g9xOg==\",\"ciphertext\":\"neIHjFlCZsNN2ul49wjUrF6eY9B6KZX0HcOw8DmeKkio5A/50BPQ",
                "pUZX53NDMOaAeGEXZTL/3y2LrmzB4nGhqAz0VHiI4imaSTSQ0u6lBk2ClEx3I+PbT2XDxkgojMGO",
                "HCJ6hNPTthcya9z48w9pxwpZbsv111l1f0t/b9qQwQyMV894hXNdhZyYnPl+1vjpQ7igPxi1E9Rx",
                "annQ34B4dNYUlr6uRnFziKewQDNJ2+ADdvgt/+PMlcgv/uibjOQUAJYJEACd3qaKhthr30kE6V7l",
                "kPX7HYjhwlFHvskzfD4v8P7UyM+odhTcDB0U+QdtV8me+xUe8qwYd293Skb43zurHLu5hryu5yXM",
                "qZfgEP/kz2jSPh9sNs1gMqmAKP8Ql6M/uxcYzmAl+f6/lgFykMUdNjmXu+Mk1MC3MW1MNSZc1nci",
                "GDbbtdNk39TURVx+RToUI6ppbbfSDkB8IYz6XAaRVmwq1SXYVC8j6xmVi6rvTNczwR4RmIEh5SXw",
                "Dnct4x3Nxh2tqay0CnfkJYU0UpyeP7DfLmZahl19PutJs4zRVA+YoThfcM54OD2ELPbbmI3K5D/J",
                "fAyc2JYjT/c/hoMab3RA9HlLa7v2q5lx7lFJo4Hr+H1a9TSZYZhua4fufnhogQmLW6cokTSiqTBb",
                "O9/IvqWlO6tC4iz/XGo9YZ0TN59PLDXHlWLQaaUNyOeiOeuotR6vRsaaMj6mtzlmjAqQucc4d2Yz",
                "5ZME7KC/UKWeR1PP3UlSwDSIqRPDNVZk4S8lMLsz3HQo/0te2tyWWrNIQ3mJpqGKKtQj/fluzJ38",
                "GJgFZMMmynKj5oXgfcAxokbD4Lg0ISzUL5j3Gurxfpu0reXVmTXROqVn7c1l0rZQH8k0aDgZpK9M",
                "uJrri2HTtRETg/r7dxmu479YLcJ+thgutQQK1kZU/zJETWy1Xi9s5x2H7cuwgN+r0vZmqZWMgJ5T",
                "nSfKmrTMtfwHC8DtCSADfr/dYN1UD3CC5aRVMl4xMuw8C4ampCKeQYHxyEK55Qwm7VChuFkxiham",
                "rbMAel/Dggnpg2UhFXiPFV5JtHX42yY4JWUMnnNEwsCx32x+gbS+Bd8QajWM9nLVDEeNsD+N8kwP",
                "2xY10mRyFncn4Op1N3VghvEr1DzJr1MqHFRkZVwK1DrCjnn77DX6yWL7hQsCFFvmdHAn1e/BS6cT",
                "fzKlAmhearCXkTwTkfX6bF2Bb1nwfa/zMVNLUggwKOhIYx+6hSiMf/qtR7uz+mXbs98QE5bltSua",
                "lpOfmCLo9mDhmuS5G/LCK7JPpRjSBWLgSCK26Z1xCqtQqEfLZ39oWiTsJor8IRORRdwe2h2V4JDw",
                "MGIl/Cd74C7ev2rbCfn8SplS6t9dl+tLT7hsj4yFdVMhTnzYXFpAbDxgsYTnULi/dme6KgJk/1tF",
                "lw/3ReQmL8nTqwZ5fntuiliX6PLlhDA1XymYICcewtvGfcpw/PdQlLKoX2uqMdVZzxKpOJz5mPVR",
                "OM34ZedVzlmvDRCjApC9c1lNN7xYBkoEhj2rnbrdb2ESp+wiwR6lveDLvJn4FEkyINjezHt3kvRN",
                "2VDa5oi85CvLaQXa3rL2YJDwZdt+hs1SKIWBbJ45MA4g15oGjxCRHWJGt2+J/igoY/r2JpLh8XzD",
                "u06jqbolqFEVgFaTey2QwtTvIVaL3Jkpqj6cvoPVIhYPTjZ17JtkHBeZ1z2I/1NZysCQ8oJ1n4ga",
                "RVUiyPvH5sLAhp+Dd2Kp4sb0l3TJM/9o3iPykTLWJ3kXmXGXebI2cmtL+CtBsQGz9kk4X50/cyry",
                "oRJ84m2Q6KbExIOEof+zYF3Rf7vwtt5NEDwPwS05l/1dixtqnOelJDpsCStlHMW/wxN0N3MVLUOp",
                "bHIUfxOrMJqcpiN0XctEfwkjxHK381CY7UtLjc/ceAvLvxmfOnMznpCGh9Pz8yses7BNZQT6/Ybx",
                "PUdm8XY9attvvn6LJQkTxvH0MDsIDeTp+bG30uzm015YNJspGBM/y+B8vvYr4TetiNGZL93l/HxE",
                "B7pKTOGN8w6mwAW79HPY67JSKDd1ttNkQ5U7jp2hfiaf3/OxOCiAA1XO0/QhCr0YvHme1zUjEy6u",
                "4Yi7vMrPNQS5gGtpemnd08YiKLPRjFOBMO0SAUXNKOAiv6VxJFa45u9w+FhyxbX1t8DFCvJEgHaz",
                "Wymo5l3PHjwiyVJEB40mXzlGBTG3nQ6s4Ec9OhHwnS6f+sGQATsfr2VRg3wKqevan7jolnngLoyN",
                "3etPYA8i2WAR4qTB8E2S6gKl+RGcVgPS0DTOKnXlJlEnERvsK70BuoI/NfwWyTPpge9x5uhOjALC",
                "ouD6c9xV0HHEK6YAY1k9paUjc49k+j3jtcEA9TIu+3LGsgbZcgaBQhUmdmPqDW7Sb3zmZYFE195J",
                "h6QspeoF0Yl47UkWQxBhpd9aXyWI9qLVnpc0U9Mn8vPs\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
