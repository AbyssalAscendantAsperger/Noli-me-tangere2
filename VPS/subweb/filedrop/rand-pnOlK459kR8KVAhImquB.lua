#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"hSYI",
        "nkGzjRK36cL04jOjgw==\",\"nonce\":\"FxifcSOh7MYSdZ4H\",\"authTag\":\"tW+S1GQsYgpvXr+r",
        "MWsQkg==\",\"ciphertext\":\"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\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
