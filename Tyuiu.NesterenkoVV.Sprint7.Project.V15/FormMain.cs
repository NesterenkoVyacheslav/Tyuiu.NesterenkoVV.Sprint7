using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.NesterenkoVV.Sprint7.Project.V15.Lib;
namespace Tyuiu.NesterenkoVV.Sprint7.Project.V15
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogCon.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            openFileDialogEmp.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        DataService ds = new DataService();

        private string openFilePathCon;
        private string openFilePathEmp;

        private void FormMain_Load(object sender, EventArgs e)
        {

            textBoxSearchCon.Text = "";
            textBoxSearchEmp.Text = "";

            dataGridViewCon.Columns.Add("Номер договора", "Номер договора");
            dataGridViewCon.Columns.Add("Организация", "Организация");
            dataGridViewCon.Columns.Add("Дата начала", "Дата начала");
            dataGridViewCon.Columns.Add("Дата окончания", "Дата окончания");
            dataGridViewCon.Columns.Add("Сумма договора", "Сумма");
            dataGridViewCon.Columns.Add("Тип договора", "Тип договора");
            dataGridViewCon.Columns.Add("Примечание", "Примечание");


            dataGridViewEmp.Columns.Add("Номер", "Номер");
            dataGridViewEmp.Columns.Add("ФИО", "ФИО");
            dataGridViewEmp.Columns.Add("Адрес", "Адрес");
            dataGridViewEmp.Columns.Add("Телефон", "Телефон");
            dataGridViewEmp.Columns.Add("Должность", "Должность");
            dataGridViewEmp.Columns.Add("Оклад", "Оклад");
            dataGridViewEmp.Columns.Add("Начало работы", "Начало работы");
            dataGridViewEmp.Columns.Add("Окончание работы", "Окончание работы");
        }


        private void buttonAddFileEmp_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogEmp.ShowDialog();
                openFilePathEmp = openFileDialogEmp.FileName;

                string[,] rawData = ds.LoadFromFileData(openFilePathEmp);
                dataGridViewEmp.Rows.Clear();

                for (int i = 0; i < rawData.GetLength(0); i++)
                {
                    string[] row = new string[rawData.GetLength(1)];
                    for (int j = 0; j < row.Length; j++)
                    {
                        row[j] = rawData[i, j];
                    }
                    dataGridViewEmp.Rows.Add(row);
                }

                MessageBox.Show("Данные сотрудников успешно загружены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                buttonSaveFileEmp.Enabled = true;
                buttonAddRowEmp.Enabled = true;
                buttonDelRowEmp.Enabled = true;
                buttonEditRowEmp.Enabled = true;
            }
            catch
            {
                MessageBox.Show($"Ошибка при загрузке файла!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddFileCon_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogCon.ShowDialog();
                openFilePathCon = openFileDialogCon.FileName;

                string[,] rawData = ds.LoadFromFileData(openFilePathCon);
                dataGridViewCon.Rows.Clear();

                for (int i = 0; i < rawData.GetLength(0); i++)
                {
                    string[] row = new string[rawData.GetLength(1)];
                    for (int j = 0; j < row.Length; j++)
                    {
                        row[j] = rawData[i, j];
                    }
                    dataGridViewCon.Rows.Add(row);
                }

                MessageBox.Show("Данные договоров успешно загружены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                buttonSaveFileCon.Enabled = true;
                buttonAddRowCon.Enabled = true;
                buttonDelRowCon.Enabled = true;
                buttonEditRowCon.Enabled = true;
                buttonRefreshStatCon.Enabled = true;
                buttonSearchCon.Enabled = true;
            }
            catch
            {
                MessageBox.Show($"Ошибка при загрузке файла!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddRowCon_Click(object sender, EventArgs e)
        {
            FormEditContracts addForm = new FormEditContracts();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                string[] row = new string[]
                {
                    addForm.Number,
                    addForm.Org,
                    addForm.Start,
                    addForm.End,
                    addForm.Sum,
                    addForm.Type,
                    addForm.Other
                };

                dataGridViewCon.Rows.Add(row);
            }
        }

        private void buttonEditRowCon_Click(object sender, EventArgs e)
        {
            if (dataGridViewCon.ReadOnly)
            {
                dataGridViewCon.ReadOnly = false;
                MessageBox.Show("Режим редактирования включен, чтобы выключить нажмите кнопку повторно!.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridViewCon.ReadOnly = true;
                MessageBox.Show("Режим редактирования выключен.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDelRowCon_Click(object sender, EventArgs e)
        {
            dataGridViewCon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dataGridViewCon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.", "Строка не выбрана", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранные строки?", "Подтвердите удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<int> rowsToDelete = new List<int>();
                foreach (DataGridViewRow selectedRow in dataGridViewCon.SelectedRows)
                    rowsToDelete.Add(selectedRow.Index);

                for (int i = rowsToDelete.Count - 1; i >= 0; i--)
                {
                    dataGridViewCon.Rows.RemoveAt(rowsToDelete[i]);
                }

                dataGridViewCon.ClearSelection();
                MessageBox.Show("Строка успешно удалена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления строки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonDelRowEmp_Click(object sender, EventArgs e)
        {

        }

        private void buttonShearchCon_Click(object sender, EventArgs e)
        {
            {
                string searchText = textBoxSearchCon.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    dataGridViewCon.ClearSelection();
                    return;
                }

                bool found = false;
                dataGridViewCon.ClearSelection();

                foreach (DataGridViewRow row in dataGridViewCon.Rows)
                {
                    if (row.IsNewRow) continue;

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null &&
                            cell.Value.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            row.Selected = true;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    MessageBox.Show("Ничего не найдено.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void buttonRefreshStatCon_Click(object sender, EventArgs e)
        {
            // Очистка
            chartCon.Series.Clear();
            chartCon.ChartAreas.Clear();

            // У пирога НЕТ ChartArea → удаляем её полностью
            chartCon.ChartAreas.Clear(); // важно: пирог не использует ChartArea

            // Добавляем серию типа Pie
            chartCon.Series.Add("Договоры");
            chartCon.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

            // Добавляем данные: точка = доля пирога
            chartCon.Series[0].Points.AddXY("Договор 1", 100000);
            chartCon.Series[0].Points.AddXY("Договор 2", 150000);
            chartCon.Series[0].Points.AddXY("Договор 3", 200000);

            // Показывать значения на пироге (опционально)
            chartCon.Series[0].Label = "#PERCENT"; // или "#VAL" для суммы
        }
    }
}    

