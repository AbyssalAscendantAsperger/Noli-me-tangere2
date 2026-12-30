#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"36c1",
        "DfybtP0q3eBjs41lGg==\",\"nonce\":\"7Jcjr8pdKvDAQ8dw\",\"authTag\":\"+AkmY6Uw6Q2kU3/Z",
        "F4ZNOw==\",\"ciphertext\":\"ULnA1wpw58gbtKXgUKEu1GlLukLQ/Qh4OdoUcat2eHFWXjL7jkUT",
        "sYznbPL9tkFIQCARRmPXaTAsiuh9VnlcC/bNgaejGnq2HK99iExmqar+Wz+IyWYo6/cJdeYQE279",
        "NkacnIG/Biq6VlAswe/BtgsTLNeUB7anHnLhOUIQMtN7ieifYNEniYaT9RMeUYwYXbq2NoBRtpNl",
        "xEDDa50Ayrcefc/y/fqNMtL6aqMJoHa46S7TlWn9boW7335rFxSyNSm60G4zlRE+ZY+/PfFWtRPW",
        "xcDzqH1mitMocwUhwlCa8wQjxxY2qgoOdn7jTavyHKLC/HWPhd/tKxD0JtyofA6TrSAyPOMOisQq",
        "5qOdAbzlvyEttv1UfOszefjA+ghQAVl94ln1d9jy5EbSm7wTy3zapHnzYHlCESpIv3ttWpyvQh57",
        "tBOGasJrD/7w/YO88Tviqo/SzqKb+g/lUzCoxhoI6dj5qAYf0fPTkxCvmk3wr+cdg2/l+BwmKtSa",
        "UkN1myExde/S4kM+aSfnhSJZ+NYNdHcE/jKrOkxwoo6XV4EMijV6pgtVZQloW20K6NLDA6cqmG4j",
        "icuEH8CA12+MecT4LbX3C9jnjG8BCK7kTdbGZ2TJ9CZQdqiF07/jsr3ruwtzQzzEjd3EC93+rYQP",
        "IiP+IkAAriywv+U/pdVxuoCV+H+BxlXrCUjF1g8CxchA4RaDSwzULizjgYMi9K32mVH+qLZoRDlu",
        "H9HEb1iAJnKX5FNR+dSgXE2PW6Ye7ddkehtTxMEoVZAXk1biwqonKLphcMUxVH/CdhUb5J07X8pU",
        "1N6Xcs5OcWNhtKhwatOIw530blEHSTgIjYYUJusPM3crEchpFtt9RjPFwLILOTH0v8v/CiM/RdRJ",
        "SYsLmbGkD7LxY74pJqCkkhVl/LfcIQzl/O3Rau5V1o3wgOuWJssoMiHGEKrH3JXhJD+kacpeAfUG",
        "t3u6DFK7Rex3mWROdq1QMFi4BWABfc1ZAuqr+Mb2J8H5Met9/Hu/bAcZcoWtQFhlAilGf4prz1Sk",
        "hjdVDzJCKgKleH84FTtDJjyG0jSxsisEsjqbW/Kz95gikjLLEsMf1D4xI6C82UlMs30ql4bIwHSZ",
        "uXv8aYIJECyi2Lv/QIe9xXBroyER8L/i+MEr2cGtkza/0KCZYLR7f98Rb3Zv6tiSQeScqaTqct7q",
        "j44w2DEu8S7stOxh63f4TRelBe58gekEeoXiO1VpWh3ugF7wslLoZJbFxCZCmW4/qZHkpEEwoDB1",
        "4p7BKQ8bDEvEzgpDN8SFGEW45pNtBkWggSRg8S63feignOgUsjf2PITI9t5NDwSS/ZKrY3teDWA4",
        "dPjsYW+Wu6yjZvUmEojaLwAaE2ICyLRIneCsduHmk2QjotQFmVF45O1e/lMwD1EKrYOOZnjBb1uV",
        "Rp6E5UUnWb5pjQHQTNEg04YJEuNzWQ5H+X6r74suzO/znUBoIe1SIaRbNAjmj3yNwuVavhw+XJmu",
        "0uQdORo0Y6YTlQ9vCbwmUgUjsafm/jHL9DIUmZDacH/HIVGpyheNcrqQE3oGN6iRPDKVMOY2iiLS",
        "oRexIMmVSqvWhhqEML06IdzvwW/gMCmkFaqh9VGCRchttZr3KTjj8nhyUScQCq8Uzhuy9N7oTW8l",
        "S+eB7fNaup1VRGv+/39iUZrxgLMgm2bHi8wu6RnycslgApWMyf0YYZ/vTh9ga8s6x0YyBqxrwvdg",
        "74LabfeCNu3NgPJDWo9b6vc2nHMd0jukBPMFRCX43pun85+UR2X31ghiZ0aNzD6DC14ix32ro2RR",
        "ikfsqRBHkl8zjAVJeKbBmScedvHBSsPEW5d08Vq/o7SHw8ZPYMyr26A/AvF9x5KoorScc2nLfQm2",
        "uoKiGtOm0OOFhR8IJSjGrhRx2blbX7B9HwtT9c0LFc0OpvBStbQJkeVm2Tt2YdrjYUjnG6w6HfoU",
        "saJHEMUGsmmR2O1fvoyR0ijHdbIZE6sY+IyFKSKbItDNrxWIsyV7dr5p7Bl+L2HA4xnwITQFQeor",
        "VOhDzlcosa3Hv4+kD02uxkDLGRKiq5D8Yk2gD6hI1OgyqVOHgB0OmfH+jz/WSSYgP2A6S5Bteyja",
        "fAkrx0IDhy3UMaVNToKaParmCJ9q8ZZEzK8kAh3awVPX+MRY7IIacUjujeyfaDoQtQ2Y2ljEmPbi",
        "evTwW57V9mQ99ww3YoiAQTxytgvSs9xF4EoV8j44rdI1ZB2ExCCbNP0VpwfaSWwJpTgEnY4xe/pF",
        "5HuI7lrAaZl6fGZjqurejtdeEnlzpIiA11qqKY85KNl8Yy1Q006uuPpjuEg3k4Gk6LXQuMtEplrH",
        "s7eLsyJ+A+l2mzn/jGCCXLjdBPieVYLXd7NTLltKMBl/dLONnsCZhi6ccr+z6KqRVfc9+ZXDcQ==",
        "\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
