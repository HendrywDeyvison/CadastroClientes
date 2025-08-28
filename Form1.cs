using System;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;
using System.Linq;

namespace CadastroClientes
{
    public partial class FrmCadCliente : Form
    {
        static readonly string dbPathDb = Path.Combine(
            Application.StartupPath,
            @"..\..\Database\base_clientes.accdb");

        static readonly string providerConfig = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPathDb}";
        public FrmCadCliente()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click (object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmCadCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
                e.SuppressKeyPress = true;
            }
        }

        private void BtnFecharCadCliente_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnNovoCadCliente_Click(object sender, EventArgs e)
        {
            this.ResetText();
        }

        private void RdBtnCNPJCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked)
            {
                TxtBoxCPFCNPJCadCliente.Mask = "00,000,000/0000-00";
                LbDataNascimentoCadCliente.Text = "Data Fundação";
                TxtBoxRGCadCliente.Enabled = false;
                TxtBoxRGCadCliente.Text = "";
                CmbBoxEstadoCivilCadCliente.Enabled = false;
                CmbBoxEstadoCivilCadCliente.Text = "";
                PnlRadioGeneroCadCliente.Controls
                 .OfType<RadioButton>()
                 .ToList()
                 .ForEach(radio =>
                 {
                     radio.Enabled = false;

                     if (radio.Text == "Outros")
                     {
                         radio.Checked = true;
                     }
                 });
            }
        }

        private void RdBtnCPFCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked)
            {
                TxtBoxCPFCNPJCadCliente.Mask = "000,000,000-00";
                LbDataNascimentoCadCliente.Text = "Data Nascimento";
                TxtBoxRGCadCliente.Enabled = true;
                CmbBoxEstadoCivilCadCliente.Enabled = true;
                PnlRadioGeneroCadCliente.Controls
                 .OfType<RadioButton>()
                 .ToList()
                 .ForEach(radio => radio.Enabled = true);
            }
        }

        private void BtnSalvarCadCliente_Click(object sender, EventArgs e)
        {
            using (OleDbConnection Conn = new OleDbConnection(providerConfig))
            {

                Conn.Open();

                using (OleDbCommand Cmd = Conn.CreateCommand())
                {
                    Cmd.CommandText = "" +
                        "INSERT INTO " +
                        "   Clientes" +
                        "       (" +
                        "           NOME," +
                        "           TIPO_PESSOA, " +
                        "           CPF_CNPJ, " +
                        "           GENERO," +
                        "           NUMERO_RG," +
                        "           ESTADO_CIVIL," +
                        "           DATA_NASCIMENTO," +
                        "           CEP," +
                        "           ENDERECO," +
                        "           NUMERO," +
                        "           BAIRRO," +
                        "           CIDADE," +
                        "           UF," +
                        "           NUMERO_CONTATO_1," +
                        "           NUMERO_CONTATO_2," +
                        "           EMAIL_CONTATO_1," +
                        "           EMAIL_CONTATO_2," +
                        "           OBSERVACOES," +
                        "           SITUACAO_CADASTRAL" +
                        "       ) " +
                        "   VALUES" +
                        "       (" +
                        "           @NOME," +
                        "           @TIPO_PESSOA, " +
                        "           @CPF_CNPJ, " +
                        "           @GENERO," +
                        "           @NUMERO_RG," +
                        "           @ESTADO_CIVIL," +
                        "           @DATA_NASCIMENTO," +
                        "           @CEP," +
                        "           @ENDERECO," +
                        "           @NUMERO," +
                        "           @BAIRRO," +
                        "           @CIDADE," +
                        "           @UF," +
                        "           @NUMERO_CONTATO_1," +
                        "           @NUMERO_CONTATO_2," +
                        "           @EMAIL_CONTATO_1," +
                        "           @EMAIL_CONTATO_2," +
                        "           @OBSERVACOES," +
                        "           @SITUACAO_CADASTRAL" +
                        "       )";

                    string tipoCliente = PnlRadioCPFCNPJCadCliente.Controls.OfType<RadioButton>().FirstOrDefault(radio => radio.Checked).Text;
                    string generoCliente = PnlRadioGeneroCadCliente.Controls.OfType<RadioButton>().FirstOrDefault(radio => radio.Checked).Text;
                    string situacaoCadastral = chkBoxSituacaoCadastralCadCliente.Checked ? "Ativo" : "Inativo";


                    Cmd.Parameters.AddWithValue("@NOME", TxtBoxNomeCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@TIPO_PESSOA", tipoCliente);
                    Cmd.Parameters.AddWithValue("@CPF_CNPJ", TxtBoxCPFCNPJCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@GENERO", generoCliente);
                    Cmd.Parameters.AddWithValue("@NUMERO_RG", TxtBoxRGCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@ESTADO_CIVIL", CmbBoxEstadoCivilCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@DATA_NASCIMENTO", DtTimePckDataNascimentoCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@CEP", TxtBoxCEPCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@ENDERECO", TxtBoxEnderecoCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@NUMERO", TxtBoxNumeroCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@BAIRRO", TxtBoxBairroCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@CIDADE", TxtBoxCidadeCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@UF", CmbBoxUFCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@NUMERO_CONTATO_1", TxtBoxTelefone1CadCliente.Text);
                    Cmd.Parameters.AddWithValue("@NUMERO_CONTATO_2", TxtBoxTelefone1CadCliente.Text);
                    Cmd.Parameters.AddWithValue("@EMAIL_CONTATO_1", TxtBoxEmail1CadCliente.Text);
                    Cmd.Parameters.AddWithValue("@EMAIL_CONTATO_2", TxtBoxEmail1CadCliente.Text);
                    Cmd.Parameters.AddWithValue("@OBSERVACOES", TxtBoxObservacoesCadCliente.Text);
                    Cmd.Parameters.AddWithValue("@SITUACAO_CADASTRAL", situacaoCadastral);


                    Cmd.ExecuteNonQuery();
                }

                Conn.Close();

                MessageBox.Show("Cliente Cadastrado com Sucesso!", "Cliente Cadastrado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
