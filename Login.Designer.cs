namespace DiagnoseApplication
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            pictureBox3 = new PictureBox();
            UnameTb = new Guna.UI2.WinForms.Guna2TextBox();
            PasswordTb = new Guna.UI2.WinForms.Guna2TextBox();
            LoginBtn = new Guna.UI2.WinForms.Guna2Button();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(components);
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(UnameTb);
            panel1.Controls.Add(PasswordTb);
            panel1.Controls.Add(LoginBtn);
            panel1.Location = new Point(21, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(502, 459);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(445, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(41, 34);
            pictureBox1.TabIndex = 46;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(204, 29);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(100, 104);
            pictureBox3.TabIndex = 45;
            pictureBox3.TabStop = false;
            // 
            // UnameTb
            // 
            UnameTb.CustomizableEdges = customizableEdges1;
            UnameTb.DefaultText = "";
            UnameTb.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            UnameTb.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            UnameTb.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            UnameTb.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            UnameTb.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            UnameTb.Font = new Font("Segoe UI", 10F);
            UnameTb.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            UnameTb.Location = new Point(99, 217);
            UnameTb.Margin = new Padding(7, 9, 7, 9);
            UnameTb.Name = "UnameTb";
            UnameTb.PlaceholderText = "UserName";
            UnameTb.SelectedText = "";
            UnameTb.ShadowDecoration.CustomizableEdges = customizableEdges2;
            UnameTb.Size = new Size(298, 53);
            UnameTb.TabIndex = 44;
            // 
            // PasswordTb
            // 
            PasswordTb.CustomizableEdges = customizableEdges3;
            PasswordTb.DefaultText = "";
            PasswordTb.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            PasswordTb.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            PasswordTb.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            PasswordTb.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            PasswordTb.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            PasswordTb.Font = new Font("Segoe UI", 10F);
            PasswordTb.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            PasswordTb.Location = new Point(99, 288);
            PasswordTb.Margin = new Padding(7, 9, 7, 9);
            PasswordTb.Name = "PasswordTb";
            PasswordTb.PasswordChar = '*';
            PasswordTb.PlaceholderText = "Password";
            PasswordTb.SelectedText = "";
            PasswordTb.ShadowDecoration.CustomizableEdges = customizableEdges4;
            PasswordTb.Size = new Size(298, 54);
            PasswordTb.TabIndex = 43;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = Color.White;
            LoginBtn.BorderRadius = 15;
            LoginBtn.CustomizableEdges = customizableEdges5;
            LoginBtn.DisabledState.BorderColor = Color.DarkGray;
            LoginBtn.DisabledState.CustomBorderColor = Color.DarkGray;
            LoginBtn.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            LoginBtn.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            LoginBtn.FillColor = Color.FromArgb(255, 255, 128);
            LoginBtn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = Color.Black;
            LoginBtn.Location = new Point(85, 385);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.ShadowDecoration.CustomizableEdges = customizableEdges6;
            LoginBtn.Size = new Size(312, 53);
            LoginBtn.TabIndex = 38;
            LoginBtn.Text = "Login";
            LoginBtn.Click += LoginBtn_Click;
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 25;
            guna2Elipse1.TargetControl = this;
            // 
            // guna2Elipse2
            // 
            guna2Elipse2.BorderRadius = 25;
            guna2Elipse2.TargetControl = panel1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowFrame;
            label1.Location = new Point(85, 150);
            label1.Name = "label1";
            label1.Size = new Size(351, 26);
            label1.TabIndex = 47;
            label1.Text = "Diagnose Center Management System";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(543, 500);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private Guna.UI2.WinForms.Guna2Button LoginBtn;
        private Guna.UI2.WinForms.Guna2TextBox UnameTb;
        private Guna.UI2.WinForms.Guna2TextBox PasswordTb;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Label label1;
    }
}