namespace Project.V4
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            buttonInPutBooks_PAV = new Button();
            saveFileDialogBooks_PAV = new SaveFileDialog();
            toolTipBooks_PAV = new ToolTip(components);
            buttonLoadBook_PAV = new Button();
            buttonSaveBoook_PAV = new Button();
            buttonShawDiagram_PAV = new Button();
            textBoxNamePubl_PAV = new TextBox();
            textBoxNameGenre_PAV = new TextBox();
            textBoxNameData_PAV = new TextBox();
            textBoxNameWritter_PAV = new TextBox();
            textBoxNameBook_PAV = new TextBox();
            buttonShowInfoFile_PAV = new Button();
            buttonShowBooksFile_PAV = new Button();
            buttonHelpMe_PAV = new Button();
            buttonDelBook_PAV = new Button();
            textBoxDelPubl_PAV = new TextBox();
            textBoxDelGerne_PAV = new TextBox();
            textBoxDelData_PAV = new TextBox();
            textBoxDelWritter_PAV = new TextBox();
            textBoxDelName_PAV = new TextBox();
            buttonPressToDel_PAV = new Button();
            buttonSaveAArchive_PAV = new Button();
            openFileDialogBooks_PAV = new OpenFileDialog();
            textBoxLookBooks_PAV = new TextBox();
            panelShowBooks_PAV = new Panel();
            panelSaveBook_PAV = new Panel();
            labelNamePubl_PAV = new Label();
            labelNameGenre_PAV = new Label();
            labelNameData_PAV = new Label();
            labelNameWritter_PAV = new Label();
            labelNameBook_PAV = new Label();
            chartShowGernes_PAV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelShowStatistic_PAV = new Panel();
            panelDelBook_PAV = new Panel();
            labelDelName_PAV = new Label();
            labelDelWritter_PAV = new Label();
            labelDelPubl_PAV = new Label();
            labelDelData_PAV = new Label();
            labelDelGerne_PAV = new Label();
            panelShowBooks_PAV.SuspendLayout();
            panelSaveBook_PAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartShowGernes_PAV).BeginInit();
            panelShowStatistic_PAV.SuspendLayout();
            panelDelBook_PAV.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 6);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // buttonInPutBooks_PAV
            // 
            buttonInPutBooks_PAV.BackColor = Color.FromArgb(192, 192, 255);
            buttonInPutBooks_PAV.Location = new Point(19, 3);
            buttonInPutBooks_PAV.Name = "buttonInPutBooks_PAV";
            buttonInPutBooks_PAV.Size = new Size(193, 44);
            buttonInPutBooks_PAV.TabIndex = 1;
            buttonInPutBooks_PAV.Text = "Вывести книги в архиве";
            toolTipBooks_PAV.SetToolTip(buttonInPutBooks_PAV, "Покажет все имеющиеся книги в архиве");
            buttonInPutBooks_PAV.UseVisualStyleBackColor = false;
            buttonInPutBooks_PAV.Click += buttonInPutBooks_PAV_Click;
            // 
            // buttonLoadBook_PAV
            // 
            buttonLoadBook_PAV.BackColor = Color.FromArgb(255, 192, 192);
            buttonLoadBook_PAV.Location = new Point(14, 4);
            buttonLoadBook_PAV.Name = "buttonLoadBook_PAV";
            buttonLoadBook_PAV.Size = new Size(217, 41);
            buttonLoadBook_PAV.TabIndex = 3;
            buttonLoadBook_PAV.Text = "Загрузить новую книгу";
            toolTipBooks_PAV.SetToolTip(buttonLoadBook_PAV, "Добавить в архив новую книгу");
            buttonLoadBook_PAV.UseVisualStyleBackColor = false;
            buttonLoadBook_PAV.Click += buttonLoadBook_PAV_Click;
            // 
            // buttonSaveBoook_PAV
            // 
            buttonSaveBoook_PAV.BackColor = Color.FromArgb(255, 128, 128);
            buttonSaveBoook_PAV.Location = new Point(35, 324);
            buttonSaveBoook_PAV.Name = "buttonSaveBoook_PAV";
            buttonSaveBoook_PAV.Size = new Size(170, 30);
            buttonSaveBoook_PAV.TabIndex = 4;
            buttonSaveBoook_PAV.Text = "Сохранить";
            toolTipBooks_PAV.SetToolTip(buttonSaveBoook_PAV, "Сохранить новую книгу в архиве");
            buttonSaveBoook_PAV.UseVisualStyleBackColor = false;
            buttonSaveBoook_PAV.Click += buttonSaveBoook_PAV_Click;
            // 
            // buttonShawDiagram_PAV
            // 
            buttonShawDiagram_PAV.BackColor = Color.FromArgb(128, 255, 255);
            buttonShawDiagram_PAV.Location = new Point(88, 6);
            buttonShawDiagram_PAV.Name = "buttonShawDiagram_PAV";
            buttonShawDiagram_PAV.Size = new Size(181, 42);
            buttonShawDiagram_PAV.TabIndex = 8;
            buttonShawDiagram_PAV.Text = "Диаграмма";
            toolTipBooks_PAV.SetToolTip(buttonShawDiagram_PAV, "Показать статитику жанров книг в архиве");
            buttonShawDiagram_PAV.UseVisualStyleBackColor = false;
            buttonShawDiagram_PAV.Click += buttonShawDiagram_PAV_Click;
            // 
            // textBoxNamePubl_PAV
            // 
            textBoxNamePubl_PAV.Location = new Point(12, 286);
            textBoxNamePubl_PAV.Name = "textBoxNamePubl_PAV";
            textBoxNamePubl_PAV.Size = new Size(219, 27);
            textBoxNamePubl_PAV.TabIndex = 14;
            toolTipBooks_PAV.SetToolTip(textBoxNamePubl_PAV, "Введите актуальность издания");
            textBoxNamePubl_PAV.TextChanged += textBoxNamePubl_PAV_TextChanged;
            textBoxNamePubl_PAV.KeyPress += textBoxNamePubl_PAV_KeyPress;
            // 
            // textBoxNameGenre_PAV
            // 
            textBoxNameGenre_PAV.Location = new Point(14, 227);
            textBoxNameGenre_PAV.Name = "textBoxNameGenre_PAV";
            textBoxNameGenre_PAV.Size = new Size(217, 27);
            textBoxNameGenre_PAV.TabIndex = 13;
            toolTipBooks_PAV.SetToolTip(textBoxNameGenre_PAV, "Введите жанр книги");
            textBoxNameGenre_PAV.TextChanged += textBoxNameGenre_PAV_TextChanged;
            textBoxNameGenre_PAV.KeyPress += textBoxNameGenre_PAV_KeyPress;
            // 
            // textBoxNameData_PAV
            // 
            textBoxNameData_PAV.Location = new Point(13, 174);
            textBoxNameData_PAV.Name = "textBoxNameData_PAV";
            textBoxNameData_PAV.Size = new Size(218, 27);
            textBoxNameData_PAV.TabIndex = 12;
            toolTipBooks_PAV.SetToolTip(textBoxNameData_PAV, "Введите дату издания книги ДД.ММ.ГГГГ");
            textBoxNameData_PAV.TextChanged += textBoxNameData_PAV_TextChanged;
            textBoxNameData_PAV.KeyPress += textBoxNameData_PAV_KeyPress;
            // 
            // textBoxNameWritter_PAV
            // 
            textBoxNameWritter_PAV.Location = new Point(12, 122);
            textBoxNameWritter_PAV.Name = "textBoxNameWritter_PAV";
            textBoxNameWritter_PAV.Size = new Size(219, 27);
            textBoxNameWritter_PAV.TabIndex = 11;
            toolTipBooks_PAV.SetToolTip(textBoxNameWritter_PAV, "Введите автора книги");
            textBoxNameWritter_PAV.TextChanged += textBoxNameWritter_PAV_TextChanged;
            textBoxNameWritter_PAV.KeyPress += textBoxNameWritter_PAV_KeyPress;
            // 
            // textBoxNameBook_PAV
            // 
            textBoxNameBook_PAV.Location = new Point(13, 71);
            textBoxNameBook_PAV.Name = "textBoxNameBook_PAV";
            textBoxNameBook_PAV.Size = new Size(218, 27);
            textBoxNameBook_PAV.TabIndex = 10;
            toolTipBooks_PAV.SetToolTip(textBoxNameBook_PAV, "Введите название книг");
            textBoxNameBook_PAV.TextChanged += textBoxNameBook_PAV_TextChanged;
            // 
            // buttonShowInfoFile_PAV
            // 
            buttonShowInfoFile_PAV.BackColor = SystemColors.ActiveCaption;
            buttonShowInfoFile_PAV.Location = new Point(1202, 392);
            buttonShowInfoFile_PAV.Name = "buttonShowInfoFile_PAV";
            buttonShowInfoFile_PAV.Size = new Size(53, 44);
            buttonShowInfoFile_PAV.TabIndex = 6;
            buttonShowInfoFile_PAV.Text = "!";
            toolTipBooks_PAV.SetToolTip(buttonShowInfoFile_PAV, "Информация об авторе");
            buttonShowInfoFile_PAV.UseVisualStyleBackColor = false;
            buttonShowInfoFile_PAV.Click += buttonShowInfoFile_PAV_Click;
            // 
            // buttonShowBooksFile_PAV
            // 
            buttonShowBooksFile_PAV.BackColor = Color.PaleTurquoise;
            buttonShowBooksFile_PAV.Location = new Point(75, 394);
            buttonShowBooksFile_PAV.Name = "buttonShowBooksFile_PAV";
            buttonShowBooksFile_PAV.Size = new Size(214, 45);
            buttonShowBooksFile_PAV.TabIndex = 9;
            buttonShowBooksFile_PAV.Text = "Показать файл с книгами";
            toolTipBooks_PAV.SetToolTip(buttonShowBooksFile_PAV, "Показать исходный файл с книгами в csv");
            buttonShowBooksFile_PAV.UseVisualStyleBackColor = false;
            buttonShowBooksFile_PAV.Click += buttonShowBooksFile_PAV_Click;
            // 
            // buttonHelpMe_PAV
            // 
            buttonHelpMe_PAV.BackColor = Color.DarkSlateGray;
            buttonHelpMe_PAV.ForeColor = SystemColors.ButtonHighlight;
            buttonHelpMe_PAV.Location = new Point(12, 394);
            buttonHelpMe_PAV.Name = "buttonHelpMe_PAV";
            buttonHelpMe_PAV.Size = new Size(54, 44);
            buttonHelpMe_PAV.TabIndex = 10;
            buttonHelpMe_PAV.Text = "?";
            toolTipBooks_PAV.SetToolTip(buttonHelpMe_PAV, "Инструкция как пользоваться программой");
            buttonHelpMe_PAV.UseVisualStyleBackColor = false;
            buttonHelpMe_PAV.Click += buttonHelpMe_PAV_Click;
            // 
            // buttonDelBook_PAV
            // 
            buttonDelBook_PAV.BackColor = Color.PeachPuff;
            buttonDelBook_PAV.Location = new Point(33, 6);
            buttonDelBook_PAV.Name = "buttonDelBook_PAV";
            buttonDelBook_PAV.Size = new Size(172, 39);
            buttonDelBook_PAV.TabIndex = 0;
            buttonDelBook_PAV.Text = "Удалить книгу ";
            toolTipBooks_PAV.SetToolTip(buttonDelBook_PAV, "Удалить книгу из архива");
            buttonDelBook_PAV.UseVisualStyleBackColor = false;
            buttonDelBook_PAV.Click += buttonDelBook_PAV_Click;
            // 
            // textBoxDelPubl_PAV
            // 
            textBoxDelPubl_PAV.Location = new Point(14, 287);
            textBoxDelPubl_PAV.Name = "textBoxDelPubl_PAV";
            textBoxDelPubl_PAV.Size = new Size(219, 27);
            textBoxDelPubl_PAV.TabIndex = 25;
            toolTipBooks_PAV.SetToolTip(textBoxDelPubl_PAV, "Введите актуальность издания");
            textBoxDelPubl_PAV.TextChanged += textBoxDelPubl_PAV_TextChanged;
            textBoxDelPubl_PAV.KeyPress += textBoxDelPubl_PAV_KeyPress;
            // 
            // textBoxDelGerne_PAV
            // 
            textBoxDelGerne_PAV.Location = new Point(16, 228);
            textBoxDelGerne_PAV.Name = "textBoxDelGerne_PAV";
            textBoxDelGerne_PAV.Size = new Size(217, 27);
            textBoxDelGerne_PAV.TabIndex = 24;
            toolTipBooks_PAV.SetToolTip(textBoxDelGerne_PAV, "Введите жанр книги");
            textBoxDelGerne_PAV.TextChanged += textBoxDelGerne_PAV_TextChanged;
            textBoxDelGerne_PAV.KeyPress += textBoxDelGerne_PAV_KeyPress;
            // 
            // textBoxDelData_PAV
            // 
            textBoxDelData_PAV.Location = new Point(15, 175);
            textBoxDelData_PAV.Name = "textBoxDelData_PAV";
            textBoxDelData_PAV.Size = new Size(218, 27);
            textBoxDelData_PAV.TabIndex = 23;
            toolTipBooks_PAV.SetToolTip(textBoxDelData_PAV, "Введите дату издания книги ДД.ММ.ГГГГ");
            textBoxDelData_PAV.TextChanged += textBoxDelData_PAV_TextChanged;
            textBoxDelData_PAV.KeyPress += textBoxDelData_PAV_KeyPress;
            // 
            // textBoxDelWritter_PAV
            // 
            textBoxDelWritter_PAV.Location = new Point(14, 123);
            textBoxDelWritter_PAV.Name = "textBoxDelWritter_PAV";
            textBoxDelWritter_PAV.Size = new Size(219, 27);
            textBoxDelWritter_PAV.TabIndex = 22;
            toolTipBooks_PAV.SetToolTip(textBoxDelWritter_PAV, "Введите автора книги");
            textBoxDelWritter_PAV.TextChanged += textBoxDelWritter_PAV_TextChanged;
            textBoxDelWritter_PAV.KeyPress += textBoxDelWritter_PAV_KeyPress;
            // 
            // textBoxDelName_PAV
            // 
            textBoxDelName_PAV.Location = new Point(15, 72);
            textBoxDelName_PAV.Name = "textBoxDelName_PAV";
            textBoxDelName_PAV.Size = new Size(218, 27);
            textBoxDelName_PAV.TabIndex = 21;
            toolTipBooks_PAV.SetToolTip(textBoxDelName_PAV, "Введите название книг");
            textBoxDelName_PAV.TextChanged += textBoxDelName_PAV_TextChanged;
            // 
            // buttonPressToDel_PAV
            // 
            buttonPressToDel_PAV.BackColor = Color.FromArgb(255, 192, 128);
            buttonPressToDel_PAV.Location = new Point(37, 325);
            buttonPressToDel_PAV.Name = "buttonPressToDel_PAV";
            buttonPressToDel_PAV.Size = new Size(170, 30);
            buttonPressToDel_PAV.TabIndex = 15;
            buttonPressToDel_PAV.Text = "Удалить";
            toolTipBooks_PAV.SetToolTip(buttonPressToDel_PAV, "Удалить книгу из архива");
            buttonPressToDel_PAV.UseVisualStyleBackColor = false;
            buttonPressToDel_PAV.Click += buttonPressToDel_PAV_Click;
            // 
            // buttonSaveAArchive_PAV
            // 
            buttonSaveAArchive_PAV.BackColor = Color.Thistle;
            buttonSaveAArchive_PAV.Location = new Point(218, 6);
            buttonSaveAArchive_PAV.Name = "buttonSaveAArchive_PAV";
            buttonSaveAArchive_PAV.Size = new Size(145, 42);
            buttonSaveAArchive_PAV.TabIndex = 3;
            buttonSaveAArchive_PAV.Text = "Сохранить";
            toolTipBooks_PAV.SetToolTip(buttonSaveAArchive_PAV, "Сохранить полученный список в архив");
            buttonSaveAArchive_PAV.UseVisualStyleBackColor = false;
            buttonSaveAArchive_PAV.Click += buttonSaveAArchive_PAV_Click;
            // 
            // openFileDialogBooks_PAV
            // 
            openFileDialogBooks_PAV.FileName = "openFileDialog1";
            // 
            // textBoxLookBooks_PAV
            // 
            textBoxLookBooks_PAV.Location = new Point(19, 53);
            textBoxLookBooks_PAV.Multiline = true;
            textBoxLookBooks_PAV.Name = "textBoxLookBooks_PAV";
            textBoxLookBooks_PAV.Size = new Size(348, 301);
            textBoxLookBooks_PAV.TabIndex = 2;
            // 
            // panelShowBooks_PAV
            // 
            panelShowBooks_PAV.BackColor = Color.Lavender;
            panelShowBooks_PAV.Controls.Add(buttonSaveAArchive_PAV);
            panelShowBooks_PAV.Controls.Add(textBoxLookBooks_PAV);
            panelShowBooks_PAV.Controls.Add(buttonInPutBooks_PAV);
            panelShowBooks_PAV.Controls.Add(label1);
            panelShowBooks_PAV.Location = new Point(11, 10);
            panelShowBooks_PAV.Name = "panelShowBooks_PAV";
            panelShowBooks_PAV.Size = new Size(382, 376);
            panelShowBooks_PAV.TabIndex = 4;
            // 
            // panelSaveBook_PAV
            // 
            panelSaveBook_PAV.BackColor = Color.LavenderBlush;
            panelSaveBook_PAV.Controls.Add(textBoxNamePubl_PAV);
            panelSaveBook_PAV.Controls.Add(textBoxNameGenre_PAV);
            panelSaveBook_PAV.Controls.Add(textBoxNameData_PAV);
            panelSaveBook_PAV.Controls.Add(textBoxNameWritter_PAV);
            panelSaveBook_PAV.Controls.Add(textBoxNameBook_PAV);
            panelSaveBook_PAV.Controls.Add(labelNamePubl_PAV);
            panelSaveBook_PAV.Controls.Add(labelNameGenre_PAV);
            panelSaveBook_PAV.Controls.Add(labelNameData_PAV);
            panelSaveBook_PAV.Controls.Add(labelNameWritter_PAV);
            panelSaveBook_PAV.Controls.Add(labelNameBook_PAV);
            panelSaveBook_PAV.Controls.Add(buttonSaveBoook_PAV);
            panelSaveBook_PAV.Controls.Add(buttonLoadBook_PAV);
            panelSaveBook_PAV.Location = new Point(399, 10);
            panelSaveBook_PAV.Name = "panelSaveBook_PAV";
            panelSaveBook_PAV.Size = new Size(246, 376);
            panelSaveBook_PAV.TabIndex = 5;
            // 
            // labelNamePubl_PAV
            // 
            labelNamePubl_PAV.AutoSize = true;
            labelNamePubl_PAV.Location = new Point(13, 257);
            labelNamePubl_PAV.Name = "labelNamePubl_PAV";
            labelNamePubl_PAV.Size = new Size(172, 20);
            labelNamePubl_PAV.TabIndex = 9;
            labelNamePubl_PAV.Text = "Новое/старое издание:";
            // 
            // labelNameGenre_PAV
            // 
            labelNameGenre_PAV.AutoSize = true;
            labelNameGenre_PAV.Location = new Point(12, 204);
            labelNameGenre_PAV.Name = "labelNameGenre_PAV";
            labelNameGenre_PAV.Size = new Size(51, 20);
            labelNameGenre_PAV.TabIndex = 8;
            labelNameGenre_PAV.Text = "Жанр:";
            // 
            // labelNameData_PAV
            // 
            labelNameData_PAV.AutoSize = true;
            labelNameData_PAV.Location = new Point(12, 151);
            labelNameData_PAV.Name = "labelNameData_PAV";
            labelNameData_PAV.Size = new Size(106, 20);
            labelNameData_PAV.TabIndex = 7;
            labelNameData_PAV.Text = "Дата издания:";
            // 
            // labelNameWritter_PAV
            // 
            labelNameWritter_PAV.AutoSize = true;
            labelNameWritter_PAV.Location = new Point(14, 99);
            labelNameWritter_PAV.Name = "labelNameWritter_PAV";
            labelNameWritter_PAV.Size = new Size(54, 20);
            labelNameWritter_PAV.TabIndex = 6;
            labelNameWritter_PAV.Text = "Автор:";
            // 
            // labelNameBook_PAV
            // 
            labelNameBook_PAV.AutoSize = true;
            labelNameBook_PAV.Location = new Point(12, 48);
            labelNameBook_PAV.Name = "labelNameBook_PAV";
            labelNameBook_PAV.Size = new Size(80, 20);
            labelNameBook_PAV.TabIndex = 5;
            labelNameBook_PAV.Text = "Название:";
            // 
            // chartShowGernes_PAV
            // 
            chartArea1.Name = "ChartArea1";
            chartShowGernes_PAV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartShowGernes_PAV.Legends.Add(legend1);
            chartShowGernes_PAV.Location = new Point(11, 71);
            chartShowGernes_PAV.Name = "chartShowGernes_PAV";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = " ";
            chartShowGernes_PAV.Series.Add(series1);
            chartShowGernes_PAV.Size = new Size(330, 267);
            chartShowGernes_PAV.TabIndex = 7;
            chartShowGernes_PAV.Text = "chartShowGernes_PAV";
            // 
            // panelShowStatistic_PAV
            // 
            panelShowStatistic_PAV.BackColor = Color.LightCyan;
            panelShowStatistic_PAV.Controls.Add(buttonShawDiagram_PAV);
            panelShowStatistic_PAV.Controls.Add(chartShowGernes_PAV);
            panelShowStatistic_PAV.Location = new Point(903, 10);
            panelShowStatistic_PAV.Name = "panelShowStatistic_PAV";
            panelShowStatistic_PAV.Size = new Size(352, 376);
            panelShowStatistic_PAV.TabIndex = 8;
            // 
            // panelDelBook_PAV
            // 
            panelDelBook_PAV.BackColor = Color.Linen;
            panelDelBook_PAV.Controls.Add(textBoxDelPubl_PAV);
            panelDelBook_PAV.Controls.Add(textBoxDelGerne_PAV);
            panelDelBook_PAV.Controls.Add(buttonDelBook_PAV);
            panelDelBook_PAV.Controls.Add(textBoxDelData_PAV);
            panelDelBook_PAV.Controls.Add(buttonPressToDel_PAV);
            panelDelBook_PAV.Controls.Add(textBoxDelWritter_PAV);
            panelDelBook_PAV.Controls.Add(labelDelName_PAV);
            panelDelBook_PAV.Controls.Add(textBoxDelName_PAV);
            panelDelBook_PAV.Controls.Add(labelDelWritter_PAV);
            panelDelBook_PAV.Controls.Add(labelDelPubl_PAV);
            panelDelBook_PAV.Controls.Add(labelDelData_PAV);
            panelDelBook_PAV.Controls.Add(labelDelGerne_PAV);
            panelDelBook_PAV.Location = new Point(652, 10);
            panelDelBook_PAV.Name = "panelDelBook_PAV";
            panelDelBook_PAV.Size = new Size(243, 376);
            panelDelBook_PAV.TabIndex = 11;
            // 
            // labelDelName_PAV
            // 
            labelDelName_PAV.AutoSize = true;
            labelDelName_PAV.Location = new Point(14, 49);
            labelDelName_PAV.Name = "labelDelName_PAV";
            labelDelName_PAV.Size = new Size(80, 20);
            labelDelName_PAV.TabIndex = 16;
            labelDelName_PAV.Text = "Название:";
            // 
            // labelDelWritter_PAV
            // 
            labelDelWritter_PAV.AutoSize = true;
            labelDelWritter_PAV.Location = new Point(16, 100);
            labelDelWritter_PAV.Name = "labelDelWritter_PAV";
            labelDelWritter_PAV.Size = new Size(54, 20);
            labelDelWritter_PAV.TabIndex = 17;
            labelDelWritter_PAV.Text = "Автор:";
            // 
            // labelDelPubl_PAV
            // 
            labelDelPubl_PAV.AutoSize = true;
            labelDelPubl_PAV.Location = new Point(15, 258);
            labelDelPubl_PAV.Name = "labelDelPubl_PAV";
            labelDelPubl_PAV.Size = new Size(172, 20);
            labelDelPubl_PAV.TabIndex = 20;
            labelDelPubl_PAV.Text = "Новое/старое издание:";
            // 
            // labelDelData_PAV
            // 
            labelDelData_PAV.AutoSize = true;
            labelDelData_PAV.Location = new Point(14, 152);
            labelDelData_PAV.Name = "labelDelData_PAV";
            labelDelData_PAV.Size = new Size(106, 20);
            labelDelData_PAV.TabIndex = 18;
            labelDelData_PAV.Text = "Дата издания:";
            // 
            // labelDelGerne_PAV
            // 
            labelDelGerne_PAV.AutoSize = true;
            labelDelGerne_PAV.Location = new Point(14, 205);
            labelDelGerne_PAV.Name = "labelDelGerne_PAV";
            labelDelGerne_PAV.Size = new Size(51, 20);
            labelDelGerne_PAV.TabIndex = 19;
            labelDelGerne_PAV.Text = "Жанр:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1272, 450);
            Controls.Add(panelDelBook_PAV);
            Controls.Add(buttonHelpMe_PAV);
            Controls.Add(buttonShowBooksFile_PAV);
            Controls.Add(panelShowStatistic_PAV);
            Controls.Add(buttonShowInfoFile_PAV);
            Controls.Add(panelSaveBook_PAV);
            Controls.Add(panelShowBooks_PAV);
            Name = "FormMain";
            Text = "Библиотека";
            panelShowBooks_PAV.ResumeLayout(false);
            panelShowBooks_PAV.PerformLayout();
            panelSaveBook_PAV.ResumeLayout(false);
            panelSaveBook_PAV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartShowGernes_PAV).EndInit();
            panelShowStatistic_PAV.ResumeLayout(false);
            panelDelBook_PAV.ResumeLayout(false);
            panelDelBook_PAV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button buttonInPutBooks_PAV;
        private SaveFileDialog saveFileDialogBooks_PAV;
        private ToolTip toolTipBooks_PAV;
        private OpenFileDialog openFileDialogBooks_PAV;
        private TextBox textBoxLookBooks_PAV;
        private Button buttonLoadBook_PAV;
        private Panel panelShowBooks_PAV;
        private Panel panelSaveBook_PAV;
        private Button buttonShowInfoFile_PAV;
        private Button buttonSaveBoook_PAV;
        private Label labelNameWritter_PAV;
        private Label labelNameBook_PAV;
        private TextBox textBoxNameBook_PAV;
        private Label labelNamePubl_PAV;
        private Label labelNameGenre_PAV;
        private Label labelNameData_PAV;
        private TextBox textBoxNameWritter_PAV;
        private TextBox textBoxNamePubl_PAV;
        private TextBox textBoxNameGenre_PAV;
        private TextBox textBoxNameData_PAV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartShowGernes_PAV;
        private Panel panelShowStatistic_PAV;
        private Button buttonShawDiagram_PAV;
        private Button buttonShowBooksFile_PAV;
        private Button buttonHelpMe_PAV;
        private Panel panelDelBook_PAV;
        private Button buttonDelBook_PAV;
        private TextBox textBoxDelPubl_PAV;
        private TextBox textBoxDelGerne_PAV;
        private TextBox textBoxDelData_PAV;
        private Button buttonPressToDel_PAV;
        private TextBox textBoxDelWritter_PAV;
        private Label labelDelName_PAV;
        private TextBox textBoxDelName_PAV;
        private Label labelDelWritter_PAV;
        private Label labelDelPubl_PAV;
        private Label labelDelData_PAV;
        private Label labelDelGerne_PAV;
        private Button buttonSaveAArchive_PAV;
    }
}
