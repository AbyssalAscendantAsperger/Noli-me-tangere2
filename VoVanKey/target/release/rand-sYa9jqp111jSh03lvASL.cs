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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Bul8",
                "2hip+rnW+zX6GCWX8g==\",\"nonce\":\"uOf9nYMp6o7EjY0b\",\"authTag\":\"xOUickyZmdR0wagy",
                "BT47Qw==\",\"ciphertext\":\"QcmKgETKZVnEewU65Y3acsApsTOpha1F9Vbxrq0YzDqVoZd5xpVc",
                "/GgXI1LlHGitK5Ed1ARoU7/0hPtp818pcZngQBvVtx2clk33TfETVRqja+RmM5CpsGJqrAPif2V6",
                "Ra+3NqpB8DPD1CTEiIBDkc0OLoFlaknQb/y4cXZhDXPBwfXZ4F/GFR5YFwikIZWwfwKR1xkJelAF",
                "mH9PltjQIM1GE2WxaWFFsoaV3EORKi7LGc0ayoE0F0jeP4DSDac+BTGhOUxYlnEGmSzPzPT3U8Jo",
                "mTGmdf4FOin033YPu/AnP4lbfMtQwm/X1Emo+TBj3gzqHi770LDzfkTb93P7oRPgDeK2jDweHqdY",
                "kI2AnN2B/Q5z85UX9MA5ZtjeFGlXrVkGOTPQgaKMpOaIGRa6SHDwo2OPHZ3lst0SfCu1+J0rW7js",
                "Sio8Q7U4rUyNrvx45TjIyqfBk5sOZnErmZP2nIUm+sisj9vQPFhep/PYuogHwJcXgDZsDr78PsJU",
                "+6D6hx1GETO+orSZgdQRQX5tLHhOcDLA/dchnb3lRK1lKQMXLIpGNoNR4GreFYy9j6CtnAupYzY6",
                "yLOrv03UdJxU0MqdGC9e43tHHn+tBpKlfEbC6RUV3CZkb8L8wnjQojGT61NAi5Oy5EHDbuvzUCkt",
                "+pu9MdErep082Jv1W0vn5i0Pkbpp5ycDtDyohe+sRq7Zd15p3BmWPxRfVOHOh8C7RW1c4Z4HNiKa",
                "WkdHLP9VkK9MNU3aMAs5sSeGkU5BmpiKlev1/J0Iy9aLmYqBWlnMcOd3eT3xs7OJl8fFTqhSZOGD",
                "7pdK3k21wbBk0MW4W19pC2nVmmCNUQnfeuIIaxOp/xV/bekX0DPtechOn6/ZE4MY7WE9NSSsBmG9",
                "lExZu1xRXb5Zz4+qCwzOF+g68j0VP2/FScAzfyIiUWrQFcW4O23rTFCmqcU/37kLBDFz8VOlVBYc",
                "XD2V56roTae/qeOSAYfkE/jShu6iJ0Qtpk34Ipr2TPB1IkyD78T/yrhn/OGoeEyHgkQx99KY9jCF",
                "lVbRKNALylpjSOSj6s7jttexgMIqnJhG8xLVrNzserjHNazUXhtIeflWlISJX42wzFY4dN7F1khl",
                "z/xyTKLp3u5blqqUdD08iMABJpNwv5UihbhKPi0XCtsjME1V1dXWBAmNOpHAGC5S/cEs/b1pz+bi",
                "YB+4d3wZXmNPEPiI3KhdkQoHcSTyt6ZCcsq7kiVVozRGlWldoUGVPQ==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
