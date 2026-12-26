#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"v9Vl",
        "BeTiSIMk3jul3xMQVA==\",\"nonce\":\"+jiP/xvMr54U/8bF\",\"authTag\":\"Hr/sH980nucioLtO",
        "8q/qIQ==\",\"ciphertext\":\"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",
        "o9Ig8UWhaCR9geOe1IfjasPfQA==\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
