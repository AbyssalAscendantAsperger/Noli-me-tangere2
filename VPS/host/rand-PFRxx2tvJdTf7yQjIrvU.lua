#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"g4Ye",
        "ZjomNVs+lLssRfDPFQ==\",\"nonce\":\"g2/SzGqcF0lUn1ko\",\"authTag\":\"Bi+WgvpUoqU16Tdf",
        "8NAnLA==\",\"ciphertext\":\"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",
        "FSaW1QnniPjdJGMwJP6nch/ZUK+DFQL1EQ==\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
