#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"VYRN",
        "qgZkalsiO+/37M0wRQ==\",\"nonce\":\"Fqjl7qveVqJpQ3jA\",\"authTag\":\"x9+C76cWIsJ8Htav",
        "HJDVpg==\",\"ciphertext\":\"a8KoQBjIz/Ak9820u3hm9Pu1Pnie4KKZYXRXjRI72JOD8NN6Ydwd",
        "FvzZni7KUkIoEgl9hZ5b9wVBq1fG+z1e//1i38jVh2kKuNop+DshR55LiazG+cbFQYHnwiCWC17P",
        "wgvMRCulqR2/+SrTKcY9WT3+hpxcFyTN4DOnHudYycEDh/W8lP1YlkbTrOFOmVTwJsKPCmWH9sSD",
        "BlRo23o3jU/UIu7z6rh4wP4tAlG3H8APJNPmE9aJXoVrPPLvgMUMI3ERS4nYeuaj3YNDI4voYlfC",
        "rpjinY3QE86mc3vOKjGp4Koz9abgfvrEXt9hTarv9k/UrpDeWGFJmyy3QHXxnWyVhYKvp2d0NkO8",
        "j+TQZS2O2UkPLDpghjRqs3hHzn7yLqATtKuaKixAZcNB/g7yLU3bkbILC0eSAHd+hHWY/1BgYM7F",
        "lLAoEuWojnsSp7VSQzcYPHQamzL60stgjETXNzXgnYPvSg9Mo4tlSd1ojt3OXv5VWw8Nh0Z8BEM1",
        "+CWfzXrLAYzD8hkHnQIOOYf4onumjMxSyKDXye2YuH7InMojE2Zmv8n73HaLnhD9FP4Sw7Bc8AZl",
        "g9HoNJYeLDLuXF5v8XZsYSK/BBH2PsXFVMJypjRp2wJgw2SDnjFWL3lMNLqB0suBrZG8+9VA/O+O",
        "kiSlTeJKlLIB2Et3JLNJDY70qZytP5iC/sHtGizyShhZOcVL2m4QLsKl+kkn4PFVVjgw8fboiWky",
        "ilJBB2HrpOGwTvIGZW3flR3xB/mZ/w2I6fytaMBh/KoUyDErPIanc+ssrcs/PqRaxFbXRaVt9uiL",
        "DKuBtARyW3Vl1lUw8oio+UHoH8VS8FZvaWROEDiODHXShe/R+dj1XAPbkR82cn3B/afmmJTTum/o",
        "2ByyaCbIpdxIWXLXCjhleA52gdpmj/ViUmFvCyo=\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
