package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"3GhQ",
		"FfUXxzCVcLLqIyd/EQ==\",\"nonce\":\"7fPA4jtJgZ1TyrwC\",\"authTag\":\"nJzuRVf+GT0V0RIq",
		"bj7Bug==\",\"ciphertext\":\"xW7kQWr0ILQlwfOGNtxufldPIizyaQiaP3Vqzu0i5A4EScNbLYP/",
		"/8NiiFWTc9fRYcqLoadaCIVKBey1CqaE7T0U/Y9sM/PpJXh9qYcRuGLnhY5NpMMst5r+YAjrwqMA",
		"K+furzJnYN307LjDhITpLORBkIuNjLcOG/Mx6LYo/VWUpXNQsTk+0dMaAvLjeVU92AuGsIdJ88yk",
		"89fmG1D6WYyZLXyRyW8lWFaqDQ+yqkdU4Ch222+ZIuYEPjX+ddMFK0X7A3iWleCdeycj7iIOifnh",
		"h8RHCGKTfHgVErHIqX0j6+M1zoRD12mdHqlm6ZyxPftBaLJqNLlnuqZIzysS3ll39wOtGrkjtLBY",
		"KDlZf6g04DAfppXioR5irIggrPmS8J3J1HAMzUcblE/Sz8LhAsYuvq1f07WTPcuh1J5dhQRvXL6I",
		"bp6taoX6ufLq832whVzrz13Am6gRxHA/rXuuEyRKYSffyilnl5lQCpeQlwv7tjOJIv1Ojf+Ba7nY",
		"Xoz2Hl5O6vvjYTYUJCIC/+g7buOYvolwfeoUPsQdiMXecBlg4kpMQWgpZ0IotHIpSFX/ESO4TYkj",
		"CArv5ZbhrJqe6zK9R7/dU/jEWv32UhhNUQkUraaCP8I5Tuj5JW53En7DSuUyJiyMQNkHDNV/4rzC",
		"g6c0vU6kO6VFVXpicFzZjFdOZkyTWQ16qsIgUfwQhGMw08vP8mRFPpijMjmMjQhh48sYe0bqAbO8",
		"LL4D/y6orEis2lXejmEw4QNhfi2Hfkc0GOgCaKkvGG24BvEMUFQs7k6LyetjY/lhi4rTEjgW4rdm",
		"zqFMvyICJMNXbQ1vgT9kJUDDFgB+LxNRcCVgOZOo543ZT86oN+9DWrITt1T01XGQJs3CGkThItki",
		"qNZ48whlV27+tVa6a+nJN2JJ6ttZTYdahVMVY784bzGSuBkWdn7QT6kdPuwNYaXP75NNft8C1YbV",
		"iLFTEbvJaHp7sRuvKe+Ot3olP62CZ3SFR3YQ9SPOOsil9wUxRqlmAAEQnF3xzkERsz/vdA2caXW1",
		"ql71h8jFZmEw2mCcshIa5IYe5i35WZW7KMeyY+GtbzwSFu86dV+mJI9WTqEXJskEZlWA1H/ONTD3",
		"Phu8/h7nwAKXE+Iqot8ZmTFEswyOkOrHmq+gzwNBxFM3935ZBVZUPVLr1awoYJHgvRGlxuJluSv4",
		"z66/z9PnrrnpfOEYDtQDim44rd646VKgM9lBh0Fo96xrZ4OxWWb/XI4x+0xK0rxCWUcw1zz24iWb",
		"cjcEodD2guUe1AopZOR4MW3mFPZFEM8MFx3onIPg8FeNQPILYSvRMGzNw/AKxbAAv1gBWMlDyJpN",
		"ccgjKMBwEMA4N+gzSOkAnYhHHKtIPKsAeUkkfwSnT5nemcyDjXTabC5PdR6dzUGMWu6nWAvjlAEE",
		"Zmo4u3mKi+DbdIHYj1yK3HyMKjFCFk1ABaMfujowRf0qKXu1bCWw5syQ44hZyZFgT2auAUIRlKoq",
		"jKFNEqxMzg65b8Gy+9lJ5EM00sUnKF4MSdwIyJ931xMy9A9bIj0y2RGl4CZgSc0H07GZTyInMQU/",
		"1Wr078Ixu96ub8KM3h9h6nGYMFjF5KPREjpqvSQFKj3fQaKi60N1G9ULS9t8cBJlUUBcMSD0ysZ4",
		"0VqqzAv7wMgA1azs0UAVMiU0dJ34wbU9g7z37WT60GKZlG9mUw9lECMe0WCCE8LRKGtH111FDQ1n",
		"+YAZnhsMq/rbkh+2+x2khWmxOcR536YJYJtfgJxANiECTXCEPhePRimQg8sGgp/vUI2y7nli/T2s",
		"hhi2n/cem4RCRyCG5Oq2bZvYmHtKZhpVLxClrxSFRyHQEfhOqlBbEsIC41iiK2GcbCfMQCav33/Z",
		"TnveweikDdQINdnjw3WGlvoJ5dCk3tLvY89xFgb3kMSSSdqgb7ulb1kCQLndsrK7eiQxuyIpZhR+",
		"Xbi46GW6BPi1c9Bv5H7y7t+2yPKcORjP5pSLm24CU5JpZZzmXF/FNCMkS/WheVNYXBTaibm2gxOC",
		"bL0zqlPn36R07+V9Qi5OsTd+F0Fky9I23auQmlrRd6fJDivb/tUK1smPXLkB2X5CGSGujApg39MD",
		"SmVmGiFGKiu8K7QM72JLrvQUd9Byo4zD852Fuqq8awX3u4gyHybkaY7u48huDL99gtrC2//+4dah",
		"3amlFjvKS1+/p7aex802PYG6ES7isAY+Q1OhxNmCjX+jV3WUP2va5CqTnbYsHT+uJKy9B5BT0nUY",
		"CN+FlFMr+Y5cZohKi+g6WgFnGhV179IrBmpqbxDH17kdB20wj1fcXaxt1klaSOVmoIeQdas++L5j",
		"5qcnBrjkaiVfRZbvbKgwdVrLVcCiTyawkVGa/cAoGrvQ4jTsCE+Zsj0C6Vi1ERpAlNUF75zCuRXm",
		"G6UipiYwJcuwKN7N6p3BZYkWhojO9ggHtrDsbjFbmICaBD/xKwOSsaBFtXsLZIKTbMnQO3qofNpF",
		"/Mhob+2+OrCoVX6pow30lZGLAtU8/UtDgTioC4csONNtJf2qHGtrGB0nzdaWu6Qe+Ec5RcSWCi7F",
		"ZkXXUTw8EZQRKL7imcIgE5Dop8jihO1qN+L5gDpQMKDJfNzvYiMsFD2LWf+oC3eCBC2qrqZmXYWG",
		"VJHrID9bB5f3Rx28K5mYxNVaZM2LWqokq65jlxuUaDAg4D25tYm5U6zlSOVEDi6pHdX6G2r4LXLy",
		"ZAx59YUWBaX8NsVEBLWrJk0W4/bSb1KpUBp0YjpZ6GHjgrPI10HiM/VDJ3Zb3v0Tz0FreCZvmmlg",
		"Nr7QrgNYLL/xoEzam6lwVclsGDJt+0Cfp3wZylJaglw18mt2jsogf3rp1yUIgoOv1P0CW+0v1/JI",
		"zrYfxeKD1bFZ/5qnt2l77XZj3Uy5hKyHE72qemoP5mo9NY8C5nvnF2nMI3LHq7UAQOrjctA1RxHg",
		"9QRy/eGwLlGq8oPpIAJtUt3HHNbq1T0jnW5s+DmfRLwQoNDuz3ScjNouhpW3JD7pke5vQtVJkjoV",
		"PBM666XurCgkupT7iIXx42DVFb0eURVdYYd4yQvUrnmyd9q//s2h7335KjkXdZd0HOEaw8LT/xxl",
		"18GLulNN2NfkMG3F/nBoeN56fIpbgICBhRLO/aGjcBNxFh4MDKrVRc6cm7A5oNsohHfN+8tLNKou",
		"2w9cyZ5a6UEil36WoWHK088MCUJGCN6GQo+1qXvViQFLb0zoW4cbLAHZjupGCVqFHm5CpGgChN7q",
		"cYxS7p0ZtGoo7ixqVOB1XB3YKgzx/14wNCPIuqdjyA7ZINE/fiBsQ3en9NFsd8PwzFTTj7tGW4X3",
		"+/zMOoqijqlFWS6n\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
