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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"+ORX",
                "FRyVLlId9AjJcqKCHw==\",\"nonce\":\"gL+jxCaPSfdonzSr\",\"authTag\":\"epz7spPyESNdGRy2",
                "kDFUaw==\",\"ciphertext\":\"GT0/aFiC5oaovAxy/FsmuG/AIiORPFMCR0We6IkkjR4jU831vS40",
                "i2wC84p6/ZZCfbgRvvO6EUYNBxhnZvxeUhaOiX8BeDwW+8OmF3bdU03rZsASrNzE102YBv1mL35C",
                "FMSm3kxF2OO9KYBZdITcqph/PizbXuiJEayvTlms7J7rqhwGK4u11/KM9N8JGrTwSUSQDITUSwVj",
                "uq0c35FffvVWhEsMI9pO1gPUUktpiCLQYOka3Zx5jaLesa1+RSMCdxfcxMa/2P2j8KZiHo0sy7YA",
                "iKqScSX60PK220oW/bDNXIVNzxIwoYRdUsHWPeM876DJJ33sxltC/DfefSHETAt3PFidPCmgS+EB",
                "hxk6r5d67PvTfpvuV1DN+85oEVWo8r153D+6vB2k4ouadwf7rKW61HD6BGj9Jac2I4OY+1d2qym1",
                "0Um8Fw1xQg4Zw1lM+Re28MsVSfjf74u8hJbmUcVWu+V96+d8TQ8u+IHHQ8O7DeK3ewrUtjSMDTc2",
                "swM+KHsmwEMHYhZYu3WiBty5dzWFFteGtsqp3nObShubH7MmiEiBPWA3TzqyIpUdIcTiC/JZj0hz",
                "0X0zdms30Uui8CBbdShOLq53iWi6D9ljwXarLnVIOk7DR/ojamg4KA/YN+uTarqeqf07Ssui04P5",
                "2euR3uIRM3CgBWSy6phP/wcwB7Oak4riMmPXa2SaLBHscQyau85TGeZ96uXqigpFsa9kzMZ17qPT",
                "fNV9P2i9IKVG6CXid6iVRrpYxPiNeaIIlhawLFyqEAL9e5GtvBwsF/yyUP3pwaK6WbhGFcRdSKz3",
                "XEgUJeMIe2XNlo0GdOanFvr7QMSmT2vED4q5kHyNjpT7nBrKMamNeWAoyk7SSCPOjDrTZNr0ZmGI",
                "+MTmstUgyCAKtNo0QD7pzXX41CA5ScUzkW5lRWHc1HWfQ8vIG7lxRaB8vIn1hZKQN2KDEdnvEgNt",
                "lcAUm4dP+aoPUc0bh7n0PZh2Qpy+Ex02MFTmG56rUH0X952L1+rIWGiAWR65pvv75LVOM+rqv8+s",
                "et9XF9gk4HYz5WNMiHwRTRrEagbRRpJjj6GSkPfUUf+mp2kXXoNZnPfl/UVJyTBp0L7ddTgRh8DB",
                "dG1ja97LLiktp5a4rbUjMpsrwgyBxXLfYEsQZEmU2f8S1NmzsUyNFC/zvPyb1/uSD07Mr7p+C0ms",
                "XeKCYBIO0Q3YxALprOtJcY3unAZeyEux3pcPyvhbkUOA2uXzQ+EAQ3kowucxvVvFMp+qX/v1kSOt",
                "ulzd8Hy9wRpCEoubAlSgPK7uG5HcPDqBV4hzt+5GZMWq69ERt1Ebds6BqySZAO+SGgVhjlmC4TO7",
                "zaBq9ZrPm+WYwbPEyvqj9wISgNHJnQDzn7YYyc2afy49XX6giE9RPSfbPm4nsJnLflmSMoUmgu3c",
                "kqbqrZrDj5tRUO5wGsOOW1vrzcKfe/12VlVXUCAElsxGaZUpitoEregm4KGo3zCNTTQ6BYLLDA+M",
                "5WGhyHGi7nPcS2Jr+xMcNEboxVp6+xrES2+PlvHGiUXutaFCpaCG5swYrV4Bme+dAYp+YwNnOY7q",
                "eyad7EdkJVUz4bHwyGe1AAWUWmMeXw55VM2P4yD6p56PqyeQtoSzR4KefzzweL+1svP0y4dJDyao",
                "09p2pjYvEAkDR1TmQUJmaRanB5rct5EQgxTy5tUY0hljfx4OkoVHSYmGWyIzccLVG3e8e/vKlHZh",
                "n07jD0SjoKrEQ+zM0ZGLcTOZEJbRhwaelossks+auhkhs7wny6MYthiBm9rQwlG4sm1jMsHfGcS7",
                "FfQozyIhq6ZsC6Btu7NkXC5jlJddB8YfsomLOlr+mLw7UnNxevEaPLAOgKNzxrWRN6Cx+bF8TAC3",
                "k7lp+PmAJvXpUJFChtAjCaBx0igw/h1KEvRzx2E47VR0SKQjw3Ejn/tRYd6zhM9dIeS0/1y8DPo5",
                "gZzjVzfhh7p8g2biIy6b3NXgAHCaQsPaEcYsKob8u0LsN9FJHKKZlla+7g3GKXLh16cGES/jT/Dr",
                "iHah5K8esjSoN63gt92TozmpCzOMfXAG4R3lz4d1E1LmrjdZepNMT4RgQw4+hog14jDO8tkTfziH",
                "IvnBvGnWcBqwabBW9x2lYk04eHuZcSJP6iwqWkI6pesTySB136lWe9YVHBcEdBFX0YjMqtVYlyqt",
                "fq9TG7vHQo+n5/Jq6ZH5DNGZnnjQpai/ptJJTJDD4MKDc0mDz877DYxa9INDPTqQoK+B+Bta8TjB",
                "skHO9hQnH1ro785Wk4NzTe6NBPDW4TE8zqurpkl99f887pWNgYF1Od3yJo0qND2KWdHyF3ldH83d",
                "0S062RqEvTrrMVnLb/S56fjKoyFf3+pMjt7DjEOOvUwhQeVAPsEuwjnLzeS7PYC44sw2DgxP987V",
                "B90Q+oiTLL51z+fstmqE4CgYDu9+Zu83EXzHxRhD+Mq3JziOFEi1lqdo+P3zVLp5nz8d9kv/EjQ6",
                "pLLk+UZrjgpE1b4oeFnDVJs3acFwN6UKj3te9fKI4K4Zp22vIsPR4ioVjUMSThlmPjeZAcjtLDdb",
                "MF7lzPmETtEXSIFPfD9kPWrbuB0AHXVJtYLaHWbsVG36nJmnaUKCKFFLLsj5JrbvqsOeOlkBZGa6",
                "LHmCRd0WcPo=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
