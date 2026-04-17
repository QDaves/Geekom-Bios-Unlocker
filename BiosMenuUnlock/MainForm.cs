using System;
using System.Windows.Forms;

namespace BiosMenuUnlock
{
    public partial class MainForm : Form
    {
        private const byte CmosIndexUnlock = 0x20;
        private const byte CmosMagicValue  = 0xAA;
        private const byte CmosResetValue  = 0x00;

        public MainForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            cpuValue.Text  = SystemInfo.CpuName();
            biosValue.Text = SystemInfo.BiosVersion();

            var current = InpOut.DriverReady() ? $"0x{InpOut.ReadExtendedCmos(CmosIndexUnlock):X2}" : "n/a";
            statusLabel.Text = $"CMOS[0x{CmosIndexUnlock:X2}] = {current}";
        }

        private void OnUnlockClick(object sender, EventArgs e)
        {
            if (!EnsureDriver()) return;

            InpOut.WriteExtendedCmos(CmosIndexUnlock, CmosMagicValue);
            Refresh();

            var readback = InpOut.ReadExtendedCmos(CmosIndexUnlock);
            if (readback != CmosMagicValue)
            {
                MessageBox.Show(
                    $"Write failed: CMOS[0x{CmosIndexUnlock:X2}] reads back 0x{readback:X2}, expected 0x{CmosMagicValue:X2}.\n" +
                    "Your chipset likely has the extended CMOS bank write-locked.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            unlockButton.Text    = "Menu unlocked — reboot required";
            unlockButton.Enabled = false;
            statusLabel.Text     = $"CMOS[0x{CmosIndexUnlock:X2}] = 0x{readback:X2}";
            MessageBox.Show("BIOS hidden menu unlocked. Please reboot to apply.",
                "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnRevertClick(object sender, EventArgs e)
        {
            if (!EnsureDriver()) return;

            InpOut.WriteExtendedCmos(CmosIndexUnlock, CmosResetValue);
            var readback = InpOut.ReadExtendedCmos(CmosIndexUnlock);
            statusLabel.Text     = $"CMOS[0x{CmosIndexUnlock:X2}] = 0x{readback:X2}";
            unlockButton.Text    = "Unlock BIOS Menu";
            unlockButton.Enabled = true;
        }

        private void OnRebootClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reboot now?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                PowerControl.Reboot();
            }
        }

        private bool EnsureDriver()
        {
            if (InpOut.DriverReady()) return true;
            MessageBox.Show(
                "inpout32 kernel driver not loaded.\n" +
                "Run this application as administrator and make sure inpout32.dll sits next to the exe.",
                "Driver error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
