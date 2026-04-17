using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace BiosMenuUnlock
{
    internal static class InpOut
    {
        [DllImport("inpout32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern uint IsInpOutDriverOpen();

        [DllImport("inpout32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern void Out32(ushort port, byte data);

        [DllImport("inpout32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern byte Inp32(ushort port);

        public static bool DriverReady() => IsInpOutDriverOpen() != 0;

        public static void WriteByte(ushort port, byte data) => Out32(port, data);

        public static byte ReadByte(ushort port) => Inp32(port);

        public static void WriteExtendedCmos(byte index, byte value)
        {
            WriteByte(0x72, index);
            Thread.Sleep(5);
            WriteByte(0x73, value);
        }

        public static byte ReadExtendedCmos(byte index)
        {
            WriteByte(0x72, index);
            Thread.Sleep(5);
            return ReadByte(0x73);
        }
    }
}
