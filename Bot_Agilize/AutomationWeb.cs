using EasyAutomationFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bot_Agilize
{
    public class AutomationWeb
    {
        private string caminhoEnviado = @"\\joanesburgo\Install\00-scripts\Termos\Enviados";

        public IWebDriver driver;
        public AutomationWeb()
        {
            driver = new ChromeDriver();
        }

        public void LoginAgilize(string login, string senha)
        {
            driver.Navigate().GoToUrl("https://agilize.unimedvitoria.com.br/");
            Thread.Sleep(2000);
            driver.FindElement(By.Id("login_name")).SendKeys(login);
            driver.FindElement(By.Id("login_password")).SendKeys(senha);
            driver.FindElement(By.Name("submit")).SendKeys(OpenQA.Selenium.Keys.Enter);
            Thread.Sleep(2000);
        }
        public void ProcurarMaquina(TipoArquivo arquivo)
        {
            driver.Navigate().GoToUrl("https://agilize.unimedvitoria.com.br/front/computer.php");
            driver.FindElement(By.Id("spansearchtypecriteriacomputer0")).FindElement(By.Name("criteria[0][value]")).Clear();
            driver.FindElement(By.Id("spansearchtypecriteriacomputer0")).FindElement(By.Name("criteria[0][value]")).SendKeys(arquivo.Tag);
            Thread.Sleep(2000);
            driver.FindElement(By.Id("spansearchtypecriteriacomputer0")).FindElement(By.Name("criteria[0][value]")).SendKeys(OpenQA.Selenium.Keys.Enter);
            Thread.Sleep(2000);
            driver.FindElement(By.Id("massformComputer")).FindElement(By.TagName("tbody")).FindElement(By.TagName("tr")).FindElement(By.TagName("td")).FindElement(By.TagName("a")).SendKeys(OpenQA.Selenium.Keys.Enter);
            Thread.Sleep(2000);

            var elemento = driver.FindElement(By.Id("tabspanel"))
                .FindElements(By.ClassName("nav-link"))
                .Where(e => e.GetAttribute("title").Contains("Documentos"))
                .FirstOrDefault();
            elemento.Click();

            var nomeArquivo = Path.GetFileName(arquivo.Caminho).ToUpper();
            Thread.Sleep(3000);

            var lista = driver.FindElement(By.ClassName("tab_cadre_fixehov"))
                .FindElements(By.TagName("tr"));

            foreach (var tr in lista)
            {
                var links = tr.FindElements(By.TagName("a"));

                foreach (var a in links)
                {
                    var title = a.GetAttribute("title")?.ToUpper();
                    if (title == nomeArquivo)
                    {
                        arquivo.JaExiste = true;
                        break;
                    }
                }
                if (arquivo.JaExiste) break;
            }
        }

        public void AnexarTermoEntrega(TipoArquivo arquivo)
        {
            if (!arquivo.JaExiste)
            {
                //Thread.Sleep(10000);
                //erro aqui elemento nao interagivel

                //driver.FindElements(By.Name("documentcategories_id"))
                //    .FirstOrDefault(e => e.GetAttribute("id").Contains("documentcategories"));//.SendKeys(OpenQA.Selenium.Keys.Enter);

                //driver.FindElements(By.ClassName("select2-results__option"))
                //    .FirstOrDefault(e => e.GetAttribute("title")
                //    .Contains("Termo de responsabilidade")).Click();
                //Thread.Sleep(2000);

                var inputFile = driver.FindElement(By.CssSelector(
                    "input[type='file'].form-control"
                ));

                inputFile.SendKeys(arquivo.Caminho);
                Thread.Sleep(5000);

                driver.FindElements(By.Name("add"))
                    .FirstOrDefault(e => e.GetAttribute("value")
                    .Contains("Adicionar novo arquivo")).SendKeys(OpenQA.Selenium.Keys.Enter);
                Thread.Sleep(2000);
            }
            string caminhoEnviadoAtualizado = Path.Combine(caminhoEnviado, Path.GetFileName(arquivo.Caminho));

            if (File.Exists(caminhoEnviadoAtualizado))
            {
                File.Delete(caminhoEnviadoAtualizado); // remove o antigo
            }

            File.Move(arquivo.Caminho, caminhoEnviadoAtualizado);
        }
        public void AnexarTermoDevolucao(TipoArquivo arquivo)
        {
            if (!arquivo.JaExiste)
            {
                Thread.Sleep(2000);
                //driver.FindElements(By.Name("documentcategories_id"))
                //.FirstOrDefault(e => e.GetAttribute("id").Contains("documentcategories")).SendKeys(OpenQA.Selenium.Keys.Enter);

                //Thread.Sleep(2000);
                //driver.FindElements(By.ClassName("select2-results__option"))
                //    .FirstOrDefault(e => e.GetAttribute("title")
                //    .Contains("Termo de devolu")).Click();
                //Thread.Sleep(2000);

                var inputFile = driver.FindElement(By.CssSelector(
                    "input[type='file'].form-control"
                ));

                inputFile.SendKeys(arquivo.Caminho);
                Thread.Sleep(5000);
                //fazer clicar no botão anexar
                driver.FindElements(By.Name("add"))
                   .FirstOrDefault(e => e.GetAttribute("value")
                   .Contains("Adicionar novo arquivo")).SendKeys(OpenQA.Selenium.Keys.Enter);
                Thread.Sleep(2000);
            }


            string caminhoEnviadoAtualizado = Path.Combine(caminhoEnviado, Path.GetFileName(arquivo.Caminho));

            if (File.Exists(caminhoEnviadoAtualizado))
            {
                File.Delete(caminhoEnviadoAtualizado); // remove o antigo
            }

            File.Move(arquivo.Caminho, caminhoEnviadoAtualizado);

        }
    }
}
