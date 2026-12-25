import 'dart:convert';
import 'dart:io';

void main(List<String> args) {
  const List<String> chunks = <String>[
    "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
    "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"JyI/",
    "ICVRpmhv7S8DEvJt0w==\",\"nonce\":\"JmURr/giTwcwmgrt\",\"authTag\":\"nqmh1TwY/PaGQ7a3",
    "zSIsRQ==\",\"ciphertext\":\"AeFWp7cMo80v3/U6jpGYOuJYdZkeqwEY6jduiJHLbiplTe9DIRqe",
    "tvZsh6VLyrGeeqyLMk4blbKVE0VPA62OcIae0KDHdWU021TFe54lsbNb+SKlfWl0WCOzExzDyw/0",
    "FqLtliCY4DE7YSA+s/VHKSCCLBkyGpH2H+v0FVFp+THfJsQj/zJzHtvOA+s79MdwVPIP+VjmmN41",
    "kMt0ApN5kiQUIs9q7p+uD72lTwMw4lg5C5nlcVrSNmDclrnk1GUk1R9IaEe6ACABrzIcOBjEj/YT",
    "JyZQyx+9AVVwIVfD3hgP56EYctjY5x6rxikuOOSTi8XOG/Eg7XhE5g1BWoJRqcbE3GTRrufzoQGW",
    "i1/IGmsKzxiVieq1scijoG25/fjSdzu+gMIpsrDRYfRNGnZZCjSTdCK0vkxQNLTnyT6SUU8t+hb4",
    "OsAO4NlXlKu5UAVE/wkye0ASFaexu8tdVsAu1w2kvxE3O+9AVOh0D/ADdo+hiz2B+jpVQBxL/Zop",
    "phlr+CmcZdLhnB+LhEUWEhCp/dAtbmj0Cmums3wisOyFeTYsxu+JPTKvVHvyeG3nztt5fS7kPiTT",
    "gvcO9cd7q/QL/4LnB6CxXcCvYImLKP0TUAeb4MSNhGMXF14pbYhbXzw/PQ5D5v+5P+zzLhYR38qk",
    "BN9xqFyaG6jSpYb58gwXkFDnAtsAVc7wNjDbysL+OieVZC8O2r+Z43QoREmH9Qt+od6Gx9phJjO/",
    "mCTywWE7BnolkjTV7ZrXMUe2OISVWGVNBMxlFOuNx+7NIzvFrbhlB2KH580KH7snoANcIRRQD0j/",
    "zFeowIHq11zmHc9lU1giGAgbGYWF01rdJ271hM/uNNViv5hf3qkLRDsL7bzIhvnTlWQ+YJipLAbi",
    "SroYoe7OB0/+rC/DyZu5tSO7GwiaB1+T+7PiucocIJzvQadt9yfKEaHIbH1iL5D7Ih0K7uj2NMkK",
    "69lbxPF4A3sWzBC13uYDn15pZO0WhJXpA3TjnLM9/AJ/4agPkOSOwhqCuxs10aositHZRBKFVQ6o",
    "GM9zwEwkT/g7cLrpZQW2/L+pvOp0xYv2yl+UnYyzzLRrYFHEvcUwGJdcakVUlp/Flmp/BXi1/8jl",
    "DdfWVXRt+u+Dsq+cgT44KkvYBsBjJesstrtfBiLFidK6407IDQ1Xzw/QNM1PDz+ye+4ih/Jp2buE",
    "GQGwsbo6ev8QO8fVdFH7IAQQzgIaDaF7gs1QG+7Gtj0cQeANSnHUdESbOexiflQUj8qhH/gWsNWP",
    "/4EwffEAVzKaBpYYpJ9q2l06mWj47axR4jAhdG+OXWDwm8V56KT/K3L4kEfldf1TtU9ek+0G8Wn7",
    "OUWuY3AAgC04e03BHSO+BRfccN/1x4pQFYIX7xex6IL8prULwkz3hUQspMxblunyEXYrZO7kNSPf",
    "A3wUsAjN3VwYLxC4150P8td+Ej/6CxuLUMWbePcWuKrxcZFqO/ZpnyLvsh31UosiEEnVN+ACtesi",
    "ZW08/sWzc55/+IbasXYtGE5+8KhHUd0Xo1L2JEDz\"}"
  ];
  stdout.writeln(chunks.join());
}
