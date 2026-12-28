#!/usr/bin/env lua
local io = require("io")
local table = require("table")

local function main()
    local chunks = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"1j18",
        "AEoTysUt4GdimWAjFQ==\",\"nonce\":\"h/8/8jNcbGNgVy+d\",\"authTag\":\"+MoZPx9r0JHGpYK7",
        "FLNyfw==\",\"ciphertext\":\"KQt/Wnn7R1mM6jhipN75Y6xvxebLCE695y0113I/LCPNPRqRBz6J",
        "j5JN9U5aMmBAiB/XOajKAbuyNHsfM/dz8u/uFH9gylUMluJOXNSqndVmTAg4rmSRPbuJss297W85",
        "C0jm3B9Gf59cWswtXzqtpV9psQijIwkIwC7AD3I3+dOzaxVDCmrygbeC6eKiIX4UBESIskRvkqs4",
        "DStlkhcooY7gyXx9kFzJrdiZwmA8yJocHmxZITwetqxKKYZV/mic9e/4QDtPMK6HVV5vVwfLDMKJ",
        "loB01dbGXfasVsrQvarwKZRjvYRvuGMSC4e8ra/CPvn5DUZCulyU1OZ8uymk6SKRLN/CM/92JaUW",
        "HZ4MAlFbqGi9D689QDS61qvGKH7g2uXECzr3yc2Hihg/l0yubzFCAXuHOu42CBOamu3ruFBborEh",
        "m/ffDiR2ZTQG6a1dhHfD6dHzX9z/89qGQOjXoJsIExYYuhWo/kh4Ovy2dBG3yvqtXOWseFodo7DO",
        "VMI1GcT9qBqyvFLAa3SuIXV+2wOPk4CjjXcAyUxDjLcVndEWK9aKYWvths4OvlXe8M2QHsfE/dj1",
        "ZIyIRwiSKX7vVSfCEmpypr4S4GH/OwBlUt99QVmbo/IGSbKu5NdFdzA9+n0wEwbNgE0IGCPHREb8",
        "yvnFaScUB0n4Auj+JcozhtWBGhZ7MicU9MWWcwKSgjOzpJkuprv7aoqf5iyKqmKxO3ystDJjg5VI",
        "2o3rJOl215BIMALtaD8bdVMsMnOrTPvMBBkKQ8kHZIeDnZW5fBdgMmgpPj5BXbXlTaRdKHcYlaVb",
        "kIreBCyyJutqIdSqSxaJLtgAJY+wFiw5kZkXF+jFWs39K3hyKqFdDJjX7B7bHm854j52SKAFLR8E",
        "Wle8PD98TyzB7qZy5TprwvJfXjv/bTrPlpXD9W7HBZzrEqJYLJ2MJm1xDV444FSWBzUrCWcyI5ui",
        "T6JYK1m/W7Gv2Ig0mFar69f1e/gAX6HrWm+1DVV8w98Op0CnQiNGBa4ROh6dQSatSJBL6+Q7tYD8",
        "0hD88aO+wlc9LOxR6YknkZbFG9fOYPkyjgpAvdTsZRu3dOtSAkrRZb7sPAolEg7WYtlU7Egn5qUr",
        "7a7h9qzFeJ1oxRflyk2uwFzeoQIMAqRDbGCCt97VqZvAMfBTgep6juzR6WsSyBD6ysPF+FBXibDj",
        "/fzMkozaZeOCElofB7MjbT8DXMyMaIuinqwyS4f7wVjFlfUyBNQIwxFvLjfVZEV+S39woSJRn10V",
        "SZKE4lZSwtDrIK4+Pyjk+7rleCns/YxOeikYBuv9QlcR8UKdnUhCUuYo19G+UhiUaFTfDqZF8QMX",
        "s5+PEq2sp88pkiw86plNNhxiwY2FAx7tV/XU3Qgu99KPMHoIPbqeoac7x1XN5ZT/LgeTgk1Yyg/4",
        "L/DbONSbA7MXnEOoPN0E+P4tGjy5EhXDy3uZElmDjztS6D43hF7xYFM63y8YicDPGIC4uA94xaTG",
        "aYOaImoOJrQI4r9jzv4xsY4PXZrCrtKZApYZ9g78LZwYH/9AGbeOMFwFbIky4fX8JgqrbiWs1zSL",
        "d3ErXFeCkfYL0cMq31InqVDi0IQJVBavTj4B9VHAAGE2QVtZ+fPHHQVpZI1t4US5D2+PgKRpv5tJ",
        "73oZqPU2s18/qJHBfNHPExyzJ7WsJekxvXkIqaa8RIcR3quc7dz8Vlkd9AlCFx6Fff4dih+RlpWG",
        "RPmimf9C6fwgQHMCIKKHqFDG+sgBXqJhsnVNdEZudlYLutZSThsuAo0aAqw9hqrdkJWFicAeb2NX",
        "qAlaj3YJY8Q7gHRL1mg6VVhy2RTObN9nOO6l7n/UglojQLl1/tS5b31LCJNy6R3yndX5tdBK058W",
        "9qHDegUPVJPpQLQ1MbJu8B/sYI31BGnY6RxMb4zlsZK6LS1bMx8oxmeguCwZBfnFcTXvCtr4rY4Y",
        "I5i0mhCay35sI0ue2/K17Ow=\"}"
    }
    io.write(table.concat(chunks), "\n")
end

main()
