#!/usr/bin/env python3
import os, sys, time, struct

if os.geteuid() != 0:
    sys.exit("needs root")

CMOS_EXT_INDEX = 0x72
CMOS_EXT_DATA  = 0x73
MAGIC_INDEX    = 0x20
MAGIC_VALUE    = 0xAA

def port_write(port, val):
    with open("/dev/port", "wb", buffering=0) as f:
        f.seek(port)
        f.write(bytes([val & 0xFF]))

def port_read(port):
    with open("/dev/port", "rb", buffering=0) as f:
        f.seek(port)
        return f.read(1)[0]

def cmos_ext_write(idx, val):
    port_write(CMOS_EXT_INDEX, idx)
    time.sleep(0.005)
    port_write(CMOS_EXT_DATA, val)

def cmos_ext_read(idx):
    port_write(CMOS_EXT_INDEX, idx)
    time.sleep(0.005)
    return port_read(CMOS_EXT_DATA)

before = cmos_ext_read(MAGIC_INDEX)
print(f"cmos ext[0x{MAGIC_INDEX:02x}] before = 0x{before:02x}")

revert = len(sys.argv) > 1 and sys.argv[1] == "--revert"
new_val = 0x00 if revert else MAGIC_VALUE
cmos_ext_write(MAGIC_INDEX, new_val)

after = cmos_ext_read(MAGIC_INDEX)
print(f"cmos ext[0x{MAGIC_INDEX:02x}] after  = 0x{after:02x}")
print("reboot now to apply.")
