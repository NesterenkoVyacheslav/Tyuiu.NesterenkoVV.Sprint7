using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.NesterenkoVV.Sprint7.Project.V15
{
    public partial class FormEditEmployee : Form
    {
        public FormEditEmployee()
        {
            InitializeComponent();
        }

        public string Number => textBoxInNumber.Text;
        public string NM => textBoxInName.Text;
        public string Adress => textBoxInAdress.Text;
        public string Phone => textBoxInPhone.Text;
        public string Rate => textBoxInRate.Text;
        public string Okl => textBoxInOkl.Text;
        public string Start => textBoxInStart.Text;

        private void buttonSave_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
