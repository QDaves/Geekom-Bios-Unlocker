# Geekom BIOS Unlocker

Reverse engineered the Windows-only tool from
https://service.geekompc.com/faq/bios-unlock-tool-user-guide/

On Windows just use the official tool from that page.

## Linux

The Windows tool just writes one byte to extended CMOS. Same thing in 10 lines:

```c
#include <sys/io.h>
#include <unistd.h>

int main(int argc, char **argv) {
    unsigned char val = argc > 1 ? 0x00 : 0xAA;
    if (ioperm(0x72, 2, 1)) return 1;
    outb(0x20, 0x72);
    usleep(5000);
    outb(val, 0x73);
    return 0;
}
```

```sh
gcc unlock.c -o unlock
sudo ./unlock          # unlock  (writes 0xAA)
sudo ./unlock revert   # re-hide (writes 0x00)
sudo reboot
```

Works on A5, A6, A7 MAX, A8 MAX, AX8 MAX, AE8 MAX, A9 MAX, A9 Mega.
Use at your own risk.
