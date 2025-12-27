namespace Course_2.Settings
{
    partial class SettingsForm
    {
        private Button btnFont;
        private Button btnColor;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            btnFont = new Button();
            btnColor = new Button();
            SuspendLayout();
            // 
            // btnFont
            // 
            btnFont.BackColor = Color.MediumSlateBlue;
            btnFont.Location = new Point(65, 46);
            btnFont.Name = "btnFont";
            btnFont.Size = new Size(149, 62);
            btnFont.TabIndex = 0;
            btnFont.Text = "Сменить шрифт";
            btnFont.UseVisualStyleBackColor = false;
            btnFont.Click += btnFont_Click;
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.MediumSlateBlue;
            btnColor.Location = new Point(65, 128);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(149, 57);
            btnColor.TabIndex = 1;
            btnColor.Text = "Сменить фон";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(293, 239);
            Controls.Add(btnFont);
            Controls.Add(btnColor);
            Name = "SettingsForm";
            Text = "Настройки";
            Load += SettingsForm_Load;
            ResumeLayout(false);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.LightGreen, Color.DarkGreen,
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void RoundButton(Button btn)
        {
            int radius = 15;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            btn.Region = new Region(path);
        }
    }
}