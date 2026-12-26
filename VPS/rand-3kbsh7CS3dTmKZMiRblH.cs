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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"kLtH",
                "QVuXOCP5stIa9f+LEQ==\",\"nonce\":\"lRlvvHywJ0CIb0cn\",\"authTag\":\"VgheRWKWo+YUfrsb",
                "ALawMQ==\",\"ciphertext\":\"N3ftBLSS5sPkziFp0BkyjdnQfhneK1ZmpEv9Y7xDXpz9QLdxrbev",
                "t/hY2vQK3Zk1xW9HJ/vz4xVzw2QN+OLA9TdMNcrheOTZEn4kDko5rKgjDDCYcYHL8iz6ghN8V9E7",
                "TocIvWHNVQOYhzSe5l5IOICfCzddZiT/3cN5brB1X/T7NWvvr6hU4vyOeBRliU84JfEiE/0QqXzD",
                "m7mcxVbbmaULKZkjkmWXXg6jj3uM6JydB+J1sMeyUvXHOjbgNR+OoJp/EI5KVw7hJsnLpqZyY/s9",
                "vKeAllN1j/npsww/Uza0VFT1jHod2/Z0BApqnlyJlo9ZmMYq3H5Ev+OphKA4JYpxfWjbFNUAbC2j",
                "G17zSXK9K06sjAf/zReS2g6/TratmMIDBljwT2QYdANpbBzgmHzoOXwLiHBam/Gu+rxVP2bNZ82J",
                "FgUWMcsjTeolJraR+uHU9c1OjnqaW1yWJsH/tRR0t7Y1tYeLlrOoHY6UYsa6qHftPKBY5YFJFDA3",
                "YzKrogo/NUBLyruHFdktRolcvf/N4Gb4T264kqr/p0zLW5aKDBTpFc4aWSG+lGPKw+5rrSpzfjc5",
                "QcMPBIPXi3OQIrURakj9Y32fHk6FAC2OTxuJNjzK20x/e2Q5Bzfp9mVR7h4KclqwkhxP70NCxjLr",
                "pYRcucCbzibCAcok3L90m3JQX22XJOkFSGjqeqxz+n78QpzwA9DBXZssCkjxmyra6w8lXD6b8DRL",
                "4C/X1qB5I6ycy/2yolchAOH2wDl9R+5ixNpgeaOL3l8T+AMTtBvzCLxPyVF3tnaGvLOtydiPdWJd",
                "xT6Y0ly7cu2ps7MXdC6lbH0Ju9IqgMKfbaI0I6TlCjH2AQSneZfQg52ZgclWDRLf0goaJXUhZd8E",
                "dwqBaS/4RD5DuomeFm9z5q2bjdS7SCUigfPutOw7COUJ8zmHP8H8JIOJcRz6+Zoi4VFTQ+v3a1Jp",
                "Zd+NVCJfgOcDh/jfGIMNHIbTWRHa1c3z+bl5LUhsjA8Ru0gl2aLWrL/m2t9nx03Nz4XsqliAemZA",
                "v8CTXfXs+hLnzY9sHZFqUVrOCeu6QeynvSY+IR39TJ1gvFZvPB4JcUE8tZ2ECfymUt2qlLW9JwNa",
                "jkdlsHIFVpMx+LMHb4EzdpXtGNImSVAFZsTwFV/+Gauly8y/He5vAxVjVXLJv8FSJqVuO2oRGThV",
                "IGqP4l6cHVFfeVZARlaX6G8ZxvN7/BvyBOEb0ka3Bx44Br1e9DazPWxE/I8GTzSjE7V9gBiKtSxG",
                "0ilpVMaHjoxSE6nmrKl9M/Z5KG4kwdr6mTC4CR5Q/kZtn24dD7tdJ+rKF1NwU5r9TCJLeVAcYGoz",
                "iCQGeFSL0FHYMcD5d1gXcKh+A+R4QCBXG3ojo2R9X0wgbWq013HKSDFTLHqdq4p2qGQpY6/e0jwy",
                "qPNIjtTmJWM0uToWCgbGUiLcF3H0m1dLGok7ctIyrBQjZhZHih6U269AhRsiSgkZQGJrpQb5rue5",
                "3pfmTgO4b+I+pkw7/AfMXyPWEMzJamAYSkQdsb1vtIipY9tCclYEGJaAQuhFxU7aGrp2oXT9Mb0l",
                "FscEe1q2uJdDTIoyjbzLPiZqWYzzLGwicTQeF4fPbiOaLe1641E8b64Gf2Pwa7V0TwumBhT2dOro",
                "TMXcTjZThJQXZVQiVi+JsnHkPYv0qCmLQcf1e5kWlWGC0Bo+VIB+ZF++4g+IjJD+iLnf/XrsAeok",
                "RnnBnzi69uiOLU5e1pRhNvcyFB6iUaf9MFPb/4M1sKHlJTsb6XUU2ewgKPYSKiCD/OPidOPKF8QM",
                "vSQhip1yIVw99m0euaOHeGXLjXfc7ktilUlLAJPwAg9mp3ItGDGHtWImHIAY5LIwTJbAhLpae2aY",
                "6jtMBdhl9b2JG6crwJN8pS+2F9uhRAf6zjiF3ry+y/zGWi5PbKBUQp7yaviPtO729D/3U3oCstP4",
                "tEPoRjtJERiXqiH48OaPq3n8yB6J9ZIbalZ4Zm5emz9VLjFWId/JB4DGSmAMy2NG3F/ju9P4/QEh",
                "80x1MFshFnxCLwMpb2YsPHMa9DVcmbRFtRerihK8GUagqi35lJWdQmbM2VJIX0fxki0zh+mJn4bQ",
                "vRPi7vyyxRWlO938oY+/AdIVHM9m1f3xAqsyTtKKqd/uLwClM2RumceGvWPcbVFtfxeqzRrCQQeD",
                "2DK3ZAES8Mx6eUp6gdxKekVH4OrlhggJo2E4LQJqVSKs8CepbTJhhNkHYc2S5FFZGu/6T44mdEkO",
                "zIXRedBnXolel3zaM472OIDJjj4921TGm4qZYzM7C2nnGD4TWUbnW6GiSwWtEEZL+fDiIwGiARyY",
                "apuFAWZ8DipmU6XCilIvF5uAPbIGLuu7qKFN6AXmcnItgX68O3bNYTPc+0UWFH1jP/cXBK4w2SWB",
                "+BdL4Z+qlqEu2UE0z/AIyhuaDZPwRfqC58bbpBHxM34ynWLjiq5Lw/+9DA0+X4lPMsjY3OXSehEs",
                "cvE38fHciqIIXv6lKz4xke+URoHleZwuhySoEma/72wAWMazvOQ/1aZDljDCcaFrsVozUi2UmgMs",
                "flbZzyMWrKS6JeGCJ9VouRPcuJEWTOoAJcDRG7mX0Z9fMMT+TUsER5iP7WXu2Z2Nc4BoiggDs5J2",
                "ZXN8IXhqna0cP9EhFFwa56uWNJQphavHjb5o1JxbN+OCTpK41Wv2dtwslG7vBLJRN+9ZAtggy0F/",
                "a8TheAM169fvpw7sfxdI27hlvBSdloeectoNCxnswHQLiAdRUxhpiFD/uNPMN5PwfbhGLcG+2tju",
                "ljVklGy05pf66mUmJ/Ta6g2PdeRl1nSREvGnvx3qZEFaWKJd3gcJqD1AulbttQ3OFITKNIytfWF4",
                "6uKKrQqm+vpHK9F7J7+1OjtjWfopkxZdI3VTMISje94SuuDq1fVxDnMLHj9rEGiqQH0Moz7BG7Na",
                "Y1AO4Ck8DueGNfZ6k1+kU6PJlPS7N+HnNVrdSFBmLJosmeAfmcbpHmhTJW5g3okY6mdNExRj2VdZ",
                "5fpL++RUS75LG7ec48N9RiBg45XZYy/KnvwAS4RQyvfFOQ==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
