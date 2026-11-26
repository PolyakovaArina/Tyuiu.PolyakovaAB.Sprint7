namespace Project.V4
{
    partial class FormHelp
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
            buttonSayOk_PAV = new Button();
            panelMadeCool1_PAV = new Panel();
            labelHelpPanel1_PAV = new Label();
            panelMadeCool2_PAV = new Panel();
            labelHelpPanel2_PAV = new Label();
            panelMadeCool3_PAV = new Panel();
            labelHelpPanel3_PAV = new Label();
            panelMadeCool4_PAV = new Panel();
            labelHelpPanel4_PAV = new Label();
            panelMadeCool1_PAV.SuspendLayout();
            panelMadeCool2_PAV.SuspendLayout();
            panelMadeCool3_PAV.SuspendLayout();
            panelMadeCool4_PAV.SuspendLayout();
            SuspendLayout();
            // 
            // buttonSayOk_PAV
            // 
            buttonSayOk_PAV.BackColor = Color.FromArgb(255, 128, 128);
            buttonSayOk_PAV.Location = new Point(681, 401);
            buttonSayOk_PAV.Name = "buttonSayOk_PAV";
            buttonSayOk_PAV.Size = new Size(104, 38);
            buttonSayOk_PAV.TabIndex = 0;
            buttonSayOk_PAV.Text = "Понятно";
            buttonSayOk_PAV.UseVisualStyleBackColor = false;
            buttonSayOk_PAV.Click += buttonSayOk_PAV_Click;
            // 
            // panelMadeCool1_PAV
            // 
            panelMadeCool1_PAV.BackColor = Color.FromArgb(192, 192, 255);
            panelMadeCool1_PAV.Controls.Add(labelHelpPanel1_PAV);
            panelMadeCool1_PAV.Location = new Point(29, 57);
            panelMadeCool1_PAV.Name = "panelMadeCool1_PAV";
            panelMadeCool1_PAV.Size = new Size(200, 313);
            panelMadeCool1_PAV.TabIndex = 1;
            // 
            // labelHelpPanel1_PAV
            // 
            labelHelpPanel1_PAV.AutoSize = true;
            labelHelpPanel1_PAV.Font = new Font("Segoe UI", 9F);
            labelHelpPanel1_PAV.Location = new Point(17, 77);
            labelHelpPanel1_PAV.Name = "labelHelpPanel1_PAV";
            labelHelpPanel1_PAV.Size = new Size(169, 60);
            labelHelpPanel1_PAV.TabIndex = 0;
            labelHelpPanel1_PAV.Text = "Поле, в котором будут \r\nпоказаны имеющиеся\r\n в архиве книги.\r\n";
            // 
            // panelMadeCool2_PAV
            // 
            panelMadeCool2_PAV.BackColor = Color.FromArgb(255, 192, 192);
            panelMadeCool2_PAV.Controls.Add(labelHelpPanel2_PAV);
            panelMadeCool2_PAV.Location = new Point(235, 57);
            panelMadeCool2_PAV.Name = "panelMadeCool2_PAV";
            panelMadeCool2_PAV.Size = new Size(164, 313);
            panelMadeCool2_PAV.TabIndex = 2;
            // 
            // labelHelpPanel2_PAV
            // 
            labelHelpPanel2_PAV.AutoSize = true;
            labelHelpPanel2_PAV.Location = new Point(14, 77);
            labelHelpPanel2_PAV.Name = "labelHelpPanel2_PAV";
            labelHelpPanel2_PAV.Size = new Size(137, 80);
            labelHelpPanel2_PAV.TabIndex = 0;
            labelHelpPanel2_PAV.Text = "Поле, с помощью \r\nкоторого можно \r\nдобавить в архив \r\nновую книгу.";
            // 
            // panelMadeCool3_PAV
            // 
            panelMadeCool3_PAV.BackColor = Color.FromArgb(192, 255, 255);
            panelMadeCool3_PAV.Controls.Add(labelHelpPanel3_PAV);
            panelMadeCool3_PAV.Location = new Point(564, 57);
            panelMadeCool3_PAV.Name = "panelMadeCool3_PAV";
            panelMadeCool3_PAV.Size = new Size(218, 313);
            panelMadeCool3_PAV.TabIndex = 3;
            // 
            // labelHelpPanel3_PAV
            // 
            labelHelpPanel3_PAV.AutoSize = true;
            labelHelpPanel3_PAV.Location = new Point(16, 77);
            labelHelpPanel3_PAV.Name = "labelHelpPanel3_PAV";
            labelHelpPanel3_PAV.Size = new Size(186, 80);
            labelHelpPanel3_PAV.TabIndex = 0;
            labelHelpPanel3_PAV.Text = "Поле, в котором \r\nпоказывается статистика \r\nжанров книг, \r\nнаходящихся в архиве.";
            // 
            // panelMadeCool4_PAV
            // 
            panelMadeCool4_PAV.BackColor = Color.BlanchedAlmond;
            panelMadeCool4_PAV.Controls.Add(labelHelpPanel4_PAV);
            panelMadeCool4_PAV.Location = new Point(405, 57);
            panelMadeCool4_PAV.Name = "panelMadeCool4_PAV";
            panelMadeCool4_PAV.Size = new Size(153, 313);
            panelMadeCool4_PAV.TabIndex = 4;
            // 
            // labelHelpPanel4_PAV
            // 
            labelHelpPanel4_PAV.AutoSize = true;
            labelHelpPanel4_PAV.Location = new Point(11, 77);
            labelHelpPanel4_PAV.Name = "labelHelpPanel4_PAV";
            labelHelpPanel4_PAV.Size = new Size(133, 80);
            labelHelpPanel4_PAV.TabIndex = 0;
            labelHelpPanel4_PAV.Text = "Поле, с помощью\r\n котрого можно\r\n удалить книгу из \r\nархива.";
            // 
            // FormHelp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelMadeCool4_PAV);
            Controls.Add(panelMadeCool3_PAV);
            Controls.Add(panelMadeCool2_PAV);
            Controls.Add(panelMadeCool1_PAV);
            Controls.Add(buttonSayOk_PAV);
            Name = "FormHelp";
            Text = "Помощь";
            panelMadeCool1_PAV.ResumeLayout(false);
            panelMadeCool1_PAV.PerformLayout();
            panelMadeCool2_PAV.ResumeLayout(false);
            panelMadeCool2_PAV.PerformLayout();
            panelMadeCool3_PAV.ResumeLayout(false);
            panelMadeCool3_PAV.PerformLayout();
            panelMadeCool4_PAV.ResumeLayout(false);
            panelMadeCool4_PAV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonSayOk_PAV;
        private Panel panelMadeCool1_PAV;
        private Panel panelMadeCool2_PAV;
        private Panel panelMadeCool3_PAV;
        private Label labelHelpPanel1_PAV;
        private Label labelHelpPanel2_PAV;
        private Label labelHelpPanel3_PAV;
        private Panel panelMadeCool4_PAV;
        private Label labelHelpPanel4_PAV;
    }
}