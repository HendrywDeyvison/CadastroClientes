using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CadastroClientes.UI.Helpers
{
    internal class Utils
    {
        // ======== CONVERTE LISTA PARA DATATABLE ========
        public static DataTable ConverteToDataTable<T> (IEnumerable<T> lista)
        {
            var dt = new DataTable();
            var props = typeof(T).GetProperties();

            // Cria colunas
            foreach (var prop in props)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            // Adiciona linhas
            foreach (var item in lista)
            {
                var values = props.Select(p => p.GetValue(item, null)).ToArray();
                dt.Rows.Add(values);
            }
                
            return dt;
        }
        public static void ImprimirPDF(ReportViewer report, string nomeArquivo, ReportParameterCollection parametros = null)
        {
            if (report == null)
            {
                MessageBox.Show("O objeto ReportViewer não foi informado.",
                    "Cadastro de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (parametros != null && parametros.Count > 0)
                    report.LocalReport.SetParameters(parametros);

                report.RefreshReport();

                byte[] bytes = report.LocalReport.Render(
                    format: "PDF",
                    deviceInfo: null,
                    mimeType: out string mimeType,
                    encoding: out string encoding,
                    fileNameExtension: out string extension,
                    streams: out string[] streamIds,
                    warnings: out Warning[] warnings
                );

                string pastaDestino = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Relatorios"
                );

                if (!Directory.Exists(pastaDestino))
                    Directory.CreateDirectory(pastaDestino);

                string caminhoArquivo = Path.Combine(pastaDestino, $"{nomeArquivo}.pdf");

                File.WriteAllBytes(caminhoArquivo, bytes);

                MessageBox.Show($"PDF gerado com sucesso em:\n{caminhoArquivo}",
                    "Cadastro de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(caminhoArquivo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar PDF:\n{ex}",
                    "Cadastro de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static byte[] getImageAvatar()
        {
            MemoryStream ms = new();

            Properties.Resources.avatar.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

            return ms.ToArray();
        }
    }
}
