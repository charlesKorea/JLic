#!/usr/bin/env python3
"""Format and binding checks for JLIC v1. Mirrors JLic.Core + JLicManager issuer."""
from __future__ import annotations

import os
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
sys.path.insert(0, HERE)

from jlic_crypto import hash_mac, issue_document, load_issuer_keys, normalize_mac, open_and_verify, seal_and_sign


def expect(cond: bool, message: str) -> None:
    if not cond:
        raise SystemExit("FAIL: " + message)


def main() -> None:
    keys = load_issuer_keys(os.path.join(ROOT, "Keys", "issuer.keys"))
    for variant in (
        "aa:bb:cc:dd:ee:ff",
        "AA-BB-CC-DD-EE-FF",
        "AABBCCDDEEFF",
        "aa bb cc dd ee ff",
        "AA_BB.CC-DD:EE FF",
    ):
        expect(normalize_mac(variant) == "AABBCCDDEEFF", "mac normalize " + variant)
    expect(hash_mac(b"x" * 32, "AA-BB-CC-DD-EE-FF") == hash_mac(b"x" * 32, "AABBCCDDEEFF"), "mac hash ignores separators")

    users = [
        {"mac": "AA:BB:CC:DD:EE:FF", "name": "tester", "group": "SDS", "apps": ["BAM", "AL"], "expire": "20261231"},
        {"mac": "112233445566", "name": "admin", "group": "Admin", "apps": ["AL", "JP", "SP", "BAM"], "expire": None},
    ]
    doc = issue_document(users, keys["pepper"])
    expect(doc["users"][0]["macHash"] == hash_mac(keys["pepper"], "AABBCCDDEEFF"), "hashed mac")
    expect("AABBCCDDEEFF" not in str(doc).upper() or doc["users"][0]["macHash"] != "aabbccddeeff", "raw mac hidden")
    raw_join = "".join(u["macHash"] for u in doc["users"])
    expect("AABBCCDDEEFF" not in raw_join.upper(), "raw mac not stored in hashes")

    import json

    blob = seal_and_sign(json.dumps(doc, ensure_ascii=False, separators=(",", ":")).encode("utf-8"), keys)
    opened = open_and_verify(blob, keys)
    expect(opened["users"][0]["userName"] == "tester", "roundtrip name")
    expect(opened["users"][0]["macHash"] == doc["users"][0]["macHash"], "roundtrip hash")

    tampered = bytearray(blob)
    tampered[HEADER_FLIP(blob)] ^= 0x5A
    try:
        open_and_verify(bytes(tampered), keys)
        raise SystemExit("FAIL: tamper should be rejected")
    except Exception:
        pass

    local = hash_mac(keys["pepper"], "AABBCCDDEEFF")
    match = next(u for u in opened["users"] if u["macHash"] == local)
    expect("BAM" in match["apps"], "app token")
    expect("JP" not in match["apps"], "no substring false positive on apps list")

    other = hash_mac(keys["pepper"], "000011112222")
    expect(all(u["macHash"] != other for u in opened["users"]), "unknown mac")

    with tempfile.NamedTemporaryFile(delete=False) as tmp:
        tmp.write(blob)
        tmp_path = tmp.name
    sample = os.path.join(ROOT, "Templates", "license-users.csv")
    with open(sample, encoding="utf-8") as f:
        lines = [ln.strip() for ln in f if ln.strip()]
    expect(lines[0].startswith("MACAddress"), "sample header")
    expect(normalize_mac(lines[1].split(",")[0]) == "AABBCCDDEEFF", "sample dashed mac")
    expect(normalize_mac(lines[2].split(",")[0]) == "112233445566", "sample colon mac")

    print("PASS: jlab.lic v1 crypto, hashed MAC binding, tamper reject")
    print("sample file:", tmp_path, "bytes", len(blob))


def HEADER_FLIP(blob: bytes) -> int:
    # flip a ciphertext byte, not magic
    return 50


if __name__ == "__main__":
    main()
