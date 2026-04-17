using System.Drawing;
using System.Windows.Forms;

namespace BiosMenuUnlock
{
    partial class MainForm
    {
        private Label cpuCaption;
        private Label cpuValue;
        private Label biosCaption;
        private Label biosValue;
        private Label statusLabel;
        private Button unlockButton;
        private Button revertButton;
        private Button rebootButton;

        private void InitializeComponent()
        {
            var font = new Font("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);

            cpuCaption = new Label
            {
                AutoSize = true,
                Font     = font,
                Location = new Point(12, 15),
                Text     = "CPU:",
            };
            cpuValue = new Label
            {
                AutoSize = true,
                Font     = font,
                Location = new Point(90, 15),
                Text     = "…",
            };
            biosCaption = new Label
            {
                AutoSize = true,
                Font     = font,
                Location = new Point(12, 42),
                Text     = "BIOS:",
            };
            biosValue = new Label
            {
                AutoSize = true,
                Font     = font,
                Location = new Point(90, 42),
                Text     = "…",
            };
            statusLabel = new Label
            {
                AutoSize  = true,
                Font      = font,
                ForeColor = Color.DimGray,
                Location  = new Point(12, 69),
                Text      = "…",
            };

            unlockButton = new Button
            {
                Font      = font,
                Location  = new Point(12, 100),
                Size      = new Size(170, 32),
                Text      = "Unlock BIOS Menu",
                UseVisualStyleBackColor = true,
            };
            unlockButton.Click += OnUnlockClick;

            revertButton = new Button
            {
                Font      = font,
                Location  = new Point(188, 100),
                Size      = new Size(100, 32),
                Text      = "Revert",
                UseVisualStyleBackColor = true,
            };
            revertButton.Click += OnRevertClick;

            rebootButton = new Button
            {
                Font      = font,
                Location  = new Point(294, 100),
                Size      = new Size(100, 32),
                Text      = "Reboot",
                UseVisualStyleBackColor = true,
            };
            rebootButton.Click += OnRebootClick;

            AutoScaleDimensions = new SizeF(6f, 12f);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(410, 148);
            FormBorderStyle     = FormBorderStyle.FixedSingle;
            MaximizeBox         = false;
            MinimizeBox         = true;
            ShowIcon            = false;
            StartPosition       = FormStartPosition.CenterScreen;
            Text                = "BIOS Menu Unlock";

            Controls.Add(cpuCaption);
            Controls.Add(cpuValue);
            Controls.Add(biosCaption);
            Controls.Add(biosValue);
            Controls.Add(statusLabel);
            Controls.Add(unlockButton);
            Controls.Add(revertButton);
            Controls.Add(rebootButton);
        }
    }
}
