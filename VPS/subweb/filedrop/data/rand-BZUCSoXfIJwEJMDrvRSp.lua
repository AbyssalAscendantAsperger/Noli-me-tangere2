#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"nqbY",
        "gocyZPubES+uFBLuJA==\",\"nonce\":\"1V4FHHT6AApqpUgp\",\"authTag\":\"rkLA47H/uNJ4wAaM",
        "KCwMWQ==\",\"ciphertext\":\"F6G7+TyqKkFZo6x+FhQq53bIdu1QOIiP7uUKB3Hx5MY6uD21qNmI",
        "bSHS4jeWxvwW/6JwjiU16LbJpGA5UydaHtTUYuX39PlHJvOLFs7fiUH4rC0/71T/J8GYr4BovEEu",
        "f90DGuPI6p85X/lmxnEyok8/IydWU6AipAtJCjJr4zY0weTPoP7VuqbwifJ8oHJ4GM86M46xhoY/",
        "4okVVMJSpg3a4I02Jn9EVDyb1QoPxLvzynLLxh4PoIagbFsVfQ0z1Nq2Gdfn68wUduF2qJtP/YSg",
        "oG8gAETs8+f5B/LbXsqAv3eyKw6pH0SdF3PoMVjWkbu+Qh4h7dCDDmbum32oW37FeWpKqz8yfwS3",
        "bta/qL/PUaObota2bS4mjC/mTkOM8YTvsF0pNKy4eO+8HTWFR2e/A0dlM33gdXyMzvosdROwRFiL",
        "Bdf+/EHshlAl+acZ1qc9gMZeukbZMsD8cHrHbJW7WaFYz7S8gUJN6ASfKfi1Ua4r3JKqKZHHCP0r",
        "YEWKzNeJ+3+nmmIvRRypwc064k2PdlrBj1bKAnRFwvrZitOR9S/kiMVjMMGl0YORRuk+2rQnXrtX",
        "qBxnyORW3k54QwAFUI8wnGcohu3tnzJh1Ya3EP3aeGIQSrqiRviCFdZLIzWDeBmew6b+VhumPy7x",
        "9oZLsvVJkMheJrPRzYniCTAJml403aV4NRDsro/mE0Pme/4FUMJ8o2vG77p6dIKu3AR7CKG6JyiT",
        "sG+60ZCAWvIHNQjtuQ2297TTDjo3nBeXrwVujNJklCEcVCzPLwt6mTvNvw/aYgSF7Ze8G4wd5uh8",
        "gc/zTH2e6JFRReJPGBdxsmYCWDatDJQ6U8YFtYyk9ChuvLLQlkWQybOB2kZ2NGGc6hQq2pDybLp+",
        "Er6pSIlIOPcc4/puNqhtZaNYsecju6YRBotL/UVgDaJp2bZHYv7zoRbs1kPhMOK72u6RBtwbkg7Y",
        "8l4LcOTEgPMi2lZtRLYXNcTI/cmmpAvCVm/V6tjnTUz4vbfrbOV8pKUnc+iz0qtrpGxVPvrKxzp3",
        "hgeK22hARHpm5gFDwI+cKv7QKlo2qQifhqFMZBhbbms3z6nmkLis66DYCkdKe51RLUXDrKTjUSTn",
        "iC2nON5XCCL0zaMD/PgrgG+A65VLVyC+jwoZCA9Ywc0JHmdlhnTAFJVHTrPh6r9yM37hbCLv/Gn4",
        "23KCXaRWhkaxAXEM8f7JByzWV3EJLqdoyjwYsm7+JKRDRMn9x/buaybCEZAip20SSngoOY/BvFVA",
        "IhYv1UDHrGTmW35nmERc8YFefQ89J5HIbcIGQkglUezLS2mJgJqG+JR9jJWh5uIZud+RveHWGfy1",
        "jwGhMzFLgmGHA64y4pn1tx1c1ZbITtghAxSn25b0KTWCXINaHWMN6emq6WHqqHCwP71d/3kd6rl7",
        "Q6Vw8YkK2UZAgtgKDC2ZY4JRFQ==\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
