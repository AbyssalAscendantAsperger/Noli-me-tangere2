#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
import os

def main() -> None:
    chunks = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"GyrW",
        "pWlGg+oAWaDQKesvqw==\",\"nonce\":\"Om0eepH3Q8QnrBTH\",\"authTag\":\"pITbILtYuHDjwjxX",
        "PzXC0g==\",\"ciphertext\":\"43VaQvv5Pe0Lh8/NwpDC432tL/EqKP0MYLgyA5gN28sYNWRZLGUQ",
        "h88bEJVKFTPKbCo0PMU0KLA4AxIiz3hiNSWu5Kyo/6hgeEiIqdtL9VCImGmadwK2BL0hgBHJ3agN",
        "vnqLPEYlUd0vY8eIZN0Sx80Ciw/AlAFr7U5R0BLotQRG9H9lLoCNzqymvHJndXuTIwQlduEx+lKq",
        "M0SBU9Kwm2pBwFERXfAGUFjF4iIxvP7CfethIGhAlW7fthCGKvHJ5BX9bFb5xkQoBvHdZPYNTeL5",
        "d0vFZja/JFDd0wvSNZAwDaW5H5AKSTmeQvuVhFqNQf44FLbnCbGa2mzNp9jfGiKtUqBYeY1PCV3o",
        "Xctnm+ks6f8t1veZ3+JzkbmGy0SJDoV779dlcfpWndJ4CzFhylwks3tmfAsWW5x7l7E9e3HHh8lQ",
        "SQbytVTf0e3vjlZtX6k32VuKAnavR4EgheuBqXSFisF4nQeYQxkeg00VAXYZz4TziG1KQLePXAbQ",
        "ydq9DlY4u96dtBOC+qHSZwNbYsyM0lGST7O7eopumERBS9GEOTORQQNHwlWbX1UApaNW5TS4edzr",
        "zlt1RsgCYuCGoDgXIvA59KTN9mMVKQIn1R0wtl96CyrWCk86ZasPEsx89LiQg47/KIJXXZsEDeWY",
        "39GvXtxtprHCFhHC1zyyTqxEUSvKAhXuPVzw4o+DskPzzDWKLVXYz9peAC0OpCGHRncg1y4awoOk",
        "v5RlXt2MgPjVkDMyKnv6eOh8UYPd5ZWiS/tjB8zYYYPUwmkFVrz7LIzPTGAlUfs70O/x6zBFmLD4",
        "VUGSqWCBZSbrLw81C3JccdEwro/B3leLH+dvKU0jEqKn2R+JDzRhQdtfAJi7vjKmpzFdmU2eJ1EG",
        "fgxsQyLTG0cry6IosqZssrMI9fFE+e3VphElS9S5pLWAr9NRVxXXVWsmprYl2aG1X8UGySqnDxIM",
        "nkYZu97A36BySO+I2XXo9sdjSiElPIdE3WFG+yBBSRKfGGhDVfRswy/enaMnoIZEQK2Qc4iE3DbF",
        "pp7gizHLf/HwPwpTmGm45ODrZish6POcVQxOFM5DD9WAyJfaI+po2pN5t3f4+rF77Kg/Fh+xr1ck",
        "1aJYs3G1ms2i4vq9P6EzvddCj06N2SvfRRaj9H0XkdTyeUMpLM+IHMCIsb/8dPTL/CRyq8oXZcuR",
        "N6hBJWMfR8+0rERjRfJ3As/XhyTGUazdfR+/7NGZnZrXZQrJASaBT1nAkEL6wUT2eMj2U0nyLomT",
        "q0wllfhvfMOfttHiwEkQTNeyMf7qfXIuhPWFz57VubolmDmejb9u4cOR7KASTK4tX4YJ4693wDwX",
        "TOBWe2Dg1oeBCitMG5pS+VX0GCZOhGKXFP85iCeQT7pWdRukqW9Opno1T97q3M6YF/IAjKoDf+Lm",
        "xKIbk0TyPtZD7G4HzCw0PI88km8hFCw1vsm+6jHYndDSfNIrRvkvR5XuJWyBvM2nIoB9kEh9nZrD",
        "Tmdn/0WKryax02e06X84tlMGuq3kFnIXUO1OmY4yAyINQDZZwVxOgmsIbxwm4I97euM1BT0Cn5BT",
        "YQ24ICP/yYpUNdMN45Ei8YnT23e9+2GDX9c4OHnDlRJgTb2L/HMwhTLEg/Cm8mQblXGgPYNypb9a",
        "Od83en6azNFHCjCz2WQV2735r7rWVFXGT1UhFWq3V9peejK5KHU25jdd/sq5GIHjExGSK3gqTx2q",
        "i8RL524gLJVaQzK2cBo8Ah0IDM8YX8jQ8XaiQ3rkLTI0TfgEl0cqE1GHZV7Mf4P2HXY6KenrAOdj",
        "gld/oG5g3bN2wuMx+WeajhxQ25rL4Yp7bKVBu1/AQiG2iaUHY08s+qr31krb8dtIdu7DehV3L4SO",
        "r8WSwAqf4/HhORLjwtCVN2amJWHfd/bHHOCJZteH705cSzL7jxrCf98+ZYIvCAvXeJjJe0mU7XKs",
        "DzqN3Q5nRRz/lECjezRcq3a8oZInGqlhnBZsPISWRd3L5tAqMcV+pqX7UE2Iex52xvzZbABBwqbs",
        "+/AeK/n5halxRXCl68aj0pO4t0poyuPtqQ22GP/LbmPuuX/Cl0yD3XQFYnoHzlWzVse5UZO/PkxE",
        "/Dy4x+dlBkBbzYGSP7e+Ya2ve24ES6hFuu9cBFNj/DfmPkDWySqnmBJrNh3gdi6ChYiOSml5AM1u",
        "nfGUdiVnFIbFBNXsPALDL0+tHCWBpWuudj1Dmqxc5poC1uMZY3yLAmD1mmODslol7mIY+p1mpuGy",
        "F/p5ycFi+P0lXAXI1rmAwMSHCFs9CXytW22N/Rq5IRYwIZCHVA3G6lIigjoE7ox5B5KvIpAafppx",
        "MxsKZOSfaVA86epR90XwIF6vKoytLoqkylWGO725qDwPkpe3so/mLsEWXMnIuFiINP/qWoDkanSi",
        "NY2LYGbHeacAFmb9PYTJrtdNx+fP/55IYDKXaJ0nJdLYj4vlbqpc/FiIh7BlSAR34QbvQJm3LXCd",
        "Cg3BctDRb/pgBchRqHxTcPH+ULVWBG74S99eePXepoZ26LzqQpJZLRch8GVC8FxhyTdmqliXyC3m",
        "glow3kJWN7IkeEQPAOw9+1aCscA5OkskHVhqDmjNx52PmyoJgCWfktgnXC/JC2XIvQc5HznKQTUj",
        "lD+tfg+iGMXCcQBZEIwLFvFnyd7yxGpfc8/G8UG5Rg5PMUrOhqWZYpAUokuKIbybVVjrJ5EEm6mA",
        "wiOHwOJsNRmJYrWSuwYCQUyGfI+YRYlaPyM+0rg0JOexhbwBkCzGRTucwCJB8cLUhpd4XR02SOi6",
        "69L6yYgwqM7vxtGvcRpnkdMQ/PJGee8U4G4nA3rad039DTjtKz0hYVDNyogAvo96sJncFRJE8uRZ",
        "gnCGoGr2XZeHtGo1kd4HghUcxLvp9BH6BJD9\"}"
    ]
    print("".join(chunks))

if __name__ == "__main__":
    main()
