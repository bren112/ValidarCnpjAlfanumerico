using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValidarCnpjAlfanumerico.Properties;

namespace ValidarCnpjAlfanumerico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool _glbValidou;

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                string cnpj = textBoxCnpj.Text;

                if (string.IsNullOrWhiteSpace(cnpj))
                    return;

                bool valido = Common.ValidaCnpj.Validar(cnpj);

                if (!valido)
                {
                    e.Cancel = true;
                    textBoxCnpj.Clear();
                    _glbValidou = false;
                }
                else
                {
                    MessageBox.Show("CNPJ Válido.", Resources.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _glbValidou = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Resources.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_glbValidou) MessageBox.Show("CNPJ Válido!.", Resources.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            
            else MessageBox.Show("CNPJ inválido.", Resources.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
