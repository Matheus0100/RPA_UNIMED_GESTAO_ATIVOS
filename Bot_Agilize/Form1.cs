using EasyAutomationFramework;
using OpenQA;
using OpenQA.Selenium;

namespace Bot_Agilize
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AutomationWeb web = new();
            web.LoginAgilize(txtLogin.Text.ToLower().ToString(), txtSenha.Text.ToString());

            var tags = FileConfig.ObterTags();


            foreach (var item in tags)
            {
                if (item.Tipo == 1)
                {
                    // arquivo com 1223
                    web.ProcurarMaquina(item);
                    web.AnexarTermoEntrega(item);
                }
                else if (item.Tipo == 2)
                {
                    // arquivo com 1224
                    web.ProcurarMaquina(item);
                    web.AnexarTermoDevolucao(item);
                }
            }

        }
    }
}
