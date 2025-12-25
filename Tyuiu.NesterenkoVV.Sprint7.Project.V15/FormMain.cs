using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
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

            // === Таблица договоров ===
            var col0 = new DataGridViewTextBoxColumn { Name = "Номер договора", HeaderText = "Номер договора", Width = 100 };
            var col1 = new DataGridViewTextBoxColumn { Name = "Организация", HeaderText = "Организация", Width = 180 };
            var col2 = new DataGridViewTextBoxColumn { Name = "Дата начала", HeaderText = "Дата начала", Width = 100 };
            var col3 = new DataGridViewTextBoxColumn { Name = "Дата окончания", HeaderText = "Дата окончания", Width = 100 };
            var col4 = new DataGridViewTextBoxColumn { Name = "Сумма договора", HeaderText = "Сумма", Width = 120 };
            var col5 = new DataGridViewTextBoxColumn { Name = "Тип договора", HeaderText = "Тип договора", Width = 130 };
            var col6 = new DataGridViewTextBoxColumn { Name = "Примечание", HeaderText = "Примечание", Width = 165 };

            dataGridViewCon.Columns.AddRange(col0, col1, col2, col3, col4, col5, col6);

            // === Таблица сотрудников ===
            var emp0 = new DataGridViewTextBoxColumn { Name = "Номер", HeaderText = "Номер", Width = 60 };
            var emp1 = new DataGridViewTextBoxColumn { Name = "ФИО", HeaderText = "ФИО", Width = 135 };
            var emp2 = new DataGridViewTextBoxColumn { Name = "Адрес", HeaderText = "Адрес", Width = 135 };
            var emp3 = new DataGridViewTextBoxColumn { Name = "Телефон", HeaderText = "Телефон", Width = 120 };
            var emp4 = new DataGridViewTextBoxColumn { Name = "Должность", HeaderText = "Должность", Width = 120 };
            var emp5 = new DataGridViewTextBoxColumn { Name = "Оклад", HeaderText = "Оклад", Width = 100 };
            var emp6 = new DataGridViewTextBoxColumn { Name = "Начало работы", HeaderText = "Начало работы", Width = 115 };
            var emp7 = new DataGridViewTextBoxColumn { Name = "Окончание работы", HeaderText = "Окончание работы", Width = 110 };

            dataGridViewEmp.Columns.AddRange(emp0, emp1, emp2, emp3, emp4, emp5, emp6, emp7);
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
                buttonRefreshStatEmp.Enabled = true;
                buttonSearchEmp.Enabled = true;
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
                dataGridViewCon.AllowUserToAddRows = false;

                MessageBox.Show(
                    "Режим редактирования включен. \nЧтобы выключить — нажмите кнопку повторно!",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                dataGridViewCon.ReadOnly = true;
                dataGridViewCon.AllowUserToAddRows = false;

                MessageBox.Show(
                    "Режим редактирования выключен.",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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
            if (dataGridViewEmp.SelectedRows.Count == 0)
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
                foreach (DataGridViewRow selectedRow in dataGridViewEmp.SelectedRows)
                    rowsToDelete.Add(selectedRow.Index);

                for (int i = rowsToDelete.Count - 1; i >= 0; i--)
                {
                    dataGridViewEmp.Rows.RemoveAt(rowsToDelete[i]);
                }

                dataGridViewEmp.ClearSelection();
                MessageBox.Show("Строка успешно удалена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления строки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            var sums = new List<double>();
            var labels = new List<string>();

            foreach (DataGridViewRow row in dataGridViewCon.Rows)
            {
                if (row.IsNewRow) continue;

                string orgName = row.Cells[1].Value?.ToString()?.Trim() ?? "Не указана";
                string sumText = row.Cells[4].Value?.ToString() ?? "";
                string cleanSum = sumText.Replace(" ", "").Replace(",", ".");

                if (double.TryParse(cleanSum, NumberStyles.Any, CultureInfo.InvariantCulture, out double sum))
                {
                    sums.Add(sum);
                    labels.Add(orgName);
                }
            }

            textBoxCountConOut.Text = sums.Count.ToString();
            if (sums.Count > 0)
            {
                double total = sums.Sum();
                textBoxSumOut.Text = total.ToString("N2");
                textBoxAvgSumOut.Text = (total / sums.Count).ToString("N2");
                textBoxMaxSumOut.Text = sums.Max().ToString("N2");
                textBoxMinSumOut.Text = sums.Min().ToString("N2");
            }
            else
            {
                textBoxSumOut.Text = "0";
                textBoxAvgSumOut.Text = "0";
                textBoxMaxSumOut.Text = "0";
                textBoxMinSumOut.Text = "0";
            }

            var plotModel = new PlotModel { Title = "Статистика по организациям" };

            plotModel.Legends.Add(new Legend
            {
                LegendPlacement = LegendPlacement.Outside,
                LegendPosition = LegendPosition.LeftBottom,
                LegendOrientation = LegendOrientation.Vertical
            });

            if (sums.Count > 0)
            {
                var pieSeries = new PieSeries
                {
                    StrokeThickness = 1,
                    InsideLabelPosition = double.NaN,
                    AngleSpan = 360,
                    StartAngle = 0
                };

                for (int i = 0; i < sums.Count; i++)
                {
                    pieSeries.Slices.Add(new PieSlice(labels[i], sums[i])
                    {
                        IsExploded = false
                    });
                }

                plotModel.Series.Add(pieSeries);
            }

            plotViewCon.Model = plotModel;
        }

        private void buttonSaveFileCon_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.FileName = "Договоры.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            string Escape(string s)
                            {
                                if (string.IsNullOrEmpty(s)) return "";
                                if (s.IndexOfAny(new char[] { ';', '"', '\n', '\r' }) >= 0)
                                    return "\"" + s.Replace("\"", "\"\"") + "\"";
                                return s;
                            }

                            var headers = new List<string>();
                            foreach (DataGridViewColumn col in dataGridViewCon.Columns)
                                headers.Add(Escape(col.HeaderText));
                            writer.WriteLine(string.Join(";", headers));

                            foreach (DataGridViewRow row in dataGridViewCon.Rows)
                            {
                                if (row.IsNewRow) continue;
                                var fields = new List<string>();
                                for (int i = 0; i < dataGridViewCon.Columns.Count; i++)
                                {
                                    string val = row.Cells[i].Value?.ToString() ?? "";
                                    fields.Add(Escape(val));
                                }
                                writer.WriteLine(string.Join(";", fields));
                            }
                        }

                        MessageBox.Show("Файл сохранён. .", "Файл успешнко сохранён");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        private void buttonAddRowEmp_Click(object sender, EventArgs e)
        {
            FormEditEmployee addForm = new FormEditEmployee();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                string[] row = new string[]
                {
                    addForm.Number,
                    addForm.NM,
                    addForm.Adress,
                    addForm.Phone,
                    addForm.Rate,
                    addForm.Okl,
                    addForm.Start
                };

                dataGridViewEmp.Rows.Add(row);
            }
        }

        private void buttonEditRowEmp_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmp.ReadOnly)
            {
                dataGridViewEmp.ReadOnly = false;
                dataGridViewEmp.AllowUserToAddRows = false;

                MessageBox.Show(
                    "Режим редактирования включен.\nЧтобы выключить — нажмите кнопку повторно!",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {

                dataGridViewEmp.ReadOnly = true;


                MessageBox.Show(
                    "Режим редактирования выключен.",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void buttonEmp_Click(object sender, EventArgs e)
        {
            {
                string searchText = textBoxSearchEmp.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    dataGridViewEmp.ClearSelection();
                    return;
                }

                bool found = false;
                dataGridViewEmp.ClearSelection();

                foreach (DataGridViewRow row in dataGridViewEmp.Rows)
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

        private void buttonRefreshStatEmp_Click(object sender, EventArgs e)
        {
            var sums = new List<double>();
            var labels = new List<string>();

            foreach (DataGridViewRow row in dataGridViewEmp.Rows)
            {
                if (row.IsNewRow) continue;

                string orgName = row.Cells[1].Value?.ToString()?.Trim() ?? "Не указана";
                string sumText = row.Cells[5].Value?.ToString() ?? "";
                string cleanSum = sumText.Replace(" ", "").Replace(",", ".");

                if (double.TryParse(cleanSum, NumberStyles.Any, CultureInfo.InvariantCulture, out double sum))
                {
                    sums.Add(sum);
                    labels.Add(orgName);
                }
            }

            textBoxInCountOklEmp.Text = sums.Count.ToString();
            if (sums.Count > 0)
            {
                double total = sums.Sum();
                textBoxInSumOklEmp.Text = total.ToString("N2");
                textBoxInAvgSumOkl.Text = (total / sums.Count).ToString("N2");
                textBoxInMaxOklEmp.Text = sums.Max().ToString("N2");
                textBoxInMinOklEmp.Text = sums.Min().ToString("N2");
            }
            else
            {
                textBoxInSumOklEmp.Text = "0";
                textBoxInAvgSumOkl.Text = "0";
                textBoxInMaxOklEmp.Text = "0";
                textBoxInMinOklEmp.Text = "0";
            }

            var plotModel = new PlotModel { Title = "Статистика по организациям" };

            plotModel.Legends.Add(new Legend
            {
                LegendPlacement = LegendPlacement.Outside,
                LegendPosition = LegendPosition.LeftBottom,
                LegendOrientation = LegendOrientation.Vertical
            });

            if (sums.Count > 0)
            {
                var pieSeries = new PieSeries
                {
                    StrokeThickness = 1,
                    InsideLabelPosition = double.NaN,
                    AngleSpan = 360,
                    StartAngle = 0
                };

                for (int i = 0; i < sums.Count; i++)
                {
                    pieSeries.Slices.Add(new PieSlice(labels[i], sums[i])
                    {
                        IsExploded = false
                    });
                }

                plotModel.Series.Add(pieSeries);
            }

            plotViewEmp.Model = plotModel;
        }

        private void buttonSaveFileEmp_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.FileName = "Сотрудники.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            string Escape(string s)
                            {
                                if (string.IsNullOrEmpty(s)) return "";
                                if (s.IndexOfAny(new char[] { ';', '"', '\n', '\r' }) >= 0)
                                    return "\"" + s.Replace("\"", "\"\"") + "\"";
                                return s;
                            }


                            foreach (DataGridViewRow row in dataGridViewEmp.Rows)
                            {
                                if (row.IsNewRow) continue;

                                var fields = new List<string>();
                                for (int i = 0; i < dataGridViewEmp.Columns.Count; i++)
                                {
                                    string val = row.Cells[i].Value?.ToString() ?? "";
                                    fields.Add(Escape(val));
                                }
                                writer.WriteLine(string.Join(";", fields));
                            }
                        }

                        MessageBox.Show("Файл успешно сохранён.", "Успех");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                    }
                }
            }
        }

        private void ToolStripMenuItemAbout_Click(object sender, EventArgs e)
        {
            var formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void ToolStripMenuItemGuide_Click(object sender, EventArgs e)
        {
            var formGuide = new FormGuide();
            formGuide.ShowDialog();
        }
    }
}    

