#include <ntddk.h>

#define IOCTL_OLS_WRITE_IO_PORT_BYTE    0x9C402008
#define IOCTL_OLS_READ_IO_PORT_BYTE     0x9C402004

#pragma pack(push, 1)
typedef struct {
    USHORT port;
    UCHAR  data;
} OLS_IO_PORT_BYTE;
#pragma pack(pop)

NTSTATUS DriverDispatchIoControl(PDEVICE_OBJECT dev, PIRP irp)
{
    PIO_STACK_LOCATION sp = IoGetCurrentIrpStackLocation(irp);
    ULONG  ioctl = sp->Parameters.DeviceIoControl.IoControlCode;
    PVOID  buf   = irp->AssociatedIrp.SystemBuffer;
    ULONG  inlen = sp->Parameters.DeviceIoControl.InputBufferLength;
    NTSTATUS st  = STATUS_INVALID_DEVICE_REQUEST;
    ULONG  info  = 0;

    switch (ioctl) {
    case IOCTL_OLS_WRITE_IO_PORT_BYTE:
        if (inlen >= sizeof(OLS_IO_PORT_BYTE)) {
            OLS_IO_PORT_BYTE *p = (OLS_IO_PORT_BYTE*)buf;
            __outbyte(p->port, p->data);
            st = STATUS_SUCCESS;
        }
        break;

    case IOCTL_OLS_READ_IO_PORT_BYTE:
        if (inlen >= sizeof(USHORT)) {
            USHORT port = *(USHORT*)buf;
            *(UCHAR*)buf = __inbyte(port);
            info = sizeof(UCHAR);
            st   = STATUS_SUCCESS;
        }
        break;
    }

    irp->IoStatus.Status      = st;
    irp->IoStatus.Information = info;
    IoCompleteRequest(irp, IO_NO_INCREMENT);
    return st;
}
