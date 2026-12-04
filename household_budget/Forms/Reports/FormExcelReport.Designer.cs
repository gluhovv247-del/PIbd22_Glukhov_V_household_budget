namespace household_budget.Forms.Reports
{
    partial class FormExcelReport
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
            dateTimePickerEndDate = new DateTimePicker();
            dateTimePickerStartDate = new DateTimePicker();
            comboBoxFamilyMember = new ComboBox();
            saveFileDialog1 = new SaveFileDialog();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            labelFilePath = new Label();
            labelFamilyMember = new Label();
            labelStartDate = new Label();
            labelEndDate = new Label();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // dateTimePickerEndDate
            // 
            dateTimePickerEndDate.Location = new Point(280, 242);
            dateTimePickerEndDate.Name = "dateTimePickerEndDate";
            dateTimePickerEndDate.Size = new Size(250, 27);
            dateTimePickerEndDate.TabIndex = 0;
            // 
            // dateTimePickerStartDate
            // 
            dateTimePickerStartDate.Location = new Point(280, 185);
            dateTimePickerStartDate.Name = "dateTimePickerStartDate";
            dateTimePickerStartDate.Size = new Size(250, 27);
            dateTimePickerStartDate.TabIndex = 1;
            // 
            // comboBoxFamilyMember
            // 
            comboBoxFamilyMember.FormattingEnabled = true;
            comboBoxFamilyMember.Location = new Point(280, 123);
            comboBoxFamilyMember.Name = "comboBoxFamilyMember";
            comboBoxFamilyMember.Size = new Size(250, 28);
            comboBoxFamilyMember.TabIndex = 2;
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(280, 66);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.Size = new Size(206, 27);
            textBoxFilePath.TabIndex = 3;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(492, 64);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(38, 29);
            buttonSelectFile.TabIndex = 4;
            buttonSelectFile.Text = "...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += ButtonSelectFilePath_Click;
            // 
            // labelFilePath
            // 
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(127, 64);
            labelFilePath.Name = "labelFilePath";
            labelFilePath.Size = new Size(109, 20);
            labelFilePath.TabIndex = 5;
            labelFilePath.Text = "Путь до файла";
            // 
            // labelFamilyMember
            // 
            labelFamilyMember.AutoSize = true;
            labelFamilyMember.Location = new Point(117, 123);
            labelFamilyMember.Name = "labelFamilyMember";
            labelFamilyMember.Size = new Size(119, 20);
            labelFamilyMember.TabIndex = 6;
            labelFamilyMember.Text = "Участник семьи";
            // 
            // labelStartDate
            // 
            labelStartDate.AutoSize = true;
            labelStartDate.Location = new Point(127, 185);
            labelStartDate.Name = "labelStartDate";
            labelStartDate.Size = new Size(94, 20);
            labelStartDate.TabIndex = 7;
            labelStartDate.Text = "Дата начала";
            // 
            // labelEndDate
            // 
            labelEndDate.AutoSize = true;
            labelEndDate.Location = new Point(134, 242);
            labelEndDate.Name = "labelEndDate";
            labelEndDate.Size = new Size(87, 20);
            labelEndDate.TabIndex = 8;
            labelEndDate.Text = "Дата конца";
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(225, 315);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(144, 29);
            buttonBuild.TabIndex = 9;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonMakeReport_Click;
            // 
            // FormExcelReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 386);
            Controls.Add(buttonBuild);
            Controls.Add(labelEndDate);
            Controls.Add(labelStartDate);
            Controls.Add(labelFamilyMember);
            Controls.Add(labelFilePath);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(comboBoxFamilyMember);
            Controls.Add(dateTimePickerStartDate);
            Controls.Add(dateTimePickerEndDate);
            Name = "FormExcelReport";
            Text = "FormExcelReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerEndDate;
        private DateTimePicker dateTimePickerStartDate;
        private ComboBox comboBoxFamilyMember;
        private SaveFileDialog saveFileDialog1;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Label labelFilePath;
        private Label labelFamilyMember;
        private Label labelStartDate;
        private Label labelEndDate;
        private Button buttonBuild;
    }
}