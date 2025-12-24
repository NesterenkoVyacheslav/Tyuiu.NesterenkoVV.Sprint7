namespace Tyuiu.NesterenkoVV.Sprint7.Project.V15
{
    partial class FormEditContracts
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
            groupBoxInfo = new GroupBox();
            buttonStop = new Button();
            buttonSave = new Button();
            textBoxInOther = new TextBox();
            textBoxInType = new TextBox();
            textBoxInSum = new TextBox();
            textBoxInEnd = new TextBox();
            textBoxInStart = new TextBox();
            textBoxInOrg = new TextBox();
            textBoxInNumber = new TextBox();
            textBoxOther = new TextBox();
            textBoxType = new TextBox();
            textBoxSum = new TextBox();
            textBoxEnd = new TextBox();
            textBoxStart = new TextBox();
            textBoxOrg = new TextBox();
            textBoxNumber = new TextBox();
            groupBoxInfo.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxInfo
            // 
            groupBoxInfo.Controls.Add(buttonStop);
            groupBoxInfo.Controls.Add(buttonSave);
            groupBoxInfo.Controls.Add(textBoxInOther);
            groupBoxInfo.Controls.Add(textBoxInType);
            groupBoxInfo.Controls.Add(textBoxInSum);
            groupBoxInfo.Controls.Add(textBoxInEnd);
            groupBoxInfo.Controls.Add(textBoxInStart);
            groupBoxInfo.Controls.Add(textBoxInOrg);
            groupBoxInfo.Controls.Add(textBoxInNumber);
            groupBoxInfo.Controls.Add(textBoxOther);
            groupBoxInfo.Controls.Add(textBoxType);
            groupBoxInfo.Controls.Add(textBoxSum);
            groupBoxInfo.Controls.Add(textBoxEnd);
            groupBoxInfo.Controls.Add(textBoxStart);
            groupBoxInfo.Controls.Add(textBoxOrg);
            groupBoxInfo.Controls.Add(textBoxNumber);
            groupBoxInfo.Location = new Point(12, 12);
            groupBoxInfo.Name = "groupBoxInfo";
            groupBoxInfo.Size = new Size(328, 426);
            groupBoxInfo.TabIndex = 0;
            groupBoxInfo.TabStop = false;
            groupBoxInfo.Text = "Данные";
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(149, 358);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(144, 67);
            buttonStop.TabIndex = 15;
            buttonStop.Text = "Отменить";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(-1, 358);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(144, 67);
            buttonSave.TabIndex = 14;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // textBoxInOther
            // 
            textBoxInOther.Location = new Point(156, 320);
            textBoxInOther.Name = "textBoxInOther";
            textBoxInOther.Size = new Size(125, 23);
            textBoxInOther.TabIndex = 13;
            // 
            // textBoxInType
            // 
            textBoxInType.Location = new Point(156, 281);
            textBoxInType.Name = "textBoxInType";
            textBoxInType.Size = new Size(125, 23);
            textBoxInType.TabIndex = 12;
            // 
            // textBoxInSum
            // 
            textBoxInSum.Location = new Point(156, 231);
            textBoxInSum.Name = "textBoxInSum";
            textBoxInSum.Size = new Size(125, 23);
            textBoxInSum.TabIndex = 11;
            // 
            // textBoxInEnd
            // 
            textBoxInEnd.Location = new Point(156, 180);
            textBoxInEnd.Name = "textBoxInEnd";
            textBoxInEnd.Size = new Size(125, 23);
            textBoxInEnd.TabIndex = 10;
            // 
            // textBoxInStart
            // 
            textBoxInStart.Location = new Point(156, 130);
            textBoxInStart.Name = "textBoxInStart";
            textBoxInStart.Size = new Size(125, 23);
            textBoxInStart.TabIndex = 9;
            // 
            // textBoxInOrg
            // 
            textBoxInOrg.Location = new Point(156, 77);
            textBoxInOrg.Name = "textBoxInOrg";
            textBoxInOrg.Size = new Size(125, 23);
            textBoxInOrg.TabIndex = 8;
            // 
            // textBoxInNumber
            // 
            textBoxInNumber.Location = new Point(156, 34);
            textBoxInNumber.Name = "textBoxInNumber";
            textBoxInNumber.Size = new Size(125, 23);
            textBoxInNumber.TabIndex = 7;
            // 
            // textBoxOther
            // 
            textBoxOther.Location = new Point(6, 320);
            textBoxOther.Name = "textBoxOther";
            textBoxOther.ReadOnly = true;
            textBoxOther.Size = new Size(144, 23);
            textBoxOther.TabIndex = 6;
            textBoxOther.Text = "Примечание";
            // 
            // textBoxType
            // 
            textBoxType.Location = new Point(6, 281);
            textBoxType.Name = "textBoxType";
            textBoxType.ReadOnly = true;
            textBoxType.Size = new Size(144, 23);
            textBoxType.TabIndex = 5;
            textBoxType.Text = "Тип Договора";
            textBoxType.TextChanged += textBox6_TextChanged;
            // 
            // textBoxSum
            // 
            textBoxSum.Location = new Point(6, 231);
            textBoxSum.Name = "textBoxSum";
            textBoxSum.ReadOnly = true;
            textBoxSum.Size = new Size(144, 23);
            textBoxSum.TabIndex = 4;
            textBoxSum.Text = "Сумма договора";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Location = new Point(6, 180);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.ReadOnly = true;
            textBoxEnd.Size = new Size(144, 23);
            textBoxEnd.TabIndex = 3;
            textBoxEnd.Text = "Дата окончания";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(6, 130);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.ReadOnly = true;
            textBoxStart.Size = new Size(144, 23);
            textBoxStart.TabIndex = 2;
            textBoxStart.Text = "Дата начала";
            // 
            // textBoxOrg
            // 
            textBoxOrg.Location = new Point(6, 77);
            textBoxOrg.Name = "textBoxOrg";
            textBoxOrg.ReadOnly = true;
            textBoxOrg.Size = new Size(144, 23);
            textBoxOrg.TabIndex = 1;
            textBoxOrg.Text = "Ораганизация";
            // 
            // textBoxNumber
            // 
            textBoxNumber.Location = new Point(6, 34);
            textBoxNumber.Name = "textBoxNumber";
            textBoxNumber.ReadOnly = true;
            textBoxNumber.Size = new Size(144, 23);
            textBoxNumber.TabIndex = 0;
            textBoxNumber.Text = "Номер договора";
            // 
            // FormEditContracts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(352, 450);
            Controls.Add(groupBoxInfo);
            Name = "FormEditContracts";
            Text = "Добавить договор";
            groupBoxInfo.ResumeLayout(false);
            groupBoxInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxInfo;
        private TextBox textBoxOther;
        private TextBox textBoxType;
        private TextBox textBoxSum;
        private TextBox textBoxEnd;
        private TextBox textBoxStart;
        private TextBox textBoxOrg;
        private TextBox textBoxNumber;
        private TextBox textBoxInOther;
        private TextBox textBoxInType;
        private TextBox textBoxInSum;
        private TextBox textBoxInEnd;
        private TextBox textBoxInStart;
        private TextBox textBoxInOrg;
        private TextBox textBoxInNumber;
        private Button buttonStop;
        private Button buttonSave;
    }
}