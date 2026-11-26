namespace Project.V4
{
    partial class FormInfo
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
            labelNameSprint_PAV = new Label();
            buttonCloseForm_PAV = new Button();
            labelMyName_PAV = new Label();
            panelMadeCool_PAV = new Panel();
            panelMadeCool2_PAV = new Panel();
            panelMadeCool_PAV.SuspendLayout();
            panelMadeCool2_PAV.SuspendLayout();
            SuspendLayout();
            // 
            // labelNameSprint_PAV
            // 
            labelNameSprint_PAV.AutoSize = true;
            labelNameSprint_PAV.Location = new Point(13, 6);
            labelNameSprint_PAV.Name = "labelNameSprint_PAV";
            labelNameSprint_PAV.Size = new Size(77, 20);
            labelNameSprint_PAV.TabIndex = 0;
            labelNameSprint_PAV.Text = "Sprint7 V4";
            // 
            // buttonCloseForm_PAV
            // 
            buttonCloseForm_PAV.BackColor = Color.FromArgb(255, 128, 128);
            buttonCloseForm_PAV.Location = new Point(439, 171);
            buttonCloseForm_PAV.Name = "buttonCloseForm_PAV";
            buttonCloseForm_PAV.Size = new Size(111, 43);
            buttonCloseForm_PAV.TabIndex = 1;
            buttonCloseForm_PAV.Text = "Ok";
            buttonCloseForm_PAV.UseVisualStyleBackColor = false;
            buttonCloseForm_PAV.Click += buttonCloseForm_PAV_Click;
            // 
            // labelMyName_PAV
            // 
            labelMyName_PAV.AutoSize = true;
            labelMyName_PAV.Font = new Font("Segoe UI", 10F);
            labelMyName_PAV.Location = new Point(9, 16);
            labelMyName_PAV.Name = "labelMyName_PAV";
            labelMyName_PAV.Size = new Size(445, 23);
            labelMyName_PAV.TabIndex = 2;
            labelMyName_PAV.Text = "Выполнила Полякова Арина Вячеславовна ИИПб-26-1";
            // 
            // panelMadeCool_PAV
            // 
            panelMadeCool_PAV.BackColor = SystemColors.GradientInactiveCaption;
            panelMadeCool_PAV.Controls.Add(labelMyName_PAV);
            panelMadeCool_PAV.Controls.Add(buttonCloseForm_PAV);
            panelMadeCool_PAV.Location = new Point(12, 42);
            panelMadeCool_PAV.Name = "panelMadeCool_PAV";
            panelMadeCool_PAV.Size = new Size(565, 229);
            panelMadeCool_PAV.TabIndex = 3;
            // 
            // panelMadeCool2_PAV
            // 
            panelMadeCool2_PAV.BackColor = SystemColors.GradientInactiveCaption;
            panelMadeCool2_PAV.Controls.Add(labelNameSprint_PAV);
            panelMadeCool2_PAV.Location = new Point(12, 7);
            panelMadeCool2_PAV.Name = "panelMadeCool2_PAV";
            panelMadeCool2_PAV.Size = new Size(106, 34);
            panelMadeCool2_PAV.TabIndex = 4;
            // 
            // FormInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(585, 277);
            Controls.Add(panelMadeCool2_PAV);
            Controls.Add(panelMadeCool_PAV);
            Name = "FormInfo";
            Text = "Aвтор";
            panelMadeCool_PAV.ResumeLayout(false);
            panelMadeCool_PAV.PerformLayout();
            panelMadeCool2_PAV.ResumeLayout(false);
            panelMadeCool2_PAV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelNameSprint_PAV;
        private Button buttonCloseForm_PAV;
        private Label labelMyName_PAV;
        private Panel panelMadeCool_PAV;
        private Panel panelMadeCool2_PAV;
    }
}