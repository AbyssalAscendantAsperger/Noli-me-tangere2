#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"WuK/",
        "gGhYQ4/+fjEREx8hYw==\",\"nonce\":\"u1ulFq2hZNejjMG0\",\"authTag\":\"FtkMfw8xtAyZqnaY",
        "kAs8yQ==\",\"ciphertext\":\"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",
        "MP1qHtVK9HQDCGq5vQ==\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
