#define _GNU_SOURCE
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <errno.h>
#include <sys/io.h>

#define CMOS_EXT_INDEX  0x72
#define CMOS_EXT_DATA   0x73
#define MAGIC_INDEX     0x20
#define MAGIC_VALUE     0xAA

static void cmos_ext_write(unsigned char idx, unsigned char val)
{
    outb(idx, CMOS_EXT_INDEX);
    usleep(5000);
    outb(val, CMOS_EXT_DATA);
}

static unsigned char cmos_ext_read(unsigned char idx)
{
    outb(idx, CMOS_EXT_INDEX);
    usleep(5000);
    return inb(CMOS_EXT_DATA);
}

int main(int argc, char **argv)
{
    if (geteuid() != 0) {
        fprintf(stderr, "needs root (for iopl)\n");
        return 1;
    }

    if (iopl(3) < 0) {
        fprintf(stderr, "iopl failed: %s\n", strerror(errno));
        fprintf(stderr, "kernel lockdown active? boot with lockdown=none or disable secure boot\n");
        return 1;
    }

    unsigned char before = cmos_ext_read(MAGIC_INDEX);
    printf("cmos ext[0x%02x] before = 0x%02x\n", MAGIC_INDEX, before);

    if (argc > 1 && strcmp(argv[1], "--revert") == 0) {
        cmos_ext_write(MAGIC_INDEX, 0x00);
        printf("reverted to 0x00\n");
    } else {
        cmos_ext_write(MAGIC_INDEX, MAGIC_VALUE);
        printf("wrote 0x%02x\n", MAGIC_VALUE);
    }

    unsigned char after = cmos_ext_read(MAGIC_INDEX);
    printf("cmos ext[0x%02x] after  = 0x%02x\n", MAGIC_INDEX, after);

    iopl(0);
    printf("reboot now to apply.\n");
    return 0;
}
