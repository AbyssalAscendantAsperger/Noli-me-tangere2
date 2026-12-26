#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"LaaU",
        "93O8JuRLPpp8XugkYw==\",\"nonce\":\"/NtHj7JrMf+4roTp\",\"authTag\":\"imoyI7awR6hIPLOR",
        "GfCJCQ==\",\"ciphertext\":\"hJclw5Srd1GWbHu+Ji1GDFaodANHII+AAf9ed3Mtf4EpoOEg+N1Z",
        "sP1SHyhsl3pyIMH6mOFihB0UTUGydjiFiz8BhJatTcnB7Hoe+jHGR+MsnW7Qz0NKOo8tomNCfRJw",
        "SJCCls51CGqYRPY1g618QREZ5h/67ffFqpZOpaTsY5l25GVe8wMDyLz1BJ/8PiVdw5qMsQTozfyp",
        "5EajVcSVJVr6AKkvPw78qBk1zaejlsvnRmznRstsQbVseo0LvPGLOkgkwqeQWL+cZLhujDucdZHO",
        "rza91xr17hT359UT6EAmZ52yHtMMu3oIjfncpbUqQIrhMUnAhWEYlOqm2nBSow1b4V/FyENzTgbv",
        "ecaiRbY5CyBHIo7PkGZ6e9WgWDBFZLV4TPPGcEUH+D7Tn+ZF2NIhLFIyVVonq7cRtN3EsSvTF8wI",
        "EUAZsOjBSoKxDayndrpdmMr0apvhL33J+epcOSaY39iyOCHR+zLa6dM/hen21eUDcyjmcmpzaCn5",
        "KQEL8TLUBNwgDAJrfFAH86LpLCq2zHrAXQ2T1aj0hyvyLNEVvsrmn3pXKlCJsYbTOtW7xKKdRxHJ",
        "VRG2qi1sA67YmBGQxQ5S/HuXhg8GT2nidvNZRD7Sf0ZUAI6OiU5yW+FeWJ6qUi76To+2phYRX5mf",
        "9Ybt5+tD4K2M8qd83bK2+lTTyJDijB27wmM2T+Zi4OpuHzLF67Zdb5EjRyaAvPM8TAGQSEEadIe2",
        "ySexNpauHfHjGEsB5VFIlb58/KNWiShvewQxrsP3x+DRwMLFijLYIuRVKjtvE3t04h5fngqJcHaX",
        "EfUCB98nwP83SQ2xu6cKEiQa85beNWaIKgSr5VFAuzZiPA85zKPHL9xnVA/5OZc6D3FdRMdnG8Dn",
        "D5paU4ZBDIkYn1wBJm97K97POmivwlKb7Q4wR6yKl4sjHK0qwfGRzrKhuuuGWBP1G/JRO72fX8cA",
        "lz7p913RP+r0CTAR/2Q9efOLMAJBSUU0CSBf1lEI5GoNXQOx4XYiEJPWYrW3ZOI+dSSBRWDi6Jd7",
        "y/wAJU9waIGOhRV2WyJuYua52EYwchq0wvmer8pp4PcK9USaRKRn6B0Wo5w7dHr740Wlto378vn8",
        "6wGV0Ucu4LrVdHfCy5QRLb/pxJfpwiS3XvF2JjxzwkoF2HOH7lCp4+I+sf5ioHExiXV6YGhQ+mzK",
        "N9pNl47sNgzhiJnikIcmPiXxJ8HWvMObonO/vbp4XAToi6VFof1JMTRB8RjwgUCLt3scXq9A0D4C",
        "5X4EPrExjdVP2sjXsGKYlQ==\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
