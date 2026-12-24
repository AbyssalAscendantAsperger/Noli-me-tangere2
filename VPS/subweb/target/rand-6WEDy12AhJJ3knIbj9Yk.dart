import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"EB5C",
    "+GYBzkgxgENlKm84tA==\",\"nonce\":\"8K0jx1ZY3tlXtMBy\",\"authTag\":\"j124nnwAVnl/P0qF",
    "4qRrSw==\",\"ciphertext\":\"QZLNF6LnOxy72AAynD1IaXziROZokcZuanf+4Q8zR/gp9fWw9YvV",
    "MLxssRkSvYyJyX9Yod9JThKiXIQqFcJk2mkXkr82I1mCc4UNkvj04DpC2l3cw+ysLDb7tgOEcSWo",
    "bFN39BdUcz7nDm4plAB+bN0/a6U7U71hsi33enNKmmhO6+8iCw5m724ajw4JppwMfxqJkP5anwl/",
    "+/StHPHTHERuSLoo9zBTvZyRDPYXbjnIg/lDatG4rHxmOMbt0p2QlFI60hM+AczcPYqoEnF/tlyh",
    "FZacpi8chfdBq8RhjUFV7oVILsmxxUx09VmY0CUqY3cg2tra/1qY5sECM9YrERop0xFacGxAv7iY",
    "5q4NCrY6tNZ4AdMq6fd91l/8q8Q3S2tPJmoNjvPWmlsipnV5o+6Le2ysSx/3yN+wBbbNl1JG/mfR",
    "nhsb9iqvV7qD/0BFZlmuEZYvUQJwW9Uo8VaF9DlNt1A94oPsMsklIlRtSnKsdZDTLf8HXrVw8ppf",
    "nQIqbITlnT2TGMzt8xIM5ZZ76qG/CvRoPspqw5aRxCwad25+PNKlAPYma57ZKfoix+39tAvzCnWe",
    "B9bcSXGWkjdq58y5s76DRKUXGy9vVwg8DxzyWV/UY1YojbplVZkT8G7Ufh8QuQnzo5Nth4waRQv1",
    "L9/2Ph/SeNDvY7h9eralgHBUiOnF/v7w6j3OZjvIBssMO1Y14FRB22i23l7LBCaV7EtgHQJKxohD",
    "UUQvuAG/DDKCbYL38ncghDzDyVx0Rw+gFN8QUPB/P7MFvbSBaR40M9cgSEPm9kbMTiH0+JzZcYBM",
    "ZdvcMHL+c//ZM9uux4balHRRTyafmFw+1dqLDTjH8RixQYecIlI/nEF0poSWgmV82vMcYuCbBF0H",
    "NPc2efnVDnfP1ExFQGbnWcnnrKOSD46jBHSr3cOKNZ1hMvwLOYuAhf9NGSPJVMzpHwEpzEMXb/wr",
    "TOWlXOAhIXIyn92IqXyt6xbUKH6ldQqowXKuxKsGW4E17lJ9RvKt9oAbYcMxPGdlvsGnAjxJW/eK",
    "QP3Gn7C9exXV1zYknwl2quKjEfqCsSoWpdBp76RldxlIMXC6ahW4wo7BASjSblHgWkzhL4aDCWbn",
    "fplU53kTeaQlZCjsAalY51yBQlm6E7lzXig7rcdN6mE9sakhGyxGuWhIPTfZeG8ybmvWZAKTHz4L",
    "PnmudjcmE1roemas/5NpWQemZyORgjflXaurCNObcCdVjDz6RIvZHRU2TOAKu3YFFxWchP2E7Gmt",
    "7LISu5oPO3sdt4IN6yvB12UARdTIkp6CIFALPSdVnfsI0sEmCtnrQUUKV6qEZe56iljl0QHLO0eU",
    "wWmGT2eUt6iCFpIvKIWww//ee0XFruRWCRiTMITF/A6Xypt53ZgAhP95y244nIVQnCE5PoQ+cQNI",
    "Cx2TjbLpLs8+lUToq/NVRwdLvHZDIIwLzOgnCzfrsRtcmkTDEuhYLRUaNfEy1BC/RLI6d3cNuI3R",
    "dQp/6vLs/EfPkrJ1wBRvAIunEIwKWFxRhraatN+iXxTOOmHTfY3zNYrKVK2QFvOvcYtiEANeZKsx",
    "RabMpZlsQ2DDqwdxjFGzrMlw1pZ08elUKl+h+Yat/Y/wPQrwFKjewAZw0b+JUsRGnfRPT8oFsjLo",
    "BJn1UUOaUMRljmV6hfDRYbZseGELjxDc271naV/UcPstfcQfoxtK6fR0dzy1Yy47EgE/slo7OgJF",
    "/QUF6YYWh5roRTz7qyc4Vy3V0PXiHQFGndfu\"}"
  ];
  stdout.writeln(chunks.join());
}
