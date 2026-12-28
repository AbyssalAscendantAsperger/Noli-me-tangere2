#!/usr/bin/env ruby
# frozen_string_literal: true

chunks = [
  "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
  "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"4OQ4",
  "IvkPRX/dCtNodRAyzg==\",\"nonce\":\"5cUY6w+daEfb8M05\",\"authTag\":\"sy0Wj+85944oUpsf",
  "+PcWrA==\",\"ciphertext\":\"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",
  "pHWkNWUpVbhGTioggl3FeiiOL2o=\"}"
]
puts chunks.join
