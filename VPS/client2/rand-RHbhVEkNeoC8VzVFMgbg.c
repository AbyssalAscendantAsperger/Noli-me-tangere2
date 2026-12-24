#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"l6MD",
        "XZAujxF2c1OAhlU0Sw==\",\"nonce\":\"zTUs5oyg+OiWX+TF\",\"authTag\":\"rUugtw/lV88gQ/3P",
        "585h8w==\",\"ciphertext\":\"qTx59BHXXwxtplfJpIouX4bfNFI9cBp4r/DGbcqq3wVMhaatMb4K",
        "8ISIfmu6xZXRjf9cwquWnMDF4jX9o51Ez/OfoxhUQa1i9C9IQvQDf+JS2ABBE/d8BTKN2LmGZF6y",
        "2f0XPr4ohcI26qOCh3lg+fX0sRTkq9Se2be1zKxudEPWnLP24CB/qiTmQBsjek2o5jenPKwRu7jS",
        "BJS+OML3BcKdG7xewRyq2WfypNost9BbwleVyaZ5PHXaO2/tvFxhieB1zlwtoA0UOCmB83zNLajC",
        "Coyg6WYMypJnoixfSe9mL1t7MXJYVTqgj4oP2JTF8QpKh3jHdJvY/RdrnPo2Q0uY3xekEaX0jH6L",
        "fpoNbjK+cqalky/z11O2BcDoB06BbvnpuT6IOS21RMa0vatY6y8ZBWCBPT/3fT5BB5t6IU7ZHnEo",
        "z4rZ0vVWjEcmy1DMMLCLUapNZscwO4a87SpYbB5AhhfFOi0zuzCNOyn/nnzQhxPb/0xfpeUpRgNz",
        "pkK6XvzvRyaayVDm9LpfOIxRp3i6xoRfA5q9nNgobykvo7cE/5yNPTrtsaiB1C0gNu5QnelQbCIP",
        "Tcvh3Moaxqv7LiJwt3eN5/8SPYg/2bwq0NIzso8zDu96igtO75dfMylKP5bJaJz+eeAx9DgRMtMj",
        "46KpLj/tDZSPiV/pxiEmGtJQT+usrOXU2ra/2NfWfTKfuGpj56T/HHheOCv1sDezZmFJZQMdVF01",
        "v4s1G7NPjCs+qXvOXUtbMNqoyGOffeU0t62xdeVXIOc5k+gYIgbkMyvMPSeVQpRcgMrj4Ze4Lxyx",
        "KbV9NaSMp5qGh1DpSeBXCRgYgytabe+bUqF79FVBcE1+p9hSy1rc/9wy5YWOTGhirepXFWKOdZBu",
        "yk4wNjvBGu+YHd2M88KHU1rONJmjlY+hWhylYik99RDqKw76yPzcOob0Dc5SQ12eyyA6jurKQZ7k",
        "ZJXs/8bLx0OIO9MAZ+p7mOMH7eqc9GejjQSkLtn640khHokl3XEwWi65HNFZk25m8i8ujZywIZEk",
        "wDdXJvx+HYudc2ex1P/C86DvZxw+7X7yqCMO2ABhZLp+khUG8nh/X7LqzO2oWnqGS06BJHHhgoQd",
        "eJArmVz40xi8zODS8fi26zd6rUmWqGtGZ8O3pRa/VbzSrzSn7A/FvhyfJzptBYoWFCVsJUmNHqcJ",
        "kBfiJL2d4Nq1iNq1GyQnAB8wL6LaIokJixoS4NHV8jrx6iRS0eK66iaa2R2/4fajRItJR+4kyivs",
        "fDXQufV1zcj/XvEJ2OqOW/pTfT+9iE1bkHpeQUlRPAnsu2Dtzhad/3Y6Y7596W8G4NkgNG7hlY2N",
        "s1ifoEwksUdwZ1WIw0146lfR0z7lVE+eciVPNjAmJOuLSUiQ+D+kJh71zolYFl+6ZLJKJiqC1K2A",
        "q3dpefwM2IFh+aPm/9l3O8MYzMgkw94eUWFenqCAwfyqrBKZAVtGhJ6OlBveyckp51xZOJLT/k0O",
        "WDB9veFaAfZGaniLc9JXqOkrbuSOQS33fE6A+4sX\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
