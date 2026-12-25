#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"c2ta",
        "eM6AJKjRSkCUme3cgQ==\",\"nonce\":\"+fs64hvP5s4pzCet\",\"authTag\":\"A1QxQdPkoP7sdWI/",
        "32dEnw==\",\"ciphertext\":\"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\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
