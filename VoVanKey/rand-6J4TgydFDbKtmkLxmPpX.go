package main

import (
	"fmt"
	"strings"
)

func main() {
	chunks := []string{
		"{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
		"df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"rK6r",
		"IzcwHaETtGIYs1GJeg==\",\"nonce\":\"ccrkQg+g7uVUpRG7\",\"authTag\":\"00EC9aJ6czpS77RW",
		"TXyfEQ==\",\"ciphertext\":\"1zFghA8Y9v8r2qVDrdhHv64BUauiPVoae2eYDniYS1ecenNT1hjM",
		"BOB+fdh/N36et9y+mno3vv4g4tvlT6Dm1JJOWU8sSAY4h32rKsGaFSWCB4tol7nvfqLWxd1z+qpn",
		"VXLd1fV5/2UO5hlhyMXa9SRoMbvvb7pCYLiidSdaqBywcqe5vRFGTWfqFE5NV7nq0beSxWI7gjHj",
		"djOleWk3dQ1H2MXgadKXSL+iRoIHEhBZm0+Za6K0kaNHxJJpROmG+MojhXGQ6oClB9OE8zMAruN6",
		"ueIlcq8685vXllTPYfwMyztenTVCfKa8iazmO//+J/MMJf2cA4x8ax5bSkAUJKvOtu1ep8ATifZV",
		"94q7z9YwHMqQRkWbG8lSIbnXEwxsrjSb71ROdyyU/HCixg/hBh1DHS3/pQWADC39v9apMhYyJY9j",
		"EYSVnCtEN7wc0XgnjZ3WsbHdC/QjR9V/L+PWXpNGkRgQuZGhu9qS5JXREjkA+u3+HOE1kTiHVWaZ",
		"wCTM5Kx3172z+fCutJHSLwcnmujpiu/vh8MCKCniJo1e2IxP82SqnyAozN/PTL0vm1FAXowRZsN5",
		"FOhWIc8bMM0H33+lLlgg8b0FzU0KlYAIo2Ap7TrdiIFlXvbJo9vUrYNKHOdhd+VKP7GkCLaYO8u3",
		"srCccpA51sgGKzsEkDGS5Umd1rEiNqGjOVgCUyKJv3kiypItaEhdscxmLcjzLKSCRyS8UiUmcRRJ",
		"dNzEbGzVQh/hMI14ywsln9ZTBpSADuukgIAxrFgF1rk1E62ezWRgIPsXHYCJpg4PwXz2nqK7Oxfq",
		"GCdiMzQxdXG+Af9FPZmGMhwFPRsHK52YGN5ffQX6BaWF+dQuezHCgaHM2hrTfAD/OWpQ/x34YfLu",
		"N/sr2FzhD3e2uRt6YCDx/WS0I5DPCID4yWLUUINOkamIPYg8M7qdAFf/4hGvoxJjQkq6le1ny88J",
		"+ULkCN7rsRCi4eGNn9zMGEwqoV8Mq81vE0xjvagzWKgEihO2FF9ksRW/VeW8WCXzENWXzSRs6x6m",
		"fA+ezSAU8V09ERZHH63nfXP0sGpw95MWVS9eTOiBA0Che1nwPoNiNDmALfEajPBVq3eoTzWymSD1",
		"GGKrsxT+ZxSZRhGtv0AsSpY1jvBRE7r3x+FU7lot6FgWs7WXCkNdhPXsOI6tVCEd9m73nRf4BE1g",
		"RSEc5VL8M7MRFaYt2alFQaQYTB21BP9jNr15Bq+x+zbVY17yATQI+tAqEJPfeQNtIuzomPUFdeuP",
		"HEmXVwT5XE2JZiujEnENAKfBceBs2sPD4CBcQTajJC/WnTtn4Eiyv9bO7wuNM218TdPb4ZP1SevC",
		"wFPWZzX798LSpjXR5gpLvZ+NimVBSlLSNR10DEvFNMv7NcsVwTZSrZqzz/ie9Yw6VCQUIM8az5+C",
		"CDkFYbhYH8weYJCZ6y0hSZ0MfOKaW13IrbRpsq0ULcK4xG3yjJbtxj3fboYVnmOUaKCC3nniT0TB",
		"dhxRNPvjEmwPqRnOKo2uNvm+WSwQ5lXUHCXd2kKp9tei/4QXqTkeZt+thkSnf5e7hOyQdeQKyvmc",
		"X5v/qC7vS6Zk1SmyMPcSG9JTPyhhjUy7wxVxHM02O2UDlpUgaIeniPYPhRVKdRYPlttpdgJBMNpW",
		"zIcfjet+N7gGqt/kLBjFsgYxkWeUzgOWZK/H1RuaHoLr5N+n3+XLzBHAmEmfLJ0xfF1fhD3MxnvA",
		"at1s6VNuyAQrHe1KwgK8Qaw5CsjK6e9C\"}",
	}
	fmt.Println(strings.Join(chunks, ""))
}
