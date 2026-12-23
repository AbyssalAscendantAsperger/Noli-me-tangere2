#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Km10",
        "lbd1kaojVkN5VDXcIw==\",\"nonce\":\"UOVm5hUyFrwsJQd4\",\"authTag\":\"fjKigPcfhJPmxlq0",
        "Waxsyw==\",\"ciphertext\":\"QFNvk8Qky9yFdOqFxJe1r9UNCGOcAIVxj5Jp5SFt2d8q7glHpnla",
        "OMXEsLaNgDVbbEhINLx2hWmWpMGY5jzPQ2nsD9kwgbi3KzXJwg5YGhcsrCQgwRjGxye5jtKbfgL4",
        "XbTDd+rLvvvL0zgacZW6tRLrk90T903ku/0LA1DXK8UxVYwN3hA9KryaGtaFuegpBzhmTTY7fueA",
        "b6Ki1Ss/eJxtTs/K/kchMbXaQ9HV0F73MWa+xUM1PJBTR4pNoGwA+4N7DXKCydIrJYBTsUXYBTim",
        "oC7KRyCO8TMt71+8fdiOJqC8FiwWS9K+ORlEFvlWx5uVklr9axIIw9ekJLCThPukf/YGmRuXVH/H",
        "gnr7rgvSchosP41eqzpSDxJuPvPYPLCBmXh2nYhNoKvD/wcRF4Eei+C8NxwPWQmPmiKGsqry6LqJ",
        "rSlxHrjbu01oZdzO0Tmp/SGZAbjRQ/4/62QidAoC+FnA6h9OQ3pJuYZqilZwsaSvq3M4WJlOTSVS",
        "YLSB6DaeF4ff6C+eYXwQrbGie0snuNZrbiwi+5FsQ6ILYZtfOjQaJ4cvvM5n6S1zAnhPsimvdYLr",
        "+BVr4GNrvmoZwq8IfQW3gHtqPA//Fc0dKQik1QVNs6nx8SDMSM59ZHwGlPSrLHaPAzcQlp0LKd7a",
        "ygTRc+TpHyUywsv2z52iS73D5GEgQ+GMxa/DmgAXIUvvXh0IgiCLvnj7MhQGfBiQibulaGVnNSYi",
        "hB9ExNjUeq9s24CK8Ip26E9QNVsFpkko+W4u4zO9eCqWXySlDoE56YPEb9x0rxPgTrKZnsRUoJHv",
        "BrgNapHneVbwlimLTUwODOWoM6rFMOZjWA3XBj2ON/PrGR1I+mJkIcOyJBXETotj5ApsxILEiY3Z",
        "wyq8+rU02sek4F/oGnHz5HkA8VL8GQhRi9bASNViHcQHmXA0ic33j2eFoHAv2j/7HEsOSwdD0rZE",
        "dczvVVv1J0ka0gu3hLeO9dnByiUaLXsx+xIp5Wm/dkJd9MxRx1dptjJ2KVQprQY50LDcYe84jEHi",
        "8XoYUKHw1MhCiQzUnUKm1s59/f6CYBemJ1LpO2xl4VGU7z5vcactp93GVW4GZMiyXXcJ8OCfzn1U",
        "RVBJ3P8eFTuroeTOh567HeN0H/6QKOHWgVVFPeD8COMcL5kJsu4KzYW+RA==\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
