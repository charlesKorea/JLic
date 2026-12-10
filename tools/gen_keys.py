#!/usr/bin/env python3
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
sys.path.insert(0, HERE)

from jlic_crypto import write_key_files

write_key_files(
    os.path.join(ROOT, "Keys", "issuer.keys"),
    os.path.join(ROOT, "JLic.Core", "Embedded", "client.keys"),
)
print("wrote issuer.keys and client.keys")
