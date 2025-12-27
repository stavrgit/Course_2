using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course_2.Settings
{
    public partial class SettingsForm : Form
    {
        private Control targetControl;
        public SettingsForm(Control target)
        {
            InitializeComponent();
            targetControl = target;
            btnColor.Paint += (s, e) => RoundButton(btnColor);
            btnFont.Paint += (s, e) => RoundButton(btnFont);
        }
        private void btnFont_Click(object sender, EventArgs e)
        {
            using (var fontDialog = new FontDialog())
            {
                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    ApplyFont(targetControl, fontDialog.Font);
                }
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (var colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    targetControl.BackColor = colorDialog.Color;
                }
            }
        }

        private void ApplyFont(Control control, Font font)
        {
            control.Font = font;
            foreach (Control child in control.Controls)
            {
                ApplyFont(child, font);
            }
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
