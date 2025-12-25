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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStripMain = new MenuStrip();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            ToolStripMenuItemAbout = new ToolStripMenuItem();
            ToolStripMenuItemGuide = new ToolStripMenuItem();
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
            plotViewCon = new OxyPlot.WindowsForms.PlotView();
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
            groupBox1 = new GroupBox();
            plotViewEmp = new OxyPlot.WindowsForms.PlotView();
            textBoxInMaxOklEmp = new TextBox();
            textBoxInMinOklEmp = new TextBox();
            textBoxInAvgSumOkl = new TextBox();
            textBoxInSumOklEmp = new TextBox();
            textBoxInCountOklEmp = new TextBox();
            textBoxMinOklEmp = new TextBox();
            textBoxMaxOklEmp = new TextBox();
            textBoxAvgSumOkl = new TextBox();
            textBoxSumOklEmp = new TextBox();
            textBoxCountOklEmp = new TextBox();
            groupBoxEmpSearch = new GroupBox();
            buttonSearchEmp = new Button();
            textBoxSearchEmp = new TextBox();
            labelSearchEmployees = new Label();
            groupBoxEmployeesEdit = new GroupBox();
            buttonRefreshStatEmp = new Button();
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
            toolTip = new ToolTip(components);
            menuStripMain.SuspendLayout();
            tabControlInfo.SuspendLayout();
            Договор.SuspendLayout();
            groupBoxStatsCon.SuspendLayout();
            groupBoxConSearch.SuspendLayout();
            groupBoxContractsEdit.SuspendLayout();
            groupBoxContractsFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCon).BeginInit();
            Сортруники.SuspendLayout();
            groupBox1.SuspendLayout();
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
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItemAbout, ToolStripMenuItemGuide });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // ToolStripMenuItemAbout
            // 
            ToolStripMenuItemAbout.Name = "ToolStripMenuItemAbout";
            ToolStripMenuItemAbout.Size = new Size(221, 22);
            ToolStripMenuItemAbout.Text = "О программе";
            ToolStripMenuItemAbout.Click += ToolStripMenuItemAbout_Click;
            // 
            // ToolStripMenuItemGuide
            // 
            ToolStripMenuItemGuide.Name = "ToolStripMenuItemGuide";
            ToolStripMenuItemGuide.Size = new Size(221, 22);
            ToolStripMenuItemGuide.Text = "Руководство пользователя";
            ToolStripMenuItemGuide.Click += ToolStripMenuItemGuide_Click;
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
            tabControlInfo.Size = new Size(946, 593);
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
            Договор.Size = new Size(938, 565);
            Договор.TabIndex = 0;
            Договор.Text = "Договор";
            Договор.UseVisualStyleBackColor = true;
            // 
            // groupBoxStatsCon
            // 
            groupBoxStatsCon.Controls.Add(plotViewCon);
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
            groupBoxStatsCon.Location = new Point(0, 349);
            groupBoxStatsCon.Name = "groupBoxStatsCon";
            groupBoxStatsCon.Size = new Size(922, 209);
            groupBoxStatsCon.TabIndex = 7;
            groupBoxStatsCon.TabStop = false;
            groupBoxStatsCon.Text = "Статистика договоров";
            // 
            // plotViewCon
            // 
            plotViewCon.Location = new Point(402, 9);
            plotViewCon.Name = "plotViewCon";
            plotViewCon.PanCursor = Cursors.Hand;
            plotViewCon.Size = new Size(485, 196);
            plotViewCon.TabIndex = 10;
            plotViewCon.Text = "plotView1";
            plotViewCon.ZoomHorizontalCursor = Cursors.SizeWE;
            plotViewCon.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotViewCon.ZoomVerticalCursor = Cursors.SizeNS;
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
            groupBoxConSearch.Size = new Size(314, 104);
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
            buttonSearchCon.Location = new Point(232, 22);
            buttonSearchCon.Name = "buttonSearchCon";
            buttonSearchCon.Size = new Size(75, 69);
            buttonSearchCon.TabIndex = 7;
            buttonSearchCon.Text = "Найти";
            buttonSearchCon.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonSearchCon, "Нажмите, чтобы найти текст из поля слева");
            buttonSearchCon.UseVisualStyleBackColor = true;
            buttonSearchCon.Click += buttonShearchCon_Click;
            // 
            // textBoxSearchCon
            // 
            textBoxSearchCon.Location = new Point(12, 58);
            textBoxSearchCon.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchCon.Name = "textBoxSearchCon";
            textBoxSearchCon.Size = new Size(213, 23);
            textBoxSearchCon.TabIndex = 1;
            // 
            // labelSearchContracts
            // 
            labelSearchContracts.AutoSize = true;
            labelSearchContracts.Location = new Point(13, 29);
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
            buttonRefreshStatCon.Location = new Point(270, 29);
            buttonRefreshStatCon.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshStatCon.Name = "buttonRefreshStatCon";
            buttonRefreshStatCon.Size = new Size(76, 69);
            buttonRefreshStatCon.TabIndex = 3;
            buttonRefreshStatCon.Text = "Обновить статистику";
            buttonRefreshStatCon.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonRefreshStatCon, "Нажмите, чтобы обновить статистикуу из таблицы");
            buttonRefreshStatCon.UseVisualStyleBackColor = true;
            buttonRefreshStatCon.Click += buttonRefreshStatCon_Click;
            // 
            // buttonEditRowCon
            // 
            buttonEditRowCon.Enabled = false;
            buttonEditRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEditRowCon.Image = (Image)resources.GetObject("buttonEditRowCon.Image");
            buttonEditRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonEditRowCon.Location = new Point(192, 29);
            buttonEditRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonEditRowCon.Name = "buttonEditRowCon";
            buttonEditRowCon.Size = new Size(70, 69);
            buttonEditRowCon.TabIndex = 2;
            buttonEditRowCon.Text = " Изменить данные";
            buttonEditRowCon.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonEditRowCon, "Нажмите, чтобы включить или выключить режим редактирования");
            buttonEditRowCon.UseVisualStyleBackColor = true;
            buttonEditRowCon.Click += buttonEditRowCon_Click;
            // 
            // buttonDelRowCon
            // 
            buttonDelRowCon.Enabled = false;
            buttonDelRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDelRowCon.Image = (Image)resources.GetObject("buttonDelRowCon.Image");
            buttonDelRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonDelRowCon.Location = new Point(99, 29);
            buttonDelRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonDelRowCon.Name = "buttonDelRowCon";
            buttonDelRowCon.Size = new Size(85, 69);
            buttonDelRowCon.TabIndex = 1;
            buttonDelRowCon.Text = "Удалить договор";
            buttonDelRowCon.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonDelRowCon, "Нажмите, чтобы удалить выделенную строкку");
            buttonDelRowCon.UseVisualStyleBackColor = true;
            buttonDelRowCon.Click += buttonDelRowCon_Click;
            // 
            // buttonAddRowCon
            // 
            buttonAddRowCon.Enabled = false;
            buttonAddRowCon.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAddRowCon.Image = (Image)resources.GetObject("buttonAddRowCon.Image");
            buttonAddRowCon.ImageAlign = ContentAlignment.TopCenter;
            buttonAddRowCon.Location = new Point(6, 29);
            buttonAddRowCon.Margin = new Padding(4, 3, 4, 3);
            buttonAddRowCon.Name = "buttonAddRowCon";
            buttonAddRowCon.Size = new Size(85, 69);
            buttonAddRowCon.TabIndex = 0;
            buttonAddRowCon.Text = "Добавить договор";
            buttonAddRowCon.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonAddRowCon, "Нажмите, чтобы внести новый договор через форму");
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
            buttonAddFileCon.Location = new Point(23, 29);
            buttonAddFileCon.Margin = new Padding(4, 3, 4, 3);
            buttonAddFileCon.Name = "buttonAddFileCon";
            buttonAddFileCon.Size = new Size(88, 69);
            buttonAddFileCon.TabIndex = 1;
            toolTip.SetToolTip(buttonAddFileCon, "Нажмите, чтобы загрузить файл");
            buttonAddFileCon.UseVisualStyleBackColor = true;
            buttonAddFileCon.Click += buttonAddFileCon_Click;
            // 
            // buttonSaveFileCon
            // 
            buttonSaveFileCon.Enabled = false;
            buttonSaveFileCon.Image = (Image)resources.GetObject("buttonSaveFileCon.Image");
            buttonSaveFileCon.Location = new Point(119, 29);
            buttonSaveFileCon.Margin = new Padding(4, 3, 4, 3);
            buttonSaveFileCon.Name = "buttonSaveFileCon";
            buttonSaveFileCon.Size = new Size(88, 69);
            buttonSaveFileCon.TabIndex = 0;
            toolTip.SetToolTip(buttonSaveFileCon, "Нажмите, чтобы сохранить файл с изменениями");
            buttonSaveFileCon.UseVisualStyleBackColor = true;
            buttonSaveFileCon.Click += buttonSaveFileCon_Click;
            // 
            // dataGridViewCon
            // 
            dataGridViewCon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCon.Location = new Point(4, 116);
            dataGridViewCon.Margin = new Padding(4, 3, 4, 3);
            dataGridViewCon.Name = "dataGridViewCon";
            dataGridViewCon.ReadOnly = true;
            dataGridViewCon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCon.Size = new Size(938, 225);
            dataGridViewCon.TabIndex = 1;
            // 
            // Сортруники
            // 
            Сортруники.Controls.Add(groupBox1);
            Сортруники.Controls.Add(groupBoxEmpSearch);
            Сортруники.Controls.Add(groupBoxEmployeesEdit);
            Сортруники.Controls.Add(groupBoxEmployeesFile);
            Сортруники.Controls.Add(dataGridViewEmp);
            Сортруники.Location = new Point(4, 24);
            Сортруники.Name = "Сортруники";
            Сортруники.Size = new Size(938, 565);
            Сортруники.TabIndex = 1;
            Сортруники.Text = "Сотрудники";
            Сортруники.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(plotViewEmp);
            groupBox1.Controls.Add(textBoxInMaxOklEmp);
            groupBox1.Controls.Add(textBoxInMinOklEmp);
            groupBox1.Controls.Add(textBoxInAvgSumOkl);
            groupBox1.Controls.Add(textBoxInSumOklEmp);
            groupBox1.Controls.Add(textBoxInCountOklEmp);
            groupBox1.Controls.Add(textBoxMinOklEmp);
            groupBox1.Controls.Add(textBoxMaxOklEmp);
            groupBox1.Controls.Add(textBoxAvgSumOkl);
            groupBox1.Controls.Add(textBoxSumOklEmp);
            groupBox1.Controls.Add(textBoxCountOklEmp);
            groupBox1.Location = new Point(0, 349);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(922, 209);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Статистика договоров";
            // 
            // plotViewEmp
            // 
            plotViewEmp.Location = new Point(402, 9);
            plotViewEmp.Name = "plotViewEmp";
            plotViewEmp.PanCursor = Cursors.Hand;
            plotViewEmp.Size = new Size(485, 196);
            plotViewEmp.TabIndex = 10;
            plotViewEmp.Text = "plotView1";
            plotViewEmp.ZoomHorizontalCursor = Cursors.SizeWE;
            plotViewEmp.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotViewEmp.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // textBoxInMaxOklEmp
            // 
            textBoxInMaxOklEmp.Location = new Point(206, 129);
            textBoxInMaxOklEmp.Name = "textBoxInMaxOklEmp";
            textBoxInMaxOklEmp.ReadOnly = true;
            textBoxInMaxOklEmp.Size = new Size(100, 23);
            textBoxInMaxOklEmp.TabIndex = 9;
            // 
            // textBoxInMinOklEmp
            // 
            textBoxInMinOklEmp.Location = new Point(206, 168);
            textBoxInMinOklEmp.Name = "textBoxInMinOklEmp";
            textBoxInMinOklEmp.ReadOnly = true;
            textBoxInMinOklEmp.Size = new Size(100, 23);
            textBoxInMinOklEmp.TabIndex = 8;
            // 
            // textBoxInAvgSumOkl
            // 
            textBoxInAvgSumOkl.Location = new Point(206, 100);
            textBoxInAvgSumOkl.Name = "textBoxInAvgSumOkl";
            textBoxInAvgSumOkl.ReadOnly = true;
            textBoxInAvgSumOkl.Size = new Size(100, 23);
            textBoxInAvgSumOkl.TabIndex = 7;
            // 
            // textBoxInSumOklEmp
            // 
            textBoxInSumOklEmp.Location = new Point(206, 61);
            textBoxInSumOklEmp.Name = "textBoxInSumOklEmp";
            textBoxInSumOklEmp.ReadOnly = true;
            textBoxInSumOklEmp.Size = new Size(100, 23);
            textBoxInSumOklEmp.TabIndex = 6;
            // 
            // textBoxInCountOklEmp
            // 
            textBoxInCountOklEmp.Location = new Point(206, 22);
            textBoxInCountOklEmp.Name = "textBoxInCountOklEmp";
            textBoxInCountOklEmp.ReadOnly = true;
            textBoxInCountOklEmp.Size = new Size(100, 23);
            textBoxInCountOklEmp.TabIndex = 5;
            // 
            // textBoxMinOklEmp
            // 
            textBoxMinOklEmp.Location = new Point(6, 168);
            textBoxMinOklEmp.Name = "textBoxMinOklEmp";
            textBoxMinOklEmp.ReadOnly = true;
            textBoxMinOklEmp.Size = new Size(184, 23);
            textBoxMinOklEmp.TabIndex = 4;
            textBoxMinOklEmp.Text = "Минимальная сумма оклада:\r\n";
            // 
            // textBoxMaxOklEmp
            // 
            textBoxMaxOklEmp.Location = new Point(6, 129);
            textBoxMaxOklEmp.Name = "textBoxMaxOklEmp";
            textBoxMaxOklEmp.ReadOnly = true;
            textBoxMaxOklEmp.Size = new Size(184, 23);
            textBoxMaxOklEmp.TabIndex = 3;
            textBoxMaxOklEmp.Text = "Максимальная сумма оклада:";
            // 
            // textBoxAvgSumOkl
            // 
            textBoxAvgSumOkl.Location = new Point(6, 100);
            textBoxAvgSumOkl.Name = "textBoxAvgSumOkl";
            textBoxAvgSumOkl.ReadOnly = true;
            textBoxAvgSumOkl.Size = new Size(184, 23);
            textBoxAvgSumOkl.TabIndex = 2;
            textBoxAvgSumOkl.Text = "Средняя сумма окладов:";
            // 
            // textBoxSumOklEmp
            // 
            textBoxSumOklEmp.Location = new Point(6, 61);
            textBoxSumOklEmp.Name = "textBoxSumOklEmp";
            textBoxSumOklEmp.ReadOnly = true;
            textBoxSumOklEmp.Size = new Size(184, 23);
            textBoxSumOklEmp.TabIndex = 1;
            textBoxSumOklEmp.Text = "Общая сумма окладов:";
            // 
            // textBoxCountOklEmp
            // 
            textBoxCountOklEmp.Location = new Point(6, 22);
            textBoxCountOklEmp.Name = "textBoxCountOklEmp";
            textBoxCountOklEmp.ReadOnly = true;
            textBoxCountOklEmp.Size = new Size(184, 23);
            textBoxCountOklEmp.TabIndex = 0;
            textBoxCountOklEmp.Text = "Количество окладов";
            // 
            // groupBoxEmpSearch
            // 
            groupBoxEmpSearch.Controls.Add(buttonSearchEmp);
            groupBoxEmpSearch.Controls.Add(textBoxSearchEmp);
            groupBoxEmpSearch.Controls.Add(labelSearchEmployees);
            groupBoxEmpSearch.Location = new Point(615, 3);
            groupBoxEmpSearch.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmpSearch.Name = "groupBoxEmpSearch";
            groupBoxEmpSearch.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmpSearch.Size = new Size(314, 104);
            groupBoxEmpSearch.TabIndex = 4;
            groupBoxEmpSearch.TabStop = false;
            groupBoxEmpSearch.Text = "Поиск";
            // 
            // buttonSearchEmp
            // 
            buttonSearchEmp.Enabled = false;
            buttonSearchEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSearchEmp.Image = Properties.Resources.zoom;
            buttonSearchEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonSearchEmp.Location = new Point(232, 22);
            buttonSearchEmp.Name = "buttonSearchEmp";
            buttonSearchEmp.Size = new Size(75, 69);
            buttonSearchEmp.TabIndex = 8;
            buttonSearchEmp.Text = "Найти";
            buttonSearchEmp.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonSearchEmp, "Нажмите, чтобы найти текст из поля слева");
            buttonSearchEmp.UseVisualStyleBackColor = true;
            buttonSearchEmp.Click += buttonEmp_Click;
            // 
            // textBoxSearchEmp
            // 
            textBoxSearchEmp.Location = new Point(12, 58);
            textBoxSearchEmp.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchEmp.Name = "textBoxSearchEmp";
            textBoxSearchEmp.Size = new Size(213, 23);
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
            groupBoxEmployeesEdit.Controls.Add(buttonRefreshStatEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonEditRowEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonDelRowEmp);
            groupBoxEmployeesEdit.Controls.Add(buttonAddRowEmp);
            groupBoxEmployeesEdit.Location = new Point(251, 3);
            groupBoxEmployeesEdit.Margin = new Padding(4, 3, 4, 3);
            groupBoxEmployeesEdit.Name = "groupBoxEmployeesEdit";
            groupBoxEmployeesEdit.Padding = new Padding(4, 3, 4, 3);
            groupBoxEmployeesEdit.Size = new Size(356, 104);
            groupBoxEmployeesEdit.TabIndex = 4;
            groupBoxEmployeesEdit.TabStop = false;
            groupBoxEmployeesEdit.Text = "Редактирование данных";
            // 
            // buttonRefreshStatEmp
            // 
            buttonRefreshStatEmp.Enabled = false;
            buttonRefreshStatEmp.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRefreshStatEmp.Image = (Image)resources.GetObject("buttonRefreshStatEmp.Image");
            buttonRefreshStatEmp.ImageAlign = ContentAlignment.TopCenter;
            buttonRefreshStatEmp.Location = new Point(270, 29);
            buttonRefreshStatEmp.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshStatEmp.Name = "buttonRefreshStatEmp";
            buttonRefreshStatEmp.Size = new Size(70, 69);
            buttonRefreshStatEmp.TabIndex = 3;
            buttonRefreshStatEmp.Text = "Обновить";
            buttonRefreshStatEmp.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(buttonRefreshStatEmp, "Нажмите, чтобы обновить статистикуу из таблицы");
            buttonRefreshStatEmp.UseVisualStyleBackColor = true;
            buttonRefreshStatEmp.Click += buttonRefreshStatEmp_Click;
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
            toolTip.SetToolTip(buttonEditRowEmp, "Нажмите, чтобы включить или выключить режим редактирования");
            buttonEditRowEmp.UseVisualStyleBackColor = true;
            buttonEditRowEmp.Click += buttonEditRowEmp_Click;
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
            toolTip.SetToolTip(buttonDelRowEmp, "Нажмите, чтобы удалить выделенную строкку");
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
            toolTip.SetToolTip(buttonAddRowEmp, "Нажмите, чтобы внести нового договор через форму");
            buttonAddRowEmp.UseVisualStyleBackColor = true;
            buttonAddRowEmp.Click += buttonAddRowEmp_Click;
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
            buttonSaveFileEmp.Click += buttonSaveFileEmp_Click;
            // 
            // dataGridViewEmp
            // 
            dataGridViewEmp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmp.Location = new Point(4, 116);
            dataGridViewEmp.Margin = new Padding(4, 3, 4, 3);
            dataGridViewEmp.Name = "dataGridViewEmp";
            dataGridViewEmp.ReadOnly = true;
            dataGridViewEmp.Size = new Size(938, 225);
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
            // toolTip
            // 
            toolTip.ToolTipIcon = ToolTipIcon.Info;
            toolTip.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 603);
            Controls.Add(tabControlInfo);
            Controls.Add(menuStripMain);
            MaximumSize = new Size(962, 642);
            MinimumSize = new Size(962, 642);
            Name = "FormMain";
            Text = "Договорная деятельность организации";
            Load += FormMain_Load;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            tabControlInfo.ResumeLayout(false);
            Договор.ResumeLayout(false);
            groupBoxStatsCon.ResumeLayout(false);
            groupBoxStatsCon.PerformLayout();
            groupBoxConSearch.ResumeLayout(false);
            groupBoxConSearch.PerformLayout();
            groupBoxContractsEdit.ResumeLayout(false);
            groupBoxContractsFile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewCon).EndInit();
            Сортруники.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private ToolStripMenuItem ToolStripMenuItemAbout;
        private ToolStripMenuItem ToolStripMenuItemGuide;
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
        private Button buttonRefreshStatEmp;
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
        private OxyPlot.WindowsForms.PlotView plotViewCon;
        private Button buttonSearchEmp;
        private GroupBox groupBox1;
        private OxyPlot.WindowsForms.PlotView plotViewEmp;
        private TextBox textBoxInMaxOklEmp;
        private TextBox textBoxInMinOklEmp;
        private TextBox textBoxInAvgSumOkl;
        private TextBox textBoxInSumOklEmp;
        private TextBox textBoxInCountOklEmp;
        private TextBox textBoxMinOklEmp;
        private TextBox textBoxMaxOklEmp;
        private TextBox textBoxAvgSumOkl;
        private TextBox textBoxSumOklEmp;
        private TextBox textBoxCountOklEmp;
        private ToolTip toolTip;
    }
}
