#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vlOt",
        "453r3Dk/Tut2PKcJmg==\",\"nonce\":\"Z2szZMMtFr8htJbd\",\"authTag\":\"2cl/TQORtB+kbWEW",
        "x5KPDQ==\",\"ciphertext\":\"c4L+ocGBXjHAX8ZAkLXLEdWLqpffNfI9oAiLK4nFt5hA4AtzaEL9",
        "B1AL9omtB5OBde03AabxfaMs6q3X9sBDG8M2qFcgZsEgIeL8IVAmqOkXnY45RGavd/niyZY5GWH8",
        "SuZun0pdqi1LviAbGkp+JygR9iM4LnPSL/cAFvRhWNhaHXOroK5TE5Ehja92XESngv3rYcJsxaF/",
        "YOnFov/MKQqBrvVuZXKaZW7Sk6QbDjIpqNyXI6PmIz97hvSF0TuxQuP1atC0HueMUCoBXDCF5pm0",
        "D4JA6oc9mRTp/sCNBiLxkZ6hG8cguDHc+PjaxdUbvFmV2b3mL+HXXTOo50x5fJukUlZjtWmsEtrI",
        "EJP9nbyFl6VRK15QN2bJOo5HyIX/CRhXn/GHCDJ4Wy+7nNjMfEloq/Ftldp20Z9A168ET/kRX7l+",
        "HMScvW0RikbthnL6PBw7r/LALtIXBHDIgKXcuVBp+NT2HK8EyooGwntyQjDnJlitXqyOvAgetqGf",
        "i+vogpv3k7f55L9/ruBVaS47yTB34ZzqT8U5JG2G6ud/pOR1M4cY0uUnlSuIKZ4B+D1/bZTWXJxu",
        "BxJ7Rw5rRLs0egh1WeFUbmeaTw0wkd2eP7zx7s/85qTPTbdXfBLpU4wf4qi/6ZK/g65nB6CWThOM",
        "dPj3uxdqOLO0+fKe66FjSjl8QNNcRmrnkNIJV1UDW8WMXSMa5JQiw3P1tw5A3lWqSY690jy7GRT4",
        "DlTuN3WlPWIGhSa751dsjSR2Rt2k/FLK+UW9EemBHHCQveDsDU62Bc/LeweekJaH0ZeM3twr8NmZ",
        "EKRipbywqlvxiFrM9U0PQAFA7w7Xp6J5GrQyp8XGCKxFsTOkxf42CBWjHXm4v77hyjwMP1fTg+y2",
        "XGK91DULKBah7n8GfPDCBMqHWyQ7wpMtuhRdabT8CLZSv+WjTQexGszRFQOA1CSGFWeTKE8kkGK7",
        "Hi9Mu9pBNGXMA+E/06itsK5p5s0z25SxnTes0EYTcDT4m2vU1ZW6EOPn+9AB3l/IhNIibovWEzuV",
        "qaT6qnaEJo3qkFmC+W5TULv5zhr1j6JSuaCwGIMwfTMBb8LKkCRMY9RgDpCVgOR7zL9j0LqCztG9",
        "hUzocuKMor+Ojf6GgFcNoSCph9wsatxfUt+urKdD804Au3sy0+6Nr5jtmud3xFJ7oGWF535K99Bn",
        "y3YzTCcpHcd48BCg/tv1Q/frzlCEvCqLzanjiwbhcHOGnLI+XKJRYriSFxe2FEbggelybEm4laZC",
        "hZnTiy11zr7clmZuc7slf6B9i7105s/46T2q293Xtt+Zola8BQeAy3tLY4suJNWGUa41KrwB+2q/",
        "hUbfx+hXA/Ix49BTABymot8KKoRWaHLhuvzbZilyAU03lmNjLy1vufAV95lVJ0jP9Q05THneRElf",
        "HVjiM6kOndO9b8+WlDkS37ptYUCObps7eTYRBEXUpcP/Yc2T3jvdj+dbKLKreCdtILpWbBNLBvX8",
        "nwKxcN52NGUyxM7UjW8j9aiy3k3qn/qkrW1vmelEKHt1fqpGJJ3PDyS45zn6Uw0p6PnZtvFszMxv",
        "cY+i4qFZ4N3h+US2YhkG1A1BmzvwPJq8C4XObXC6erLpJLsv0sngWspyYibazmyGvQrlqtcQiEF0",
        "4upUuB3rv0vz/OT0SsHc7RKyDv5lg6r/xaqpkdKluSlLLPahs86sJLgBin92L3OajEUicLHySzyo",
        "b+OHcs3kS0sogT4AkgQUov0DF8lb1IzJ8THxpamYmHtHcHmJ/WYXFjeDJpl+VM0ic4fIycyghg6j",
        "ouk0mEm01UNJ2VeZz1SPqWfwBbwQGWJc4DGEsU7t3aqgwxVnscVNBB3VQ5nh7JVB3usNQINiLo/s",
        "KsdAo28ymghkcbDKfRVAHEwc0gv3/0kuxAdrCwtjmdcthFQBKGp4HVfmCvLx03ZN70tfAYoY9scg",
        "Wgm2QD/O0ECoMfXqJJ/SXv/N7mibxpST5f2Npd3kb2wPKPyt9JU+CczcVY7JxbjZr+zJY2tenwlZ",
        "JB+FSH/2fq9szXrdfboipW0wOHwoL3sdv21tVtvr/f7mv4jDed4RP1ucaD1lfufxS2eSYy62cgyw",
        "y9oj1QF/mASO58eq6oejrWQ0vhHwMectalvC2vSr/eYNbVkXScL+sRTthA9V/dYABsmWUyunuMJr",
        "jUm3iiJPcAFEDlFUsYzrdnrrXchpX/fVd0VkyrJlKPDS/XYmhlJ6+1fOJ11ENH0e8QXfdZPiFefS",
        "heOWJh/qsEtXGHYslJ5/N7nMJYDwvNXN9XmPFezI7l5WkkSQ6rTz37oukDWBaQZSOhjg1lT/yrgM",
        "nlWEySas7dUlP041r5rKvn9sDQqyy8MIvuIg7pM/uLKInSKxYfCLuECFp4DGVE4mGftdrQRJivRz",
        "xgWe5G76jnnffBTtT1Rbi0EAwwZD9B+OWzvFZsu0MWR57kcQ26X3ATQxgTfKOxdbuIhKnWagJIjm",
        "SpZUn/9IyiJ4WqJoF4JH1gS6R/YU00/YFdv5W2OqOO8rfl6fwhzVexIDZC0TpKvw5Eqy8CB6cG0M",
        "aeTPVMbDIiY/eevjFxmn7njkdNKG8ravmxaQIRnOJuX3B+9LNZNSvGbBdi5e7p/sW2eeeQV7HR5q",
        "+M3V2AFSs0LNr2lmaq/2jrwMPK+ET8Z3HynYAiWUO6xZG7dTG/6yJl4gsY4vIUZGHqY7KUqz+Ptf",
        "nkVg3gCIK09g++F5m8OntcdzFd3ufpDec4BT4k57VXb4HljfuyKmyxTCdYjB6LbyLh2UweMHjYuz",
        "KL7ISzWojmgqHMc1ZDp+4UhAIMErC7FKOuuBEifqH+9p7I9oVVbn4WB55jikPpe91vARCekc1Xii",
        "/cBTomXhHoiRC9RXOxLnW5WBe4HMcQgY4UiUzfM0QV/47wlrpP5lgeaYVHrCZHFlkmMKykH6Yi7z",
        "hx4wd5+6DA7asX5dX+E+VILU9YOUn/yeRye61GqThMsrribpAVlMfcg7XrRoXt9MnQPcOxk41BAC",
        "vQiBHZxoNJ6AqF6KpLyCUg4gc+y5HeEu1Nf6lRqgIwdOjG6a7q/K6WOys+ncg0wk/09hAypMcuKi",
        "jjRMfnRQMf3Bvkl5vCKAdM11kiWZpx5TA7qx8BmnTCXHmiaam8l9oB8WHrRFLO1pT4gzKEYckY1w",
        "MuuUsbhhKU+YDXB+KMnw+6pCCMQaxA==\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
