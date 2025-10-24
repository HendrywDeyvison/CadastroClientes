using CadastroClientes.Application.DTOs;
using CadastroClientes.Domain.Models;
using CadastroClientes.Reports.DataSet;
using CadastroClientes.UI.Helpers;
using CadastroClientes.UI.Interfaces;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CadastroClientes.UI.Views
{
    public partial class FrmMenuClientes : Form, IMenuClientesView
    {
        public FrmMenuClientes()
        {
            InitializeComponent();

        }

        private void FrmMenuClientes_Load(object sender, EventArgs e)
        {
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);

            BtnFichaCadastral.Enabled = false;
        }

        public event EventHandler AdicionarCliente;

        public event EventHandler EditarCliente;

        public event EventHandler DeletarCliente;

        public event EventHandler BuscarCliente;

        public event EventHandler BuscarListaClientes;

        public event EventHandler MostrarFichaCadastral;

        public event EventHandler GerarRelatorioClientes;

        public void MostrarTotalRegistrosRodape()
        {
            int countAtivo = 0;
            int countInativo = 0;

            foreach (DataGridViewRow row in DgListaClientes.Rows)
            {
                string stAtivo = row.Cells["SituacaoCadastral"].Value.ToString();


                if (stAtivo == "Ativo")
                {
                    countAtivo++;
                }

                if (stAtivo == "Inativo")
                {
                    countInativo++;
                }

            }

            LblTotalLocalizado.Text = $"Total Localizado: {DgListaClientes.RowCount}";
            LblTotalAtivo.Text = $"Total Ativo: {countAtivo}";
            LblTotalInativo.Text = $"Total Inativo: {countInativo}";
        }

        public void MostrarListaClientes(List<ClienteDTO> clientes)
        {

            new DataGridViewBuilder<ClienteDTO>(DgListaClientes, clientes, true)
                    .AddTextColumn("Id", "Nº", 68)
                    .AddImageColumn("Foto", 50)
                    .AddTextColumn("Nome", "Nome do Cliente", 330)
                    .AddTextColumn("CpfCnpj", "CPF/CNPJ", 175, v => DataFormatter.ToCpfOrCnpj(v?.ToString()))
                    .AddTextColumn("Genero", 130)
                    .AddTextColumn("NumeroRg", "RG", 90, v => DataFormatter.ToRg(v?.ToString()))
                    .AddTextColumn("EstadoCivil", "Estado Civil", 140)
                    .AddTextColumn("DataNascimento", "DtNascFund", 120, v => DataFormatter.ToDate(v?.ToString()))
                    .AddTextColumn("NumeroContato1", "Telefone", 160, v => DataFormatter.ToPhone(v?.ToString()))
                    .AddTextColumn("EmailContato1", "E-mail", 250)
                    .AddTextColumn("Cep", "Cep", 110, v => DataFormatter.ToCep(v?.ToString()))
                    .AddTextColumn("Endereco", 270)
                    .AddTextColumn("Numero", 90)
                    .AddTextColumn("Bairro", 260)
                    .AddTextColumn("Cidade", 270)
                    .AddTextColumn("UF", "Estado(UF)", 200)
                    .AddTextColumn("Observacoes", 210)
                    .AddTextColumn("SituacaoCadastral", "Situação", 80)
                    .Init();

            ReorganizarDataGridView();

            MostrarTotalRegistrosRodape();
        }

        private void ReorganizarDataGridView ()
        {

            foreach (DataGridViewRow row in DgListaClientes.Rows)
            {
                string stAtivo = row.Cells["SituacaoCadastral"].Value.ToString();


                if (stAtivo.Length > 0 && stAtivo != "Ativo")
                {
                    row.DefaultCellStyle.ForeColor = Color.Crimson;
                }

                if (row.Cells["Foto"].Value is null)
                {
                    row.Cells["Foto"].Value = Properties.Resources.avatar;
                }
            }

            DgListaClientes.ClearSelection();

            LblAvisoTabela.Visible = DgListaClientes.RowCount == 0;

            BtnAdd.Enabled = true;
            BtnEditar.Enabled = false;
        }

        public void MostrarMensagem(string msg)
        {
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public string GerarCriteriosBuscaClientes()
        {
            string criterios = "";
            string idCliente = PesqCod.Text.Trim();
            string nomeOuCpfCnpj = PesqNomeCpfCnpj.Text.ToUpper().Trim();
            string genero = PesqGenero.Text.ToUpper().Trim();
            string estadoCivil = PesqEstadoCivil.Text.ToUpper().Trim();
            string enderecoGerais = PesqEndereco.Text.ToUpper().Trim();
            string dataNascFund = PesqDataNascFund.Text.ToUpper().Trim();


            if (idCliente != string.Empty)
            {
                criterios += $" AND ID = {idCliente}";
            }

            if (nomeOuCpfCnpj != string.Empty)
            {
                criterios += $" AND (UCASE(NOME) LIKE '%{nomeOuCpfCnpj}%' OR CPF_CNPJ LIKE '%{nomeOuCpfCnpj}%')";
            }

            if (genero.Length > 0 && genero != "TODOS")
            {
                criterios += $" AND UCASE(GENERO) = '{genero}'";
            }

            if (estadoCivil.Length > 0 && estadoCivil != "TODOS")
            {
                criterios += $" AND UCASE(ESTADO_CIVIL) = '{estadoCivil}'";
            }

            if (enderecoGerais != string.Empty)
            {
                criterios += 
                    $" AND (UCASE(CEP) LIKE '%{enderecoGerais}%' OR UCASE(ENDERECO) LIKE '%{enderecoGerais}%' " +
                    $"OR UCASE(NUMERO) LIKE '%{enderecoGerais}%' OR UCASE(BAIRRO) LIKE '%{enderecoGerais}%' " +
                    $"OR UCASE(CIDADE) LIKE '%{enderecoGerais}%' OR UCASE(UF) LIKE '%{enderecoGerais}%')"
                ;
            }

            if (dataNascFund != string.Empty && dataNascFund.Length == 10)
            {
                try
                {
                    DateTime dateFormated = Convert.ToDateTime(dataNascFund);
                    
                    criterios += $" AND DATA_NASCIMENTO = #{dateFormated:yyyy-MM-dd}#";

                } catch (Exception)
                {

                }

            }

            return criterios;
        }

        public string GetIdClienteSelecionado()
        {
            return DgListaClientes.CurrentRow.Cells["Id"].Value.ToString();
        }

        public void RelatorioClientes(List<ClienteDTO> dadosClientes)
        {
            DataTable dt = Utils.ConverteToDataTable(dadosClientes);
            DS.DadosClienteDataTable dtCliente = new();

            dtCliente.Merge(dt);

            ReportDataSource rds = new("DSClientes", dtCliente as DataTable);

            /*var sb = new System.Text.StringBuilder();

            foreach (DataRow row in dtCliente.Rows)
            {
                sb.AppendLine("=== Nova Linha ===");
                foreach (DataColumn col in dtCliente.Columns)
                {
                    sb.AppendLine($"{col.ColumnName}: {row[col]}");
                }
                sb.AppendLine();
            }

            MessageBox.Show(sb.ToString(), "Conteúdo de dtCliente");*/

            rpRelatorioClientes.LocalReport.DataSources.Clear();

            rpRelatorioClientes.LocalReport.DataSources.Add(rds);

            Utils.ImprimirPDF(rpRelatorioClientes, $"Relatório de Clientes");
        }

        public void MostrarFicharCadastralCliente(ClienteDTO dadosCliente)
        {
            List<ClienteDTO> lista = new() { dadosCliente };
            DataTable dt = Utils.ConverteToDataTable(lista);
            DS.DadosClienteDataTable dtCliente = new();

            if (dadosCliente.Foto == null)
            {
                dt.Rows[0]["Foto"] = Utils.getImageAvatar();
            }

            dtCliente.Merge(dt);
            
            ReportDataSource rds = new("DSReport", dtCliente as DataTable);

            rpFichaCadastral.LocalReport.DataSources.Clear();

            rpFichaCadastral.LocalReport.DataSources.Add(rds);

            Utils.ImprimirPDF(rpFichaCadastral, $"Ficha Cadastral - {dadosCliente.Id} - {dadosCliente.Nome}");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AdicionarCliente?.Invoke(this, EventArgs.Empty);
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void DgListaClientes_Sorted(object sender, EventArgs e)
        {
            ReorganizarDataGridView();
        }

        private void DgListaClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BtnEditar.Enabled = true;
            BtnRelatorioCliente.Enabled = true;
            BtnFichaCadastral.Enabled = true;
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            EditarCliente?.Invoke(this, EventArgs.Empty);
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void PesqCod_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            string texto = element.Text;
            element.Text = Regex.Replace(texto, @"\D", "");
            
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }


        private void PesqNomeCpfCnpj_TextChanged(object sender, EventArgs e)
        {
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void CmbBoxEstadoCivilCadCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void PesqDataNascFund_TextChanged(object sender, EventArgs e)
        {

            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void DgListaClientes_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            EditarCliente?.Invoke(this, EventArgs.Empty);
            BuscarListaClientes?.Invoke(this, EventArgs.Empty);
        }

        private void DgListaClientes_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            DgListaClientes.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.SkyBlue;
        }

        private void DgListaClientes_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            DgListaClientes.Rows[e.RowIndex].DefaultCellStyle.BackColor = 
                e.RowIndex % 2 == 0 ? Color.White : Color.AliceBlue;
        }

        private void BtnRelatorioCliente_Click(object sender, EventArgs e)
        {
            GerarRelatorioClientes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnFichaCadastral_Click(object sender, EventArgs e)
        {
            MostrarFichaCadastral?.Invoke(this, EventArgs.Empty);
        }
    }
}
