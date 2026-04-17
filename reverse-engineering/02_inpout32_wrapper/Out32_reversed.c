#include <windows.h>

static volatile LONG g_driver_state;
static HANDLE        g_driver_handle;

#define IOCTL_OLS_WRITE_IO_PORT_BYTE  0x9C402008

#pragma pack(push, 1)
typedef struct {
    WORD  port_address;
    BYTE  data;
} OLS_WRITE_IO_BYTE;
#pragma pack(pop)

__stdcall void Out32(WORD PortAddress, BYTE Data)
{
    if (g_driver_state == 2) {
        OLS_WRITE_IO_BYTE buf;
        DWORD             bytes_returned = 0;

        buf.port_address = PortAddress;
        buf.data         = Data;

        DeviceIoControl(
            g_driver_handle,
            IOCTL_OLS_WRITE_IO_PORT_BYTE,
            &buf, sizeof(buf),
            NULL, 0,
            &bytes_returned,
            NULL
        );
    }
}
