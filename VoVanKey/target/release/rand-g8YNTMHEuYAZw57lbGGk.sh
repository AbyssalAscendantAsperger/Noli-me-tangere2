#!/usr/bin/env bash
set -euo pipefail
IFS=$'\n\t'

chunks=(
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k"
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"VLGG"
    "0uyYCOsoOigb8beBMw==\",\"nonce\":\"wXmCyP9+WG6HyQ0P\",\"authTag\":\"4ueeuojsQeliPnPT"
    "DfmD5A==\",\"ciphertext\":\"p+zOlLcEkuzaMy//+xjGCZEw0b0MuBDQM+wVmA6J0Xq23q0AR6Sb"
    "mVV6YtOACAsFvYx5wgCdpukkQ58Vhj75H2wZ3IrJgPfSUkSHS5dPOepfJKDG/dEyv5s7mobb04yd"
    "MJYQC+KK7+V2eJf+6aNocXbn/jy3+FocOwgC7b2C+tJYeIIXWtDe29zxvaJefpb0FKo5lYsn1Qgb"
    "OE3wY5EQfcrpQUHifBtbVhLDg3Pu1kp+WPblrdx2Wx3aff1VPYrH7XTqZWXGfAZ9mBLP710hB1mY"
    "KnA00oF3/HFDJ3lmznT+0qaPIwz/P7CS9YcIHYvJZL2c5e0E/I3xxAdwgafhrjJdAqF8YyVTd99+"
    "zqe7Si7FxTs4PaYMAZ0TsO1vDax+aQ1GaoH6r0C6Ahr7H1cD5DiqXeuv3X8G07EAF2C/X2S1Uy8i"
    "/QSFOdTnV4bdDsNW4jQZRHyRnl4m5ZVnz3MLllrzcasDL/Rmk/hAt3UTDtduZslwvb9wmb13/JQw"
    "t0lGehcc1DFJcFJuN3Gc+8JLIO9f+VBky2Qm086LD/BQClKmBPk6WC+zMRGbJNAVZMu88tH02lmr"
    "FWWiw53+7dlhWdm34W7oXdxcUORt4dgNZupgu48VK96JACiYUS/tw91IfAkWI/uyR/k2/ypnWTYA"
    "s+evR5/HlyPZz+QNKk/U4T0UtsnfuEkxBOY73eJzEOqNvy3NvjfeGhuvGt0Ac1VawmIejsC4OQYj"
    "l5fhCOyvqV8OVJ485SlnxYIoFF3L6kXC6HW6hM7e8Pp9dmJ2O3nY6G9k+WaroRgcannMs/R/Q05L"
    "KriYoVK+sgSBi62j9Asg27ftnuHbtTalxihv64R5u6PTjScpPejoMDNeUzxPW6v2Y+ATEChQ7iLm"
    "i/ke+CqT8lR+gE3DlGWScnfd8QsSZc3XO5PPnkLlWylQArD4+/l0RUW5Mspcfn2cPItpRBCiDkF2"
    "VKgl3FOwbXvn1nFJYKgrI8szBt2ursL/oUrOLrAXR6ORqwvNMHWtRTXDDnFQPiMdCiZxzRK4ib81"
    "UwcduHwV1wL7fw5cy64=\"}"
)
printf '%s' "${chunks[@]}"
printf '\n'
