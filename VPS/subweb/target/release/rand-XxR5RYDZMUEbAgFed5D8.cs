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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"FShp",
                "+khQhjfoKlE52XlImg==\",\"nonce\":\"3tT7Ic+k9O0fgU2t\",\"authTag\":\"AUvhnn27u4sfC6qE",
                "xZs0+A==\",\"ciphertext\":\"2WeklZUZlMaKmSHn/5cSOD9adrrZSMYTwSis01H8bz6WQa/GnRF9",
                "9JyYZbWVG+cytwuIRVMC6JciyKWLV6WNmtj0VFCswN432ARVu0RG2/El8d4I8q7tkR/Iu0XAbLJ4",
                "XBbK0oDjRhsazetW9TfJUUoX+Ms3DuXe06Dqxm1OXi0H1fn9GBIsqDXqjIRLdC33eCDRGh9LbSUC",
                "ueVwFYGs8XHnrjyk8Oo9bFSsiZQx1JQbxtK55GYhBIPDVwRIh7Zt/9Pe//79s06cRF4WngrQLNkE",
                "4LdzQgfKFkEQ4ZSaprWDzoLQyRECsDuJsDrRaZCJyBhaMfCY0Bei1/nsIj5Y+AR5RY9wem0PFypD",
                "DVYaAuZ0PQnh+c3LyfsERV9+awrSaD5fnL/WSApKB2y+nPsu3A6oHCYmbVTVkoIxOpH3U09Gi7hF",
                "tak5LPRw8nYH4yepbGH1CAiO7V+MuHPwHaMe+0/1xSCi1Zv7fCEt3CzipYVALus5ML4KK+mj7Hrp",
                "DGwmP/PnGpmK2ET/cnT+VMG1zLn0hDhD3u4KdTuMUO1xKFeVHELh2Q7MGj6B7PzH0PQygjrj23D7",
                "rMrmJrVTt+k0ZGP+bXKOyc0gLpUSYKpaWqoqFydkuAkoxbJpjQ3tJxavi8Seecapqsu6QmGwwwVp",
                "g7cblKlbadyPg6uf5xxdjkuzoCRcCV5dFAVHsIR76PubwqN8yeBErLAkVnquhfN8tL8OMKOtRUuQ",
                "zXWwVsoh2cYmsqQB1WpTaHwVmStSBk8yOLYUrJxedF/zMnQY1Ma3hsUWIYUwsyRnqGhXBUEG5+Zj",
                "OYUVvEc+O2lSgzn7K22GZMJ7OzgvUEeze2HkRIJ6e0psl4ynvVqN6s48tRhKeun/WLtfo0wzs51e",
                "OiNyQXI3qt+7qbif28c+hh38DFUraWSRotYNhz74Y4gTyG2+p5ky4NTILkAWL9W0huGDlTYmfWUF",
                "UuAXZfaKzJHOp8NydEkAQBLt+KQNfl+AcATp+9imy57w/zZEglwjaNDb6NtZ2fT22yHUrWisoBrc",
                "v2STGoBnWWKdnlWGx1lQvWR3E/050LrRSz6Y4uA+m9JS4UQSphvbMRqPdvYTehyu53+Orw1qTaPc",
                "bMhd9KcOiY/lTWKzGDBHiaaaXS9u9+mgR6AIUoSTV+ED8OoC0t+k5B3uMX01koT0Xio2R7RYhpUW",
                "elI9jQnXcOu+uYPiVQdebYLs2FEqfnKIfCfEmXAe8AsmZyrdIbXjFWZFJh4Q9Hy5DAkGYYq3CZZF",
                "6Wef0XUh1lEQA8Tu8cNtWnzDPySIl8djg7sVAOuENK/7SBsG2RW0b+gHNeH4vFxEvEAZXPrA6pk/",
                "xrbqWWXA00FbixiNCh9gXPvE1BWQe0B5MLRmTi8DSVQ0u/fu3T4qgmkHKNsEBIYyavvFwUiaExHZ",
                "es7ao4vw8NEk4C/pSOrZ+EGW8aCPtpW4T9iX2X31c2JQZecsnCR6sJQgMisSyjFcVpozuIMV3SD7",
                "ofVCl9mAuVwilxiXjxyJyOGPe9238fAlDfKNyGhlJZsC/c+anzMh20jaID/loi+f200tH6bWIakR",
                "dWFbYCuz0p3NW7JLVurrnm/kbuLVhGwbd1SoPgRw5kfUrWxz2KsLJmfqqeAEMYr3CBDLcsuAZKAr",
                "lerchnKneANfUAkiyHqQu+0roCi1\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
