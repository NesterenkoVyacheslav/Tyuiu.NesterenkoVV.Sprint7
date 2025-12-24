namespace Tyuiu.NesterenkoVV.Sprint7.Project.V15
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStripMain = new MenuStrip();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            руководствоПользователяToolStripMenuItem = new ToolStripMenuItem();
            panelRightStats = new Panel();
            groupBoxCharts = new GroupBox();
            panelLeftStats = new Panel();
            groupBoxEmployeesStats = new GroupBox();
            labelTotalEmployees = new Label();
            labelAvgSalary = new Label();
            labelMaxSalary = new Label();
            labelMinSalary = new Label();
            groupBoxContractsStats = new GroupBox();
            labelTotalContracts = new Label();
            labelTotalSum = new Label();
            labelAvgSum = new Label();
            labelMaxSum = new Label();
            labelMinSum = new Label();
            tabControlInfo = new TabControl();
            Договор = new TabPage();
            groupBoxStatsCon = new GroupBox();
            chartCon = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBoxMaxSumOut = new TextBox();
            textBoxMinSumOut = new TextBox();
            textBoxAvgSumOut = new TextBox();
            textBoxSumOut = new TextBox();
            textBoxCountConOut = new TextBox();
            textBoxMinSum = new TextBox();
            textBoxMaxSum = new TextBox();
            textBoxAvgSum = new TextBox();
            textBoxSum = new TextBox();
            textBoxCountCon = new TextBox();
            groupBoxConSearch = new GroupBox();
            buttonSearchCon = new Button();
            textBoxSearchCon = new TextBox();
            labelSearchContracts = new Label();
            groupBoxContractsEdit = new GroupBox();
            buttonRefreshStatCon = new Button();
            buttonEditRowCon = new Button();
            buttonDelRowCon = new Button();
            buttonAddRowCon = new Button();
            groupBoxContractsFile = new GroupBox();
            buttonAddFileCon = new Button();
            buttonSaveFileCon = new Button();
            dataGridViewCon = new DataGridView();
            Сортруники = new TabPage();
            groupBoxEmpSearch = new GroupBox();
            textBoxSearchEmp = new TextBox();
            labelSearchEmployees = new Label();
            groupBoxEmployeesEdit = new GroupBox();
            buttonRefreshEmp = new Button();
            buttonEditRowEmp = new Button();
            buttonDelRowEmp = new Button();
            buttonAddRowEmp = new Button();
            groupBoxEmployeesFile = new GroupBox();
            buttonAddFileEmp = new Button();
            buttonSaveFileEmp = new Button();
            dataGridViewEmp = new DataGridView();
            openFileDialogEmp = new OpenFileDialog();
            saveFileDialogEmp = new SaveFileDialog();
            saveFileDialogCon = new SaveFileDialog();
            openFileDialogCon = new OpenFileDialog();
            menuStripMain.SuspendLayout();
            tabControlInfo.SuspendLayout();
            Договор.SuspendLayout();
            groupBoxStatsCon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartCon).BeginInit();
            groupBoxConSearch.SuspendLayout();
            groupBoxContractsEdit.SuspendLayout();
            groupBoxContractsFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCon).BeginInit();
            Сортруники.SuspendLayout();
            groupBoxEmpSearch.SuspendLayout();
            groupBoxEmployeesEdit.SuspendLayout();
            groupBoxEmployeesFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmp).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { справкаToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Padding = new Padding(7, 2, 0, 2);
            menuStripMain.Size = new Size(946, 24);
            menuStripMain.TabIndex = 2;
            menuStripMain.Text = "menuStrip1";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem, руководствоПользователяToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(221, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // руководствоПользователяToolStripMenuItem
            // 
            руководствоПользователяToolStripMenuItem.Name = "руководствоПользователяToolStripMenuItem";
            руководствоПользователяToolStripMenuItem.Size = new Size(221, 22);
            руководствоПользователяToolStripMenuItem.Text = "Руководство пользователя";
            // 
            // panelRightStats
            // 
            panelRightStats.Dock = DockStyle.Fill;
            panelRightStats.Location = new Point(0, 0);
            panelRightStats.Margin = new Padding(4, 3, 4, 3);
            panelRightStats.Name = "panelRightStats";
            panelRightStats.Size = new Size(817, 467);
            panelRightStats.TabIndex = 0;
            // 
            // groupBoxCharts
            // 
            groupBoxCharts.Dock = DockStyle.Fill;
            groupBoxCharts.Location = new Point(0, 0);
            groupBoxCharts.Margin = new Padding(4, 3, 4, 3);
            groupBoxCharts.Name = "groupBoxCharts";
            groupBoxCharts.Padding = new Padding(4, 3, 4, 3);
            groupBoxCharts.Size = new Size(817, 467);
            groupBoxCharts.TabIndex = 0;
            groupBoxCharts.TabStop = false;
            // 
            // panelLeftStats
            // 
            panelLeftStats.Dock = DockStyle.Fill;
            panelLeftStats.Location = new Point(0, 0);
            panelLeftStats.Margin = new Padding(4, 3, 4, 3);
            panelLeftStats.Name = "panelLeftStats";
            panelLeftStats.Size = new Size(403, 467);
            panelLeftStats.TabIndex = 0;
            // 
            // groupBoxEmployeesStats
            // 
            groupBoxEmployeesStats.Dock = DockStyle.Fill;
            groupBoxEmployeesStats.Location = new Point(0, 0);
            groupBoxEmployeesStats.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmployeesStats.Name = "groupBoxEmployeesStats";
            groupBoxEmployeesStats.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmployeesStats.Size = new Size(403, 467);
            groupBoxEmployeesStats.TabIndex = 1;
            groupBoxEmployeesStats.TabStop = false;
            // 
            // labelTotalEmployees
            // 
            labelTotalEmployees.AutoSize = true;
            labelTotalEmployees.Location = new Point(13, 46);
            labelTotalEmployees.Margin = new Padding(4, 0, 4, 0);
            labelTotalEmployees.Name = "labelTotalEmployees";
            labelTotalEmployees.Size = new Size(123, 15);
            labelTotalEmployees.TabIndex = 0;
            // 
            // labelAvgSalary
            // 
            labelAvgSalary.AutoSize = true;
            labelAvgSalary.Location = new Point(13, 81);
            labelAvgSalary.Margin = new Padding(4, 0, 4, 0);
            labelAvgSalary.Name = "labelAvgSalary";
            labelAvgSalary.Size = new Size(128, 15);
            labelAvgSalary.TabIndex = 1;
            // 
            // labelMaxSalary
            // 
            labelMaxSalary.AutoSize = true;
            labelMaxSalary.Location = new Point(13, 115);
            labelMaxSalary.Margin = new Padding(4, 0, 4, 0);
            labelMaxSalary.Name = "labelMaxSalary";
            labelMaxSalary.Size = new Size(167, 15);
            labelMaxSalary.TabIndex = 2;
            // 
            // labelMinSalary
            // 
            labelMinSalary.AutoSize = true;
            labelMinSalary.Location = new Point(13, 150);
            labelMinSalary.Margin = new Padding(4, 0, 4, 0);
            labelMinSalary.Name = "labelMinSalary";
            labelMinSalary.Size = new Size(163, 15);
            labelMinSalary.TabIndex = 3;
            // 
            // groupBoxContractsStats
            // 
            groupBoxContractsStats.Dock = DockStyle.Top;
            groupBoxContractsStats.Location = new Point(0, 0);
            groupBoxContractsStats.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsStats.Name = "groupBoxContractsStats";
            groupBoxContractsStats.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsStats.Size = new Size(403, 288);
            groupBoxContractsStats.TabIndex = 0;
            groupBoxContractsStats.TabStop = false;
            // 
            // labelTotalContracts
            // 
            labelTotalContracts.AutoSize = true;
            labelTotalContracts.Location = new Point(13, 46);
            labelTotalContracts.Margin = new Padding(4, 0, 4, 0);
            labelTotalContracts.Name = "labelTotalContracts";
            labelTotalContracts.Size = new Size(111, 15);
            labelTotalContracts.TabIndex = 0;
            // 
            // labelTotalSum
            // 
            labelTotalSum.AutoSize = true;
            labelTotalSum.Location = new Point(13, 81);
            labelTotalSum.Margin = new Padding(4, 0, 4, 0);
            labelTotalSum.Name = "labelTotalSum";
            labelTotalSum.Size = new Size(123, 15);
            labelTotalSum.TabIndex = 1;
            // 
            // labelAvgSum
            // 
            labelAvgSum.AutoSize = true;
            labelAvgSum.Location = new Point(13, 115);
            labelAvgSum.Margin = new Padding(4, 0, 4, 0);
            labelAvgSum.Name = "labelAvgSum";
            labelAvgSum.Size = new Size(130, 15);
            labelAvgSum.TabIndex = 2;
            // 
            // labelMaxSum
            // 
            labelMaxSum.AutoSize = true;
            labelMaxSum.Location = new Point(13, 150);
            labelMaxSum.Margin = new Padding(4, 0, 4, 0);
            labelMaxSum.Name = "labelMaxSum";
            labelMaxSum.Size = new Size(167, 15);
            labelMaxSum.TabIndex = 3;
            // 
            // labelMinSum
            // 
            labelMinSum.AutoSize = true;
            labelMinSum.Location = new Point(13, 185);
            labelMinSum.Margin = new Padding(4, 0, 4, 0);
            labelMinSum.Name = "labelMinSum";
            labelMinSum.Size = new Size(163, 15);
            labelMinSum.TabIndex = 4;
            // 
            // tabControlInfo
            // 
            tabControlInfo.Controls.Add(Договор);
            tabControlInfo.Controls.Add(Сортруники);
            tabControlInfo.Location = new Point(0, 27);
            tabControlInfo.Name = "tabControlInfo";
            tabControlInfo.SelectedIndex = 0;
            tabControlInfo.Size = new Size(946, 681);
            tabControlInfo.TabIndex = 3;
            // 
            // Договор
            // 
            Договор.Controls.Add(groupBoxStatsCon);
            Договор.Controls.Add(groupBoxConSearch);
            Договор.Controls.Add(groupBoxContractsEdit);
            Договор.Controls.Add(groupBoxContractsFile);
            Договор.Controls.Add(dataGridViewCon);
            Договор.Location = new Point(4, 24);
            Договор.Name = "Договор";
            Договор.Size = new Size(938, 653);
            Договор.TabIndex = 0;
            Договор.Text = "Договор";
            Договор.UseVisualStyleBackColor = true;
            // 
            // groupBoxStatsCon
            // 
            groupBoxStatsCon.Controls.Add(chartCon);
            groupBoxStatsCon.Controls.Add(textBoxMaxSumOut);
            groupBoxStatsCon.Controls.Add(textBoxMinSumOut);
            groupBoxStatsCon.Controls.Add(textBoxAvgSumOut);
            groupBoxStatsCon.Controls.Add(textBoxSumOut);
            groupBoxStatsCon.Controls.Add(textBoxCountConOut);
            groupBoxStatsCon.Controls.Add(textBoxMinSum);
            groupBoxStatsCon.Controls.Add(textBoxMaxSum);
            groupBoxStatsCon.Controls.Add(textBoxAvgSum);
            groupBoxStatsCon.Controls.Add(textBoxSum);
            groupBoxStatsCon.Controls.Add(textBoxCountCon);
            groupBoxStatsCon.Location = new Point(16, 377);
            groupBoxStatsCon.Name = "groupBoxStatsCon";
            groupBoxStatsCon.Size = new Size(922, 273);
            groupBoxStatsCon.TabIndex = 7;
            groupBoxStatsCon.TabStop = false;
            groupBoxStatsCon.Text = "Статистика договоров";
            // 
            // chartCon
            // 
            chartArea1.Name = "ChartArea1";
            chartArea2.Name = "ChartArea2";
            chartCon.ChartAreas.Add(chartArea1);
            chartCon.ChartAreas.Add(chartArea2);
            legend1.Name = "Legend1";
            chartCon.Legends.Add(legend1);
            chartCon.Location = new Point(436, -20);
            chartCon.Name = "chartCon";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartCon.Series.Add(series1);
            chartCon.Size = new Size(451, 300);
            chartCon.TabIndex = 10;
            chartCon.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "МДА";
            title1.Visible = false;
            chartCon.Titles.Add(title1);
            // 
            // textBoxMaxSumOut
            // 
            textBoxMaxSumOut.Location = new Point(206, 129);
            textBoxMaxSumOut.Name = "textBoxMaxSumOut";
            textBoxMaxSumOut.ReadOnly = true;
            textBoxMaxSumOut.Size = new Size(100, 23);
            textBoxMaxSumOut.TabIndex = 9;
            // 
            // textBoxMinSumOut
            // 
            textBoxMinSumOut.Location = new Point(206, 168);
            textBoxMinSumOut.Name = "textBoxMinSumOut";
            textBoxMinSumOut.ReadOnly = true;
            textBoxMinSumOut.Size = new Size(100, 23);
            textBoxMinSumOut.TabIndex = 8;
            // 
            // textBoxAvgSumOut
            // 
            textBoxAvgSumOut.Location = new Point(206, 100);
            textBoxAvgSumOut.Name = "textBoxAvgSumOut";
            textBoxAvgSumOut.ReadOnly = true;
            textBoxAvgSumOut.Size = new Size(100, 23);
            textBoxAvgSumOut.TabIndex = 7;
            // 
            // textBoxSumOut
            // 
            textBoxSumOut.Location = new Point(206, 61);
            textBoxSumOut.Name = "textBoxSumOut";
            textBoxSumOut.ReadOnly = true;
            textBoxSumOut.Size = new Size(100, 23);
            textBoxSumOut.TabIndex = 6;
            // 
            // textBoxCountConOut
            // 
            textBoxCountConOut.Location = new Point(206, 22);
            textBoxCountConOut.Name = "textBoxCountConOut";
            textBoxCountConOut.ReadOnly = true;
            textBoxCountConOut.Size = new Size(100, 23);
            textBoxCountConOut.TabIndex = 5;
            // 
            // textBoxMinSum
            // 
            textBoxMinSum.Location = new Point(6, 168);
            textBoxMinSum.Name = "textBoxMinSum";
            textBoxMinSum.ReadOnly = true;
            textBoxMinSum.Size = new Size(184, 23);
            textBoxMinSum.TabIndex = 4;
            textBoxMinSum.Text = "Минимальная сумма догвора:\r\n";
            // 
            // textBoxMaxSum
            // 
            textBoxMaxSum.Location = new Point(6, 129);
            textBoxMaxSum.Name = "textBoxMaxSum";
            textBoxMaxSum.ReadOnly = true;
            textBoxMaxSum.Size = new Size(184, 23);
            textBoxMaxSum.TabIndex = 3;
            textBoxMaxSum.Text = "Максимальная сумма договора:";
            // 
            // textBoxAvgSum
            // 
            textBoxAvgSum.Location = new Point(6, 100);
            textBoxAvgSum.Name = "textBoxAvgSum";
            textBoxAvgSum.ReadOnly = true;
            textBoxAvgSum.Size = new Size(184, 23);
            textBoxAvgSum.TabIndex = 2;
            textBoxAvgSum.Text = "Средняя сумма договоров:";
            // 
            // textBoxSum
            // 
            textBoxSum.Location = new Point(6, 61);
            textBoxSum.Name = "textBoxSum";
            textBoxSum.ReadOnly = true;
            textBoxSum.Size = new Size(184, 23);
            textBoxSum.TabIndex = 1;
            textBoxSum.Text = "Общая сумма договоров:";
            // 
            // textBoxCountCon
            // 
            textBoxCountCon.Location = new Point(6, 22);
            textBoxCountCon.Name = "textBoxCountCon";
            textBoxCountCon.ReadOnly = true;
            textBoxCountCon.Size = new Size(184, 23);
            textBoxCountCon.TabIndex = 0;
            textBoxCountCon.Text = "Количество договоров:";
            // 
            // groupBoxConSearch
            // 
            groupBoxConSearch.Controls.Add(buttonSearchCon);
            groupBoxConSearch.Controls.Add(textBoxSearchCon);
            groupBoxConSearch.Controls.Add(labelSearchContracts);
            groupBoxConSearch.Location = new Point(615, 3);
            groupBoxConSearch.Margin = new Padding(4, 3, 4, 3);
            groupBoxConSearch.Name = "groupBoxConSearch";
            groupBoxConSearch.Padding = new Padding(4, 3, 4, 3);
            groupBoxConSearch.Size = new Size(327, 107);
            groupBoxConSearch.TabIndex = 6;
            groupBoxConSearch.TabStop = false;
            groupBoxConSearch.Text = "Поиск";
            // 
            // buttonSearchCon
            // 
            buttonSearchCon.Enabled = false;
            buttonSearchCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSearchCon.Image = Properties.Resources.zoom;
            buttonSearchCon.ImageAlign = ContentAlignment.TopCenter;
            buttonSearchCon.Location = new Point(213, 32);
            buttonSearchCon.Name = "buttonSearchCon";
            buttonSearchCon.Size = new Size(75, 69);
            buttonSearchCon.TabIndex = 7;
            buttonSearchCon.Text = "Найти";
            buttonSearchCon.TextAlign = ContentAlignment.BottomCenter;
            buttonSearchCon.UseVisualStyleBackColor = true;
            buttonSearchCon.Click += buttonShearchCon_Click;
            // 
            // textBoxSearchCon
            // 
            textBoxSearchCon.Location = new Point(27, 78);
            textBoxSearchCon.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchCon.Name = "textBoxSearchCon";
            textBoxSearchCon.Size = new Size(179, 23);
            textBoxSearchCon.TabIndex = 1;
            // 
            // labelSearchContracts
            // 
            labelSearchContracts.AutoSize = true;
            labelSearchContracts.Location = new Point(27, 32);
            labelSearchContracts.Margin = new Padding(4, 0, 4, 0);
            labelSearchContracts.Name = "labelSearchContracts";
            labelSearchContracts.Size = new Size(99, 15);
            labelSearchContracts.TabIndex = 0;
            labelSearchContracts.Text = "Поиск по тексту:";
            // 
            // groupBoxContractsEdit
            // 
            groupBoxContractsEdit.Controls.Add(buttonRefreshStatCon);
            groupBoxContractsEdit.Controls.Add(buttonEditRowCon);
            groupBoxContractsEdit.Controls.Add(buttonDelRowCon);
            groupBoxContractsEdit.Controls.Add(buttonAddRowCon);
            groupBoxContractsEdit.Location = new Point(251, 3);
            groupBoxContractsEdit.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsEdit.Name = "groupBoxContractsEdit";
            groupBoxContractsEdit.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsEdit.Size = new Size(356, 104);
            groupBoxContractsEdit.TabIndex = 5;
            groupBoxContractsEdit.TabStop = false;
            groupBoxContractsEdit.Text = "Редактирование данных";
            // 
            // buttonRefreshStatCon
            // 
            buttonRefreshStatCon.Enabled = false;
            buttonRefreshStatCon.Font = new Font("Segoe UI", 8F);
            buttonRefreshStatCon.Image = (Image)resources.GetObject("buttonRefreshStatCon.Image");
            buttonRefreshStatCon.ImageAlign = ContentAlignment.TopCenter;
            buttonRefreshStatCon.Location = new Point(272, 29);
            buttonRefreshStatCon.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshStatCon.Name = "buttonRefreshStatCon";
            buttonRefreshStatCon.Size = new Size(76, 69);
            buttonRefreshStatCon.TabIndex = 3;
            buttonRefreshStatCon.Text = "Обновить статистику";
            buttonRefreshStatCon.TextAlign = ContentAlignment.BottomCenter;
            buttonRefreshStatCon.UseVisualStyleBackColor = true;
            buttonRefreshStatCon.Click += buttonRefreshStatCon_Click;
            // 
            // buttonEditRowCon
            // 
            buttonEditRowCon.Enabled = false;
            buttonEditRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEditRowCon.Image = (Image)resources.GetObject("buttonEditRowCon.Image");
            buttonEditRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonEditRowCon.Location = new Point(194, 29);
            buttonEditRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonEditRowCon.Name = "buttonEditRowCon";
            buttonEditRowCon.Size = new Size(70, 69);
            buttonEditRowCon.TabIndex = 2;
            buttonEditRowCon.Text = " Изменить данные";
            buttonEditRowCon.TextAlign = ContentAlignment.BottomCenter;
            buttonEditRowCon.UseVisualStyleBackColor = true;
            buttonEditRowCon.Click += buttonEditRowCon_Click;
            // 
            // buttonDelRowCon
            // 
            buttonDelRowCon.Enabled = false;
            buttonDelRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDelRowCon.Image = (Image)resources.GetObject("buttonDelRowCon.Image");
            buttonDelRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonDelRowCon.Location = new Point(101, 29);
            buttonDelRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonDelRowCon.Name = "buttonDelRowCon";
            buttonDelRowCon.Size = new Size(85, 69);
            buttonDelRowCon.TabIndex = 1;
            buttonDelRowCon.Text = "Удалить договор";
            buttonDelRowCon.TextAlign = ContentAlignment.BottomCenter;
            buttonDelRowCon.UseVisualStyleBackColor = true;
            buttonDelRowCon.Click += buttonDelRowCon_Click;
            // 
            // buttonAddRowCon
            // 
            buttonAddRowCon.Enabled = false;
            buttonAddRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAddRowCon.Image = (Image)resources.GetObject("buttonAddRowCon.Image");
            buttonAddRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonAddRowCon.Location = new Point(8, 29);
            buttonAddRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonAddRowCon.Name = "buttonAddRowCon";
            buttonAddRowCon.Size = new Size(85, 69);
            buttonAddRowCon.TabIndex = 0;
            buttonAddRowCon.Text = "Добавить договор";
            buttonAddRowCon.TextAlign = ContentAlignment.BottomCenter;
            buttonAddRowCon.UseVisualStyleBackColor = true;
            buttonAddRowCon.Click += buttonAddRowCon_Click;
            // 
            // groupBoxContractsFile
            // 
            groupBoxContractsFile.Controls.Add(buttonAddFileCon);
            groupBoxContractsFile.Controls.Add(buttonSaveFileCon);
            groupBoxContractsFile.Location = new Point(4, 3);
            groupBoxContractsFile.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsFile.Name = "groupBoxContractsFile";
            groupBoxContractsFile.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsFile.Size = new Size(239, 104);
            groupBoxContractsFile.TabIndex = 4;
            groupBoxContractsFile.TabStop = false;
            groupBoxContractsFile.Text = "Файл";
            // 
            // buttonAddFileCon
            // 
            buttonAddFileCon.Image = (Image)resources.GetObject("buttonAddFileCon.Image");
            buttonAddFileCon.Location = new Point(22, 29);
            buttonAddFileCon.Margin = new Padding(4, 3, 4, 3);
            buttonAddFileCon.Name = "buttonAddFileCon";
            buttonAddFileCon.Size = new Size(88, 69);
            buttonAddFileCon.TabIndex = 1;
            buttonAddFileCon.UseVisualStyleBackColor = true;
            buttonAddFileCon.Click += buttonAddFileCon_Click;
            // 
            // buttonSaveFileCon
            // 
            buttonSaveFileCon.Enabled = false;
            buttonSaveFileCon.Image = (Image)resources.GetObject("buttonSaveFileCon.Image");
            buttonSaveFileCon.Location = new Point(118, 29);
            buttonSaveFileCon.Margin = new Padding(4, 3, 4, 3);
            buttonSaveFileCon.Name = "buttonSaveFileCon";
            buttonSaveFileCon.Size = new Size(88, 69);
            buttonSaveFileCon.TabIndex = 0;
            buttonSaveFileCon.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCon
            // 
            dataGridViewCon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCon.Location = new Point(4, 149);
            dataGridViewCon.Margin = new Padding(4, 3, 4, 3);
            dataGridViewCon.Name = "dataGridViewCon";
            dataGridViewCon.ReadOnly = true;
            dataGridViewCon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCon.Size = new Size(938, 192);
            dataGridViewCon.TabIndex = 1;
            // 
            // Сортруники
            // 
            Сортруники.Controls.Add(groupBoxEmpSearch);
            Сортруники.Controls.Add(groupBoxEmployeesEdit);
            Сортруники.Controls.Add(groupBoxEmployeesFile);
            Сортруники.Controls.Add(dataGridViewEmp);
            Сортруники.Location = new Point(4, 24);
            Сортруники.Name = "Сортруники";
            Сортруники.Size = new Size(938, 653);
            Сортруники.TabIndex = 1;
            Сортруники.Text = "Сотрудники";
            Сортруники.UseVisualStyleBackColor = true;
            // 
            // groupBoxEmpSearch
            // 
            groupBoxEmpSearch.Controls.Add(textBoxSearchEmp);
            groupBoxEmpSearch.Controls.Add(labelSearchEmployees);
            groupBoxEmpSearch.Location = new Point(635, 3);
            groupBoxEmpSearch.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmpSearch.Name = "groupBoxEmpSearch";
            groupBoxEmpSearch.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmpSearch.Size = new Size(292, 104);
            groupBoxEmpSearch.TabIndex = 4;
            groupBoxEmpSearch.TabStop = false;
            groupBoxEmpSearch.Text = "Поиск";
            // 
            // textBoxSearchEmp
            // 
            textBoxSearchEmp.Location = new Point(12, 58);
            textBoxSearchEmp.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchEmp.Name = "textBoxSearchEmp";
            textBoxSearchEmp.Size = new Size(268, 23);
            textBoxSearchEmp.TabIndex = 1;
            // 
            // labelSearchEmployees
            // 
            labelSearchEmployees.AutoSize = true;
            labelSearchEmployees.Location = new Point(13, 29);
            labelSearchEmployees.Margin = new Padding(4, 0, 4, 0);
            labelSearchEmployees.Name = "labelSearchEmployees";
            labelSearchEmployees.Size = new Size(99, 15);
            labelSearchEmployees.TabIndex = 0;
            labelSearchEmployees.Text = "Поиск по тексту:";
            // 
            // groupBoxEmployeesEdit
            // 
            groupBoxEmployeesEdit.Controls.Add(buttonRefreshEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonEditRowEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonDelRowEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonAddRowEmp);
            groupBoxEmployeesEdit.Location = new Point(251, 3);
            groupBoxEmployeesEdit.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmployeesEdit.Name = "groupBoxEmployeesEdit";
            groupBoxEmployeesEdit.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmployeesEdit.Size = new Size(376, 104);
            groupBoxEmployeesEdit.TabIndex = 4;
            groupBoxEmployeesEdit.TabStop = false;
            groupBoxEmployeesEdit.Text = "Редактирование данных";
            // 
            // buttonRefreshEmp
            // 
            buttonRefreshEmp.Enabled = false;
            buttonRefreshEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRefreshEmp.Image = (Image)resources.GetObject("buttonRefreshEmp.Image");
            buttonRefreshEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonRefreshEmp.Location = new Point(270, 29);
            buttonRefreshEmp.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshEmp.Name = "buttonRefreshEmp";
            buttonRefreshEmp.Size = new Size(70, 69);
            buttonRefreshEmp.TabIndex = 3;
            buttonRefreshEmp.Text = "Обновить";
            buttonRefreshEmp.TextAlign = ContentAlignment.BottomCenter;
            buttonRefreshEmp.UseVisualStyleBackColor = true;
            // 
            // buttonEditRowEmp
            // 
            buttonEditRowEmp.Enabled = false;
            buttonEditRowEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEditRowEmp.Image = (Image)resources.GetObject("buttonEditRowEmp.Image");
            buttonEditRowEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonEditRowEmp.Location = new Point(192, 29);
            buttonEditRowEmp.Margin = new Padding(4, 3, 4, 3);
            buttonEditRowEmp.Name = "buttonEditRowEmp";
            buttonEditRowEmp.Size = new Size(70, 69);
            buttonEditRowEmp.TabIndex = 2;
            buttonEditRowEmp.Text = "Изменить данные";
            buttonEditRowEmp.TextAlign = ContentAlignment.BottomCenter;
            buttonEditRowEmp.UseVisualStyleBackColor = true;
            // 
            // buttonDelRowEmp
            // 
            buttonDelRowEmp.Enabled = false;
            buttonDelRowEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDelRowEmp.Image = (Image)resources.GetObject("buttonDelRowEmp.Image");
            buttonDelRowEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonDelRowEmp.Location = new Point(99, 29);
            buttonDelRowEmp.Margin = new Padding(4, 3, 4, 3);
            buttonDelRowEmp.Name = "buttonDelRowEmp";
            buttonDelRowEmp.Size = new Size(85, 69);
            buttonDelRowEmp.TabIndex = 1;
            buttonDelRowEmp.Text = "Удалить сотрудника";
            buttonDelRowEmp.TextAlign = ContentAlignment.BottomCenter;
            buttonDelRowEmp.UseVisualStyleBackColor = true;
            buttonDelRowEmp.Click += buttonDelRowEmp_Click;
            // 
            // buttonAddRowEmp
            // 
            buttonAddRowEmp.Enabled = false;
            buttonAddRowEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 177);
            buttonAddRowEmp.Image = (Image)resources.GetObject("buttonAddRowEmp.Image");
            buttonAddRowEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonAddRowEmp.Location = new Point(6, 29);
            buttonAddRowEmp.Margin = new Padding(4, 3, 4, 3);
            buttonAddRowEmp.Name = "buttonAddRowEmp";
            buttonAddRowEmp.Size = new Size(85, 69);
            buttonAddRowEmp.TabIndex = 0;
            buttonAddRowEmp.Text = "Добавить сотрудника";
            buttonAddRowEmp.TextAlign = ContentAlignment.BottomCenter;
            buttonAddRowEmp.UseVisualStyleBackColor = true;
            // 
            // groupBoxEmployeesFile
            // 
            groupBoxEmployeesFile.Controls.Add(buttonAddFileEmp);
            groupBoxEmployeesFile.Controls.Add(buttonSaveFileEmp);
            groupBoxEmployeesFile.Location = new Point(4, 3);
            groupBoxEmployeesFile.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmployeesFile.Name = "groupBoxEmployeesFile";
            groupBoxEmployeesFile.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmployeesFile.Size = new Size(239, 104);
            groupBoxEmployeesFile.TabIndex = 3;
            groupBoxEmployeesFile.TabStop = false;
            groupBoxEmployeesFile.Text = "Файл";
            // 
            // buttonAddFileEmp
            // 
            buttonAddFileEmp.Image = (Image)resources.GetObject("buttonAddFileEmp.Image");
            buttonAddFileEmp.Location = new Point(23, 29);
            buttonAddFileEmp.Margin = new Padding(4, 3, 4, 3);
            buttonAddFileEmp.Name = "buttonAddFileEmp";
            buttonAddFileEmp.Size = new Size(88, 69);
            buttonAddFileEmp.TabIndex = 1;
            buttonAddFileEmp.UseVisualStyleBackColor = true;
            buttonAddFileEmp.Click += buttonAddFileEmp_Click;
            // 
            // buttonSaveFileEmp
            // 
            buttonSaveFileEmp.Enabled = false;
            buttonSaveFileEmp.Image = (Image)resources.GetObject("buttonSaveFileEmp.Image");
            buttonSaveFileEmp.Location = new Point(119, 29);
            buttonSaveFileEmp.Margin = new Padding(4, 3, 4, 3);
            buttonSaveFileEmp.Name = "buttonSaveFileEmp";
            buttonSaveFileEmp.Size = new Size(88, 69);
            buttonSaveFileEmp.TabIndex = 0;
            buttonSaveFileEmp.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEmp
            // 
            dataGridViewEmp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmp.Location = new Point(4, 113);
            dataGridViewEmp.Margin = new Padding(4, 3, 4, 3);
            dataGridViewEmp.Name = "dataGridViewEmp";
            dataGridViewEmp.ReadOnly = true;
            dataGridViewEmp.Size = new Size(1225, 353);
            dataGridViewEmp.TabIndex = 2;
            // 
            // openFileDialogEmp
            // 
            openFileDialogEmp.FileName = "openFileDialog1";
            // 
            // openFileDialogCon
            // 
            openFileDialogCon.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 707);
            Controls.Add(tabControlInfo);
            Controls.Add(menuStripMain);
            Name = "FormMain";
            Text = "Договорная деятельность организации";
            Load += FormMain_Load;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            tabControlInfo.ResumeLayout(false);
            Договор.ResumeLayout(false);
            groupBoxStatsCon.ResumeLayout(false);
            groupBoxStatsCon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartCon).EndInit();
            groupBoxConSearch.ResumeLayout(false);
            groupBoxConSearch.PerformLayout();
            groupBoxContractsEdit.ResumeLayout(false);
            groupBoxContractsFile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewCon).EndInit();
            Сортруники.ResumeLayout(false);
            groupBoxEmpSearch.ResumeLayout(false);
            groupBoxEmpSearch.PerformLayout();
            groupBoxEmployeesEdit.ResumeLayout(false);
            groupBoxEmployeesFile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStripMenuItem руководствоПользователяToolStripMenuItem;
        private Panel panelRightStats;
        private GroupBox groupBoxCharts;
        private Panel panelLeftStats;
        private GroupBox groupBoxEmployeesStats;
        private Label labelTotalEmployees;
        private Label labelAvgSalary;
        private Label labelMaxSalary;
        private Label labelMinSalary;
        private GroupBox groupBoxContractsStats;
        private Label labelTotalContracts;
        private Label labelTotalSum;
        private Label labelAvgSum;
        private Label labelMaxSum;
        private Label labelMinSum;
        private TabControl tabControlInfo;
        private TabPage Сортруники;
        private TabPage Договор;
        private GroupBox groupBoxContractsEdit;
        private Button buttonRefreshStatCon;
        private Button buttonEditRowCon;
        private Button buttonDelRowCon;
        private Button buttonAddRowCon;
        private GroupBox groupBoxContractsFile;
        private Button buttonAddFileCon;
        private Button buttonSaveFileCon;
        private DataGridView dataGridViewCon;
        private GroupBox groupBoxConSearch;
        private TextBox textBoxSearchCon;
        private Label labelSearchContracts;
        private GroupBox groupBoxEmpSearch;
        private TextBox textBoxSearchEmp;
        private Label labelSearchEmployees;
        private GroupBox groupBoxEmployeesEdit;
        private Button buttonRefreshEmp;
        private Button buttonEditRowEmp;
        private Button buttonDelRowEmp;
        private Button buttonAddRowEmp;
        private GroupBox groupBoxEmployeesFile;
        private Button buttonAddFileEmp;
        private Button buttonSaveFileEmp;
        private DataGridView dataGridViewEmp;
        private OpenFileDialog openFileDialogEmp;
        private SaveFileDialog saveFileDialogEmp;
        private SaveFileDialog saveFileDialogCon;
        private OpenFileDialog openFileDialogCon;
        private Button buttonSearchCon;
        private GroupBox groupBoxStatsCon;
        private TextBox textBoxMaxSum;
        private TextBox textBoxAvgSum;
        private TextBox textBoxSum;
        private TextBox textBoxCountCon;
        private TextBox textBoxCountConOut;
        private TextBox textBoxMinSum;
        private TextBox textBoxMaxSumOut;
        private TextBox textBoxMinSumOut;
        private TextBox textBoxAvgSumOut;
        private TextBox textBoxSumOut;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCon;
    }
}
