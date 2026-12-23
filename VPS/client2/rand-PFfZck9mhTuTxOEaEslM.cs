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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"N3CO",
                "44q3cfW4GC1j9363eQ==\",\"nonce\":\"kb1yRvvzTZcsTJ5s\",\"authTag\":\"xNyY/vixx8CqM3Fp",
                "oFheCA==\",\"ciphertext\":\"G9TyxkB9vNVFAZe57gCzpbNkvhrBIOqn2TjtqqQCxOVqnMjyCBR5",
                "O4hsVpFxL0Sog56sFBaycP+WRVLKFc4Se4RLffOUSlXHgP/g66je2VZ3uuoHTANJNV55JAEuBD/Y",
                "y3bj6jBut/lPYgd+bUZjiiX11OqyZr1gDS/hhQYg/0Kv4Rx66YV5Alz9w/HbAfdL6M7padTNGVh4",
                "VIzUEgvVZjYmMXSTNGCiQcIlK2MKk0Ca5b8pjCJDGRObk8LPvhNuQJsm9kea8dDK33K7qFeAjcgj",
                "tpyuqlSiWetop7DWulvkJp9WofIyJQlu86mdFvFzJmeyo79uLY0z+nd6DWjaj6GQasJivZXKHV3Z",
                "eWTpR49bXuh7QEA8G4OIwPX3+lrY1WWth3OdyWx7hoLDCwb7zAB3oZPipAr3GShzIpGs1WG2168B",
                "EqHVgyKcCvGHTwP1qGmgbwMZbU3o7w8cO6Ine3rtLljRh+wvWbZfKIhz0mZss7Fowbsdjob6iXkN",
                "6yR80+hoM1oyrQ2klYw+OXDdJYBLDtvltNU7EL8dnnpsIYqWwI/1NMyIJ75MaJgKxf6U8mCqScQA",
                "YWQa57jPEU0+aSF+y7gu4aWHwN7vHMY3GbLt/98eclGzdcW7w3H9ti4Z4rb6+l05a6+4N/rYTDRk",
                "/VPFksKRSvQr4Sf46m55jKET8neenI6YEqnYQiEUep1PUhGbtTdH0H40tqqLuLUluBeTujXwPpUM",
                "/+AYUVFaYtvWpR0wGJSjJR1Z2f4w2XxHcyWMoIn9L26n1Fz/VqGylI3h62Uls6nwXznRqJVFkai8",
                "ROCbrkKN+FooZn1bN8Z5UkatZTHNeMk+F87TAc5OnGcL14IbuZyNKGF75FUhxWwtCGe/pNOF1Ref",
                "2Dz7HQTLeJSpUQwZFjkujKX1KQNRyq8ZHMHYiXezzbu0P1OWc86X8YotiXFSMlNbedqvzZeJCaoJ",
                "e37a9L5j3lJsrLR3w4YHcjsEWVbA24bhwItezPqX+A1D7H5NJNcdk4Eyhn6egj54y4jiflTgcMMk",
                "C7vJlDHKMQ7f5TjQyx8CfXSAMJ4IyCLdX4LfgbXjljOa4mlOWUlAdpwinCaTUIc1q8r4/Ct8hwD3",
                "I8PAzACLEFCcopSVIy49FvSrsHd1BMOpLPdzl2hkb4sS9+niwOPwTqX7dtCscJjtZcyPEbhy6t6z",
                "sbqg7qwcpjjuRpShn0M+9xrwX8QbkZ8rr34D6sQJCXS0CtNsV8Jdw3qylkdygDVMyTiDwqENSvm7",
                "5i3pv/NqXUs41mCo6HGj1k7EVg4/QDE1YhnkS5Vx6LuFzCFYxcBbDtBGmk7JdEuHb6BEQ98u1HK1",
                "ucf1DOk/w4SEfmQvvsMvex41gKD45+n2cgre+JuDbYEsh5TKH6Hm+fnvLbLcn1SjhDYR6Zx/jPO3",
                "Gtq56bh8Fq1uCCZUeJEohqqyc+DJNn9/yh1KcRnfCvqofdgXuT6oOxYNMg4mIMyRBmzjau136r9X",
                "wF2Vm8uEwFhPlHg403QVY8Mbk/mPcoLFLLWZnFO42SjDuvZmnySD3iNMJyJBGpg2puJhLPDxQP/+",
                "xhH6QfaWldmGZj3m8QbsTR0yyyiEw2WjYVS/+8QuCB9Kus1Fq9L7Iixn+r3F39zkRzsaGaq23wwp",
                "ZJH0hbTNASw2FGRox/ClJ1dMbjJttFfam1dFB/rngnGLEVNJ0vQpipimuPIPi6yfENcpdudbYZ+M",
                "uDoJgNVLfa3m/V1EaDgcTEJjMwU9pCn3IRBij+oysTIfTXE0CbH3bFQJRp1N6qnlbTi2nckhfvbw",
                "E/rLLO8nkcP8QFx12o9oukRiAVjtB0rR6Gjo7nQTCamwqa1ddb/iEsHRkP9CAN33tZhecoJE8ZLU",
                "48EaiKZhu3KdPw3xM4ClLtApIKnZMHax+OikWG2bMmcw9qHoRojw6KNesjXmjRHvr6p3YrHhOssw",
                "LuxSHsJWho1C3CBtaijPTJU2Uz8Y2+ScMeIORzdFiHymgOTqxYYNtxlH01vXLLmSSnnDR5sSgnzj",
                "LP2W8xAv7VPYWOeNJ4r6TUnS5AORfvrFRNon9nYjCg157NgQxUFgh4Hvh747vs2rhDCsiASzRiMB",
                "FBmBs/1+0MGgmpvKSqoXHzmwpLvU7n6VXsQ5bj8trFSLAXGHYupx6SY0s9VACAYyVM1UhZwy9lIL",
                "6896D6mBLPvPpuJq1U4BL5Cx0g7kVmg9X4J9sWafAx59wU/K9YcddOIrRc3xcQWBmpw1LYPLAPSs",
                "luh21Kf7p7syFLQPNwoU6jwTfohTkBU83exY4PaxsyCuPuBUXSeevifFpFrj9VK1DqurhDYYKv/v",
                "I/XvhyfRrDv0gET0UbJhylfnsRbOB75oyxJ5kQejqrUtGpbJQ4j2JTOqYXTw6YNzQjptI0AG4Y6S",
                "qjfV85ksXB4Xpgn5js1hWyEDy5XjbxfcR7ThuUvgtXmd8tWy070glUvUzCUTi4N5MiY4glDgyuqC",
                "ql9jtdPQfFAg7tfhsWkQ+z58xlTkzcgANZDfh4I3XoWPQXt35JtRdhQfMbHqQm/zk2/dQINN59/q",
                "xl3Ee67QpH7k5f+7ANviXFBNDRHc7OqTPQHVizIoVimt+EszTxhcmp60EpoT5lHBoOBLiz5wF4Iw",
                "FK2urXnUsHUeSMqGDcjxwCv8LQS6rDHCTGsOg6oXBy9RXDcvWIy32/weOkQi9S1G/3xdC3R8z0pM",
                "wdoMNmubsyLLZIXLjU7NrDYdVpSIgfe4mEHwzwW9TfA+xYpxqXxiZgDNenMaNUkE+K+CoBF6xcTT",
                "yhSTmc16cRK9ppr4Qjf3m0ngHY27tBu79f0lG8C5fCJbgUErCKeo+6dIkSz84AYjG0nqkHAWp+9u",
                "aUynGQFYh1nzTQ+3d2XE/PpyFOK+S12n4ChvYh2ay2Z+1Dy5N4w6qlpKhbMGTF4hRzcWjy1OAvnq",
                "msRABAMo2LX2QgGQv0/WquUEVLA9qbrR1cny9yxFd0xIIBuojoU3d3t0QnoE8H71VCBF6+pRM0/I",
                "G7sn10FHg0BMTMI0/1Hufd+G3RcUU+2jlnh4yZ4N+/wMLioRRdhn5Z2w83StihGBqC3m9B/SpQRe",
                "PRJ69hEhNVP1Qqym0cstEZsiZc5Gq2nysmsYaP3Xc7dZoCo2JgsKB8WrXFjHnkfYED/CuF3L9UVf",
                "9+wMTUBwuOfaPARUUGVdXwVBrDAFssxex53Vru0px3+Hhl6pYqDMcYgXnJce75O6W0wSmb+yGtd4",
                "GXSFUs5HZKCNSgPC+rWy2NdgjltBH6winUx34xYqD7P0mDFsND9Y+x8W1jZVHCmeaHT1DygtkTUd",
                "qiGwsE8XoDTGdFjK3KX77MeD9PK0GsLSeYNxwvyo/CT5WJEHLxQMZrkCtAXU6sUNhUHzpyTJsmtU",
                "qt1IJpo4uR4vGohTWg==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
