namespace household_budget.Forms.Reports
{
    partial class FormDocReport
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
            buttonBuild = new Button();
            checkBoxFamily = new CheckBox();
            checkBoxFamilyMember = new CheckBox();
            checkBoxOperationCategory = new CheckBox();
            SuspendLayout();
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(381, 190);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(156, 29);
            buttonBuild.TabIndex = 0;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            // 
            // checkBoxFamily
            // 
            checkBoxFamily.AutoSize = true;
            checkBoxFamily.Location = new Point(114, 111);
            checkBoxFamily.Name = "checkBoxFamily";
            checkBoxFamily.Size = new Size(76, 24);
            checkBoxFamily.TabIndex = 1;
            checkBoxFamily.Text = "Семьи";
            checkBoxFamily.UseVisualStyleBackColor = true;
            // 
            // checkBoxFamilyMember
            // 
            checkBoxFamilyMember.AutoSize = true;
            checkBoxFamilyMember.Location = new Point(114, 195);
            checkBoxFamilyMember.Name = "checkBoxFamilyMember";
            checkBoxFamilyMember.Size = new Size(150, 24);
            checkBoxFamilyMember.TabIndex = 2;
            checkBoxFamilyMember.Text = "Участники семей";
            checkBoxFamilyMember.UseVisualStyleBackColor = true;
            // 
            // checkBoxOperationCategory
            // 
            checkBoxOperationCategory.AutoSize = true;
            checkBoxOperationCategory.Location = new Point(114, 275);
            checkBoxOperationCategory.Name = "checkBoxOperationCategory";
            checkBoxOperationCategory.Size = new Size(178, 24);
            checkBoxOperationCategory.TabIndex = 3;
            checkBoxOperationCategory.Text = "Категории операций";
            checkBoxOperationCategory.UseVisualStyleBackColor = true;
            // 
            // FormDocReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 386);
            Controls.Add(checkBoxOperationCategory);
            Controls.Add(checkBoxFamilyMember);
            Controls.Add(checkBoxFamily);
            Controls.Add(buttonBuild);
            Name = "FormDocReport";
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonBuild;
        private CheckBox checkBoxFamily;
        private CheckBox checkBoxFamilyMember;
        private CheckBox checkBoxOperationCategory;
    }
}