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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"FYd7",
                "tM4e8uXLNXXoffp2fg==\",\"nonce\":\"HDjSOFWGBi985nJj\",\"authTag\":\"qUhYnqWTS/kYmKTG",
                "E/XQtQ==\",\"ciphertext\":\"7mk2ikCM0alPz0snS6IWe6gz3eRWijTGRU+dE5HeJmH/SAmRAKjg",
                "PM8ly61QcdmaYT9fgY8RaDjmzeI+W5xF9gvd1nkhASDfSFm+gyzASRDXKbhruWCu9zlT83yI2Dss",
                "Ar2V3RUZUinZCKmwZf+hVH4Q3ojIf1QhgUc5ShyMC8a3Jhu/XloAzkejhI8a3XKrb2LGi1WtU3SV",
                "ErMFL90a/Dx3CdDaYCX8pwHvMrCXlktCAVWJ3BRkZdaUWBSsIQjhh25NgRwalvL0ZOy0kGwfAO2y",
                "jhgq3HvMvMQzWcFkXOrp9Nz9LHoBz9inlUjzsxOxPxx2bj9LGz8V4DoeC1czHGH/Qf9Mug7ok4Ts",
                "7RqD9Qozx6wakAvggHeTqeARcx1G1yqwfK31bBFWWaDTu9h/k2JVa1iGuDk85lYXXF4PJ3dEEG0b",
                "4dZ9C7Yuz3qNBpJlAAqzkKk5IZibKrW3XJ2PApG0Ck+eVcAqyB6cg2MAJKv3CgSbCnVSvCQvw11p",
                "akSylSxcC8yQ2LGcfiGlwv2qqRHM3eO43X2t7rYkrptZoWiPyl8TpjUxUQ2H9Lab0FTDSCwtkuLC",
                "TbyO7PeF/AIBTh6eVetzYDS9z3jg1qKRonHDfPyFKbJTCiynvAugByZJVCZrmgYrWYjvB9g5a4Dx",
                "qXDZNn/WoKJbdY4fXjn9wa+VZiyyz3BGmTzrxX0PXK7N2hfNkdKsIFhNIWEY9Oa9UJf3qrDmVKw3",
                "aXv1UuWkcflVA5FXOsrM/gEBcs5Ts/wfQsZ/Vgh1iMwx4mbpFCxNiDdVHtJFpGnNY/P8NqVqext+",
                "T9PCcnzOcseJmd/23zr6sroHCNbBiUUHDv2HutyXkzwgYGjVGcATTA+q9WwMG1xZWocep3Dj5S1d",
                "HL4HRU/s5ju/dXCw5AP6HvOuWmMGYfUlt3B3mu8W9HzPDTqOOjKHo7YBuj1A9BtztiMKs8uiqyY4",
                "onjhacqalj92OP16VtPqp+NYj3w5xeJc4Ijku88reaxp8YB6PCHR9951Y5BuLp2WaP5cfASEDhRa",
                "NkylcFYbpQs65eR9iJCyO2LNZ+YtWIhG4MfMzHsgRg4UnJubdMeQ4+8zfHGnrQ7DSkQALCaaR69q",
                "jYgICvsQk0nKEw6ZgbeUbNDE4Bo/2C2/+nvcwede0j5A/a16047XLCxh3rP47jetqetB0RDNF58P",
                "MQXFoi9dXhZ8DmBLvXM49p7gHlzmmMSPIkhf5HbmupFrRRHCnX7Cq4IV7NVMKiGKnFg5xE/vCzfg",
                "QwGU9tdX6JDxLe1jqAAr8UfIxCnAsXR5BCSyE/kFW8+yjNVOB8jjXCbjqPRc82MPjvYXOZQ9d/wj",
                "OoO4Smrha52nzub1QZ0xlopTB00lNhDw6ai+or+UwHOwrfXovOLx+yGH9FEnztXqFI/ZjJ4dhoOb",
                "G0I6KSk4rXk08/wvBMHs93MrXPP3n5A+2xUKGEGWBOufXDqsbUpjec+lPHraUvNCsmY9Sp8uetYU",
                "lOr7aZSRW+NR1mpIPrm0UFhVZ+Dje8cf5Uu9nwMuRrt7xVFapQcwRTGTM7ewJLsJvAevg6oYZNsm",
                "BA==\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
