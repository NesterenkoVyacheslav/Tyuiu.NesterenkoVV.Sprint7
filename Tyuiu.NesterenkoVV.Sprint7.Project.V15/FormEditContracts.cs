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
    public partial class FormEditContracts : Form
    {
        public FormEditContracts()
        {
            InitializeComponent();

        }
        public string Number => textBoxInNumber.Text;
        public string Org => textBoxInOrg.Text;
        public string Start => textBoxInStart.Text;
        public string End => textBoxInEnd.Text;
        public string Sum => textBoxInSum.Text;
        public string Type => textBoxInType.Text;
        public string Other => textBoxInOther.Text;

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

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
