#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"vGVg",
        "JJY7JA4P7glAY3APNA==\",\"nonce\":\"XQwNxq1TA0PYCF08\",\"authTag\":\"xeza4Wkyer1hW7FY",
        "BC+DOA==\",\"ciphertext\":\"pqR/e20Xqws/qrx7pv6tJ1qGMDnfS8z/9WbN5/oJUDeaVsn7o+LC",
        "7SadhGGH0CsZGq9pSOihERyXeyqzs0KNHkNYPnzyUIDduS2obOiwXezroc3AJ1k1FBpUx3LkXgAi",
        "bk0YXMlY9fi23Bxsf6KE2chm+jAzHf2+cHdI51JzZhdfhbA+g8JkeOKKUCayJzWKL1YIADo+g50L",
        "OIy0GMn28u0RbQ0fY6s3sCYPcEgaJuVQzf/VjRC/jobCOXG8jCNueYVB04RB2ZFYAKzo8Pvu1YtU",
        "7MQLn8dqRTCEEoySxP0wgGM/86TvOcsOfRIFiOfUwKHDLVdAcvWoTCFdfHFQmVwNqWZ6NW3/KR9U",
        "DFQSCi4DcKRjL1twWbfi9xkCs0xcp9BejR1/t6ZEOnjJczIdkpJdxsmZCALqf3C2GtoUJyIV05qe",
        "aRHxeNSGMfUW8OYU72kPLYP0gPY1bUZkfLFxeZUXZtKFOevrfrVEo6oKoFFVF9vAbdM5Docl6Xjf",
        "KNF0liQqC6Ns+3LVdy+uy/v8TV1AkrgnyfJQVtj6CZCXHWRXLYlWbnabvgPC5LUsBjtWpciG28K8",
        "e4LcavijOQsn4gcUaapLkSyU5XtE3gNk0f278qJXHb/LgZclQjUuDhCGBcwLHEkmGmGAvQmS7hhV",
        "lG3dqUCaqAPDw6MfUKk+HKxSMUG2GTos/jjnndSlIidCsDbHUWjYrjNQV2gq1bK4ZLGxm6oCbNC+",
        "WP94nJLfygQngGgqnn1T3m8t01EY6zM0QYOqJQZb7S4w5NUWgmIZU2zCMWpHUbeADH8AxQjhASt+",
        "ndrJYx88EGqkKOa/x+dkMb69PtONX5UoaEQSHmOCDsWqtDXp6kNnriUiGaCjPFsSn2xS20mt6sKd",
        "zdB4OQIo5AWLMpOWVKtCe8IG56JeD3SAwxIYXyKlKjbMW3OSz1eETx5bnJAx86Np3H369ermqDs3",
        "jqaf8rEVTcupeBL5ahmiRiYusNNEEQlfQ/86XhObGdW3lZ5ZmpiRfXTKiNa1oenhBYt1mJCPj9TK",
        "K9u1zWJpEda1MpuXeHOZpm0u7atKPHLBSrsR87rEVYCl8Y02iDDxs5RlqyigBu6Fe9KF3xBZ2McR",
        "jgS5gHx0SdFHsZv16B0FLKl96Kkm7EuF8fCOH4Kd5wc3tKA7wwAcDngNI5pXWq8Y6VNsGpSaclAb",
        "Dv0rUqtoEmw8U+l6yITXVmlOa2x5cl1675JnZ3VNx9kEKNDPFuITXEGKmLP3cJMFCg4VuKIJgUym",
        "GyhtWkg7xBi48FcB3idNBi74f6AMis7z6LkLsJQ67zQ1pu9IkLH8Yr8mbcbRvZk+W04xBxmXdYwn",
        "t2y0a2zoNZTKmHn22LCcVivoAd3eZbMVu0h0C32GuiAQPibpKLoELYTWR0rmNS/NuDSYpY/CuWi9",
        "dQWlii9eYbIpTlptLgKOATOTF5GonEMuqWN+4i/1oHQjBpuQzZoaJLiyM+WqUPtwrfj/XB5SNL+x",
        "fQ2g9uq1oQ9767zMJwF3TGWBdm4c2vXZ1HLZBiet3HnLIFI2qYtlLRZIFRphCO4wDKVmQJSCC/Yy",
        "c/9bbTloIH68uJQDNA9ShCqN/A8XcPuAIUU76gvToEmhUn+y7BiNY9fxLr6hKCXw9apFj/72NbU0",
        "O3DS/9BZqT/IFJnkOWoNcF6m6RJr4KHHPbYS+2St9+zpDLL+jfDgZyqpMzRl83B8GKH0q899pTcm",
        "txeiwGO6996oFLiMvvwU9e5SJcLXKsE7wnjN5yH1mZWHaIXu8wOTpk48iHa0sDlNxL+XlzY1nNqQ",
        "ceLnae/EjyL3X6ijvG+rWxpexPhC9/7g2p5rddQ+qG+Q2fVoNhzr0r+HcDzNc0dw9mCrG6AHWI3E",
        "p6cXaxR7Bh1dzJCfHc2Lb4I2lDaoPdR8xLFUqV12LBkfz4AxSqrVBBKP9EVlaICB/eeBgQbkJqfb",
        "nLRnGhJMXdrDxGLz4BO9J5K6T7/M8BROwyU5+UOc9BxbKhAQkTsBqSWXJm8ic+VwGFw89Sp24k6w",
        "0jGIBBIgtn+g8enS2bIr9OnBU0dos/QbPWAbsC/NJGBn4xrjeCzbr5T+Nw+6lZ1ly8lUiEwgRlyL",
        "V0AUqTyEgLyAUqOwtFo/PQcLzhFjsCnflJE5fpP+1jwF7mRhYiOCMtZ4zViUf4sMuxSSkqbUsfFh",
        "IP+jQI5r+x0U/6JC0csxZAFHg7kjkzhXJIk3Eh883lr/ZPKPB5I+5GBFo8MzjaFSxks=\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
