using System;
using System.Collections.Generic;
using System.Text;

namespace Bot_Agilize
{
    public static class FileConfig
    {

        static string caminho = @"\\joanesburgo\Install\00-scripts\Termos\Para_Enviar";

        public static List<TipoArquivo> ObterTags()
        {
            List<TipoArquivo> resultados = new List<TipoArquivo>();

            try
            {
                string[] arquivos = Directory.GetFiles(caminho);

                foreach (string arquivo in arquivos)
                {
                    string nomeArquivo = Path.GetFileName(arquivo);

                    int indice = nomeArquivo.IndexOf("TAG ");

                    if (indice != -1)
                    {
                        string resultado = nomeArquivo.Substring(indice + 4);
                        resultado = Path.GetFileNameWithoutExtension(resultado).Trim();

                        int tipo = 0;

                        if (nomeArquivo.Contains("1223"))
                            tipo = 1;
                        else if (nomeArquivo.Contains("1224"))
                            tipo = 2;

                        resultados.Add(new TipoArquivo
                        {
                            Tag = resultado,
                            Tipo = tipo,
                            Caminho = Path.GetFullPath(arquivo),
                            JaExiste = false
                        });
                    }
                    else
                    {
                        MessageBox.Show($"Arquivo: {nomeArquivo} (sem TAG)", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return resultados;
        }
    }
}

