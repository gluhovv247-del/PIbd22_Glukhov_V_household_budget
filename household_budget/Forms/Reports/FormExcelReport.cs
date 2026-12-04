using household_budget.Reports;
using household_budget.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Unity;
using PdfSharp.License;

namespace household_budget.Forms.Reports
{
    public partial class FormExcelReport : Form
    {
        private readonly IUnityContainer _container;

        public FormExcelReport(IUnityContainer container, IFamilyMemberRepository
        familyMemberRepository)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
            comboBoxFamilyMember.DataSource = familyMemberRepository.ReadFamilyMembers();
            comboBoxFamilyMember.DisplayMember = "FirstName";
            comboBoxFamilyMember.ValueMember = "Id";
        }

        private void ButtonSelectFilePath_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "Excel Files | *.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            textBoxFilePath.Text = sfd.FileName;
        }
        private void ButtonMakeReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
                {
                    throw new Exception("Отсутствует имя файла для отчета");
                }
                if (comboBoxFamilyMember.SelectedIndex < 0)
                {
                    throw new Exception("Не выбран участник семьи");
                }
                if (dateTimePickerEndDate.Value <=
                dateTimePickerStartDate.Value)
                {
                    throw new Exception("Дата начала должна быть раньше даты окончания");
                }
                if
                (_container.Resolve<TableReport>().CreateTable(textBoxFilePath.Text,
                (int)comboBoxFamilyMember.SelectedValue!,
                dateTimePickerStartDate.Value, dateTimePickerEndDate.Value))
                {
                    MessageBox.Show("Документ сформирован",
                    "Формирование документа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании документа.Подробности в логах",
                    "Формирование документа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании очета",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
