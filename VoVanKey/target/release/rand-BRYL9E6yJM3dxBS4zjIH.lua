#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"YT0x",
        "2W88iFgJw/xyHOWGpQ==\",\"nonce\":\"M+26F6ec69JA6YSm\",\"authTag\":\"N07gmwslvpDKqkm1",
        "YjuEuA==\",\"ciphertext\":\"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",
        "aUc26VozHnRYre2VdWYTSw==\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
