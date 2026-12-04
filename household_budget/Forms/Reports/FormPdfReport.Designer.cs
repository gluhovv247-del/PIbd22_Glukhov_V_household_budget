namespace household_budget.Forms.Reports
{
    partial class FormPdfReport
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
            dateTimePicker = new DateTimePicker();
            buttonBuild = new Button();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            labelSelectFile = new Label();
            labelData = new Label();
            SuspendLayout();
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(275, 145);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(250, 27);
            dateTimePicker.TabIndex = 0;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(231, 254);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(163, 29);
            buttonBuild.TabIndex = 1;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonCreate_Click;
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(275, 79);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.Size = new Size(213, 27);
            textBoxFilePath.TabIndex = 2;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(494, 78);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(31, 29);
            buttonSelectFile.TabIndex = 3;
            buttonSelectFile.Text = "...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += ButtonSelectFileName_Click;
            // 
            // labelSelectFile
            // 
            labelSelectFile.AutoSize = true;
            labelSelectFile.Location = new Point(116, 82);
            labelSelectFile.Name = "labelSelectFile";
            labelSelectFile.Size = new Size(98, 20);
            labelSelectFile.TabIndex = 4;
            labelSelectFile.Text = "Путь к файлу";
            // 
            // labelData
            // 
            labelData.AutoSize = true;
            labelData.Location = new Point(136, 145);
            labelData.Name = "labelData";
            labelData.Size = new Size(41, 20);
            labelData.TabIndex = 5;
            labelData.Text = "Дата";
            // 
            // FormPdfReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 386);
            Controls.Add(labelData);
            Controls.Add(labelSelectFile);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(buttonBuild);
            Controls.Add(dateTimePicker);
            Name = "FormPdfReport";
            Text = "FormPdfReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker;
        private Button buttonBuild;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Label labelSelectFile;
        private Label labelData;
    }
}