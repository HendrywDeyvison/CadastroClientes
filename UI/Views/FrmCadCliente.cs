using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Services;
using CadastroClientes.Domain.Interfaces;
using CadastroClientes.Domain.Models;
using CadastroClientes.Infrastructure.Data;
using CadastroClientes.Infrastructure.ExternalServices;
using CadastroClientes.UI.Presenters;
using CadastroClientes.UI.Views;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FormsApp = System.Windows.Forms.Application;

namespace CadastroClientes.UI
{
    public partial class FrmCadCliente : Form, IClienteView
    {

        static readonly string photoUserPath = Path.Combine(
            FormsApp.StartupPath,
            @"..\..\images\user");
        private byte[] imageBytes;

        public FrmCadCliente(string codigoCliente = "")
        {
            InitializeComponent();

            IClienteRepository repo = new ClienteRepository();
            ClienteService service = new(repo);

            new ClientePresenter(this, service);

            TxtBoxCodigoCadCliente.Text = codigoCliente;
        }

        private void FrmCadCliente_Load(object sender, EventArgs e)
        {
            if (TxtBoxCodigoCadCliente.TextLength > 0)
            {
                BuscarDadosCliente();
            }
        }

        private void FrmCadCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
                e.SuppressKeyPress = true;
            }
        }

        // START VIEW PROPS
        public string Id
        {
            get => TxtBoxCodigoCadCliente.Text;
            set => TxtBoxCodigoCadCliente.Text = value;
        }

        public string Nome
        {
            get => TxtBoxNomeCadCliente.Text;
            set => TxtBoxNomeCadCliente.Text = value;
        }

        public byte[] Foto
        {
            get
            {
                if (imageBytes == null && ImageCadCliente.Image != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        ImageCadCliente.Image.Save(ms, ImageCadCliente.Image.RawFormat);
                        imageBytes = ms.ToArray();
                    }
                }
                return imageBytes;
            }
            set
            {
                imageBytes = value;
                if (value != null)
                {
                    using (var ms = new MemoryStream(value))
                    {
                        ImageCadCliente.Image = Image.FromStream(ms);
                    }
                }
            }
        }

        public string CpfCnpj
        {
            get => TxtBoxCPFCNPJCadCliente.Text;
            set => TxtBoxCPFCNPJCadCliente.Text = value;
        }

        public string TipoPessoa
        {
            get => PnlRadioCPFCNPJCadCliente.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)?.Text;
            set
            {
                foreach (var rb in PnlRadioCPFCNPJCadCliente.Controls.OfType<RadioButton>())
                    rb.Checked = rb.Text == value;
            }
        }

        public string Genero
        {
            get => PnlRadioGeneroCadCliente.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)?.Text;
            set
            {
                foreach (var rb in PnlRadioGeneroCadCliente.Controls.OfType<RadioButton>())
                    rb.Checked = rb.Text == value;
            }
        }

        public string NumeroRg
        {
            get => TxtBoxRGCadCliente.Text;
            set => TxtBoxRGCadCliente.Text = value;
        }

        public string EstadoCivil
        {
            get => CmbBoxEstadoCivilCadCliente.Text;
            set => CmbBoxEstadoCivilCadCliente.Text = value;
        }

        public string DataNascimento
        {
            get => DtTimePckDataNascFundCadCliente.Text;
            set => DtTimePckDataNascFundCadCliente.Text = value;
        }

        public string Cep
        {
            get => TxtBoxCEPCadCliente.Text;
            set => TxtBoxCEPCadCliente.Text = value;
        }

        public string Endereco
        {
            get => TxtBoxEnderecoCadCliente.Text;
            set => TxtBoxEnderecoCadCliente.Text = value;
        }

        public string Numero
        {
            get => TxtBoxNumeroCadCliente.Text;
            set => TxtBoxNumeroCadCliente.Text = value;
        }

        public string Bairro
        {
            get => TxtBoxBairroCadCliente.Text;
            set => TxtBoxBairroCadCliente.Text = value;
        }

        public string Cidade
        {
            get => TxtBoxCidadeCadCliente.Text;
            set => TxtBoxCidadeCadCliente.Text = value;
        }

        public string Uf
        {
            get => CmbBoxUFCadCliente.Text;
            set => CmbBoxUFCadCliente.Text = value;
        }

        public string NumeroContato1
        {
            get => TxtBoxTelefone1CadCliente.Text;
            set => TxtBoxTelefone1CadCliente.Text = value;
        }

        public string NumeroContato2
        {
            get => TxtBoxTelefone1CadCliente.Text;
            set => TxtBoxTelefone1CadCliente.Text = value;
        }

        public string EmailContato1
        {
            get => TxtBoxEmail1CadCliente.Text;
            set => TxtBoxEmail1CadCliente.Text = value;
        }

        public string EmailContato2
        {
            get => TxtBoxEmail1CadCliente.Text;
            set => TxtBoxEmail1CadCliente.Text = value;
        }

        public string Observacoes
        {
            get => TxtBoxObservacoesCadCliente.Text;
            set => TxtBoxObservacoesCadCliente.Text = value;
        }

        public string SituacaoCadastral
        {
            get => chkBoxSituacaoCadastralCadCliente.Checked ? "Ativo" : "Inativo";
            set => chkBoxSituacaoCadastralCadCliente.Checked = value == "Ativo";
        }

        public event EventHandler SalvarCliente;

        public event EventHandler SalvarFotoCliente;

        public event EventHandler DeletarCliente;

        public event EventHandler BuscarCliente;

        public event EventHandler BuscarEnderecoCep;

        public event EventHandler BuscarDadosCnpj;

        // END VIEW PROPS

        public void LimparTodosOsCampos()
        {
            TxtBoxCodigoCadCliente.Text = "";
            TxtBoxNomeCadCliente.Text = "";
            RdBtnCPFCadCliente.Checked = true;

            // Gênero
            foreach (var radio in PnlRadioGeneroCadCliente.Controls.OfType<RadioButton>())
            {
                radio.Checked = false;
            }

            TxtBoxCPFCNPJCadCliente.Text = "";
            TxtBoxRGCadCliente.Text = "";
            CmbBoxEstadoCivilCadCliente.Text = "";
            DtTimePckDataNascFundCadCliente.Text = "";

            // Endereço
            TxtBoxCEPCadCliente.Text = "";
            TxtBoxEnderecoCadCliente.Text = "";
            TxtBoxNumeroCadCliente.Text = "";
            TxtBoxBairroCadCliente.Text = "";
            TxtBoxCidadeCadCliente.Text = "";
            CmbBoxUFCadCliente.Text = "";

            // Contatos
            TxtBoxTelefone1CadCliente.Text = "";
            TxtBoxTelefone1CadCliente.Text = "";
            TxtBoxEmail1CadCliente.Text = "";
            TxtBoxEmail1CadCliente.Text = "";

            // Observações e situação cadastral
            TxtBoxObservacoesCadCliente.Text = "";
            chkBoxSituacaoCadastralCadCliente.Checked = true;

            BtnSalvarCadCliente.Text = "Salvar";
        }

        public void PreencherCampos(ClienteDTO cliente)
        {
            if (cliente == null) return;

            Foto = cliente.Foto;

         /*   if (cliente.Foto != null) { 
                using (var ms = new MemoryStream())
                {
                    ImageCadCliente.Image = Image.FromStream(ms);
                }
            }*/

            // Informações básicas
            Id = cliente.Id.ToString();
            Nome = cliente.Nome;


            // Tipo de pessoa (CPF / CNPJ)
            TipoPessoa = cliente.TipoPessoa;

            // Gênero
            Genero = cliente.Genero;

            CpfCnpj = cliente.CpfCnpj;
            NumeroRg = cliente.NumeroRg;
            EstadoCivil = cliente.EstadoCivil;
            DataNascimento = cliente.DataNascimento;

            // Endereço
            Cep = cliente.Cep;
            Endereco = cliente.Endereco;
            Numero = cliente.Numero;
            Bairro = cliente.Bairro;
            Cidade = cliente.Cidade;
            Uf = cliente.Uf;

            // Contatos
            NumeroContato1= cliente.NumeroContato1;
            NumeroContato1 = cliente.NumeroContato2;
            EmailContato1 = cliente.EmailContato1;
            EmailContato1 = cliente.EmailContato2;

            // Observações e situação cadastral
            Observacoes = cliente.Observacoes;
            SituacaoCadastral = cliente.SituacaoCadastral;

            BtnSalvarCadCliente.Text = TxtBoxCodigoCadCliente.TextLength > 0 ? "Atualizar" : "Salvar";
        }

        public void PreencheDadosComCnpj(CnpjDTO dados)
        {
            // Informações básicas
            TxtBoxNomeCadCliente.Text = NormalizarTexto(dados.NomeFantasia);

            // Tipo de pessoa (CPF / CNPJ)
            RdBtnCNPJCadCliente.Checked = true;

            // Gênero
            foreach (var radio in PnlRadioGeneroCadCliente.Controls.OfType<RadioButton>())
            {
                radio.Checked = radio.Text == "Outros";
            }

            TxtBoxCPFCNPJCadCliente.Text = dados.Cnpj;
            DtTimePckDataNascFundCadCliente.Text = dados.DataInicioAtividade.ToString();

            // Endereço
            TxtBoxCEPCadCliente.Text = dados.Cep;
            TxtBoxEnderecoCadCliente.Text = NormalizarTexto(dados.Logradouro);
            TxtBoxNumeroCadCliente.Text = NormalizarTexto(dados.Numero);
            TxtBoxBairroCadCliente.Text = NormalizarTexto(dados.Bairro);
            TxtBoxCidadeCadCliente.Text = NormalizarTexto(dados.Municipio);

            foreach (var item in CmbBoxUFCadCliente.Items)
            {
                string estado = item.ToString();

                if (estado.Contains($"({dados.Uf})"))
                {
                    CmbBoxUFCadCliente.Text = estado;
                    break;
                }
            }

            // Contatos
            TxtBoxTelefone1CadCliente.Text = dados.DddTelefone1;
            TxtBoxEmail1CadCliente.Text = dados.Email;
        }

        public void PreencheEnderecoComCep(CepDTO dadosEndereco)
        {

            TxtBoxCEPCadCliente.Text = dadosEndereco.Cep;
            TxtBoxEnderecoCadCliente.Text = NormalizarTexto(dadosEndereco.Logradouro);
            TxtBoxBairroCadCliente.Text = NormalizarTexto(dadosEndereco.Bairro);
            TxtBoxCidadeCadCliente.Text = NormalizarTexto(dadosEndereco.Localidade);

            foreach (var item in CmbBoxUFCadCliente.Items)
            {
                string estado = item.ToString();
                if (estado.Contains($"({dadosEndereco.Uf})"))
                {
                    CmbBoxUFCadCliente.Text = estado;
                    break;
                }
            }
        }

        private void BuscarDadosCliente()
        {
            BuscarCliente?.Invoke(this, EventArgs.Empty);
        }

        private void BuscarEndereco()
        {
            BuscarEnderecoCep?.Invoke(this, EventArgs.Empty);
        }

        private void BuscarCnpj()
        {
            BuscarDadosCnpj?.Invoke(this, EventArgs.Empty);
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            TextInfo textNormalized = new CultureInfo("pt-BR", false).TextInfo;
            texto = Regex.Replace(texto.ToLower(), @"\s{2,}", " ");

            return textNormalized.ToTitleCase(texto);
        }

        private bool ValidarData(string data)
        {
            data = data.Trim();
            if (string.IsNullOrEmpty(data)) return false;

            try {
                Convert.ToDateTime(data);

                return true;
            }catch (Exception)
            {
                return false;
            }
        }

        private bool ValidarCampos()
        {

            if (string.IsNullOrWhiteSpace(Nome))
            {
                MessageBox.Show("O campo Nome é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxNomeCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(TipoPessoa))
            {
                MessageBox.Show("Selecione o Tipo de Pessoa.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(CpfCnpj))
            {
                MessageBox.Show("O campo CPF/CNPJ é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxCPFCNPJCadCliente.Focus();
                return false;
            }

            if ((TipoPessoa == "CPF" && CpfCnpj.Length != 11) || (TipoPessoa == "CNPJ" && CpfCnpj.Length != 14))
            {
                MessageBox.Show($"O {TipoPessoa} informado não é válido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxCPFCNPJCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Genero))
            {
                MessageBox.Show($"O campo Genero é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PnlRadioGeneroCadCliente.Focus();
                return false;
            }

            if (TipoPessoa == "CPF" && string.IsNullOrWhiteSpace(NumeroRg))
            {
                MessageBox.Show($"O campo RG é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxRGCadCliente.Focus();
                return false;
            }

            if (TipoPessoa == "CPF" && (string.IsNullOrWhiteSpace(EstadoCivil) || CmbBoxEstadoCivilCadCliente.SelectedIndex == -1))
            {
                MessageBox.Show($"O campo Estado Civil é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CmbBoxEstadoCivilCadCliente.Focus();
                CmbBoxEstadoCivilCadCliente.DroppedDown = true;
                return false;
            }

            if (!ValidarData(DtTimePckDataNascFundCadCliente?.Text))
            {
                string txtMsgData = TipoPessoa == "CPF" ? "Nascimento" : "Fundação";

                MessageBox.Show($"O campo Data {txtMsgData} é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DtTimePckDataNascFundCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Cep))
            {
                MessageBox.Show($"O campo CEP é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxCEPCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Endereco))
            {
                MessageBox.Show($"O campo Endereço é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxEnderecoCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Numero))
            {
                MessageBox.Show($"O campo Nº é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxNumeroCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Bairro))
            {
                MessageBox.Show($"O campo Bairro é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxBairroCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Cidade))
            {
                MessageBox.Show($"O campo Cidade é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxCidadeCadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Uf) || CmbBoxUFCadCliente.SelectedIndex == -1)
            {
                MessageBox.Show($"O campo Estado(UF) é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CmbBoxUFCadCliente.Focus();
                CmbBoxUFCadCliente.DroppedDown = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(NumeroContato1))
            {
                MessageBox.Show($"O campo Telefone é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxTelefone1CadCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailContato1))
            {
                MessageBox.Show($"O campo E-mail é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxEmail1CadCliente.Focus();
                return false;
            }

            return true;
        }

        public void MostrarMensagem(string msg)
        {
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void CloseForm()
        {
            Close();
        }


        // buttons

        private void BtnFecharCadCliente_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnNovoCadCliente_Click(object sender, EventArgs e)
        {

            var respQuestion = MessageBox.Show("Deseja Limpar Todos os Dados e Iniciar um Cadastro Novo?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respQuestion == DialogResult.Yes)
            {
                LimparTodosOsCampos();
            }
        }

        private void BtnSalvarCadCliente_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var respQuestion = MessageBox.Show("Deseja Salvar os Dados", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respQuestion == DialogResult.Yes) SalvarCliente?.Invoke(this, EventArgs.Empty);
            }

        }

        private void BtnAddmagemCadCliente_Click(object sender, EventArgs e)
        {
            string idCliente = TxtBoxCodigoCadCliente?.Text;

            if (string.IsNullOrWhiteSpace(idCliente))
            {
                MessageBox.Show("Salve os Dados do Cliente e tente novamente!", "Atenção", MessageBoxButtons.OK);

                TxtBoxNomeCadCliente.Focus();

                return;
            }

            OpenFileDialog InputFileBox = new()
            {
                Filter = "Arquivos de Imagem|*.jpg;*.jpeg;*.png;*.svg;*.gif;*.bpm"
            };

            if (InputFileBox.ShowDialog() == DialogResult.OK)
            {
                string FileName = InputFileBox.FileName;
                string ExtensionFile = Path.GetExtension(FileName).TrimStart('.');

                ImageCadCliente.Image = Image.FromFile(FileName);

                //imageBytes = File.ReadAllBytes(FileName);

                SalvarFotoCliente?.Invoke(this, EventArgs.Empty);

               // File.Copy(FileName, $"{photoUserPath}/{idCliente}.{ExtensionFile}");
            }

        }

        private void BtnRemoverImagemCadCliente_Click(object sender, EventArgs e)
        {
            string idCliente = TxtBoxCodigoCadCliente?.Text;
            string[] extensoes = { ".jpg", ".jpeg", ".png", ".svg", ".gif", ".bmp" };

            if (string.IsNullOrWhiteSpace(idCliente))
            {
                MessageBox.Show("Salve os Dados do Cliente e tente novamente!", "Atenção", MessageBoxButtons.OK);

                TxtBoxNomeCadCliente.Focus();

                return;
            }

            /*string arquivo = Directory
                .EnumerateFiles(photoUserPath, idCliente + "*", SearchOption.TopDirectoryOnly)
                .FirstOrDefault(f => extensoes.Contains(Path.GetExtension(f).ToLower())) ?? "";*/

            if ((ImageCadCliente.Image != null) && MessageBox.Show("Deseja Realmente Remover a Foto?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                ImageCadCliente.Image = Properties.Resources.avatar;

                //File.Delete(arquivo);

                SalvarFotoCliente?.Invoke(this, EventArgs.Empty);


            }

        }

        // eventos

        private void RdBtnCPFCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked)
            {
                TxtBoxCPFCNPJCadCliente.Mask = "000,000,000-00";
                TxtBoxCPFCNPJCadCliente.Focus();
                LbDataNascimentoCadCliente.Text = "Data Nascimento";
                TxtBoxRGCadCliente.Enabled = true;
                CmbBoxEstadoCivilCadCliente.Enabled = true;
                PnlRadioGeneroCadCliente.Controls
                 .OfType<RadioButton>()
                 .ToList()
                 .ForEach(radio => radio.Enabled = true);
            }
        }

        private void RdBtnCNPJCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked)
            {
                TxtBoxCPFCNPJCadCliente.Mask = "00,000,000/0000-00";
                TxtBoxCPFCNPJCadCliente.Focus();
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

        private void RdBtnGeneroMasculinoCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked) TxtBoxRGCadCliente.Focus();
        }

        private void RdBtnGeneroFemininoCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked) TxtBoxRGCadCliente.Focus();
        }

        private void RdBtnGeneroOutrosCadCliente_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton element = sender as RadioButton;

            if (element.Checked) TxtBoxRGCadCliente.Focus();
        }

        private void CmbBoxEstadoCivilCadCliente_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (RdBtnCPFCadCliente.Checked && CmbBoxEstadoCivilCadCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um item da lista");
                CmbBoxEstadoCivilCadCliente.DroppedDown = true;
                e.Cancel = true;
            }
        }

        private void CmbBoxUFCadCliente_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (CmbBoxUFCadCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um item da lista");
                CmbBoxUFCadCliente.DroppedDown = true;
                e.Cancel = true;
            }
        }

        private void TxtBoxTelefone1CadCliente_KeyUp(object sender, KeyEventArgs e)
        {

            if (!(sender is MaskedTextBox element)) return;
            if (e.KeyCode == Keys.Left || (element.Text.Length < 9 && e.KeyCode == Keys.Back)) return;

            string numeros = Regex.Replace(element.Text, @"\D", "");
            int cursorPosition = numeros.Length == 10 ? 14 : numeros.Length > 10 ? element.SelectionStart + 1 : element.SelectionStart;
            string novaMask = numeros.Length > 10 ? "(00) 0 0000-0000" : "(00) 0000-00000";

            element.Mask = novaMask;
            element.Text = numeros.Trim();


            element.SelectionStart = cursorPosition;
            element.SelectionLength = 0;
        }

        private void TxtBoxNomeCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxEnderecoCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxNumeroCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxBairroCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxCidadeCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxEmail1CadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = element?.Text.ToLower().Trim();
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxObservacoesCadCliente_TextChanged(object sender, EventArgs e)
        {
            TextBox element = sender as TextBox;

            element.Text = NormalizarTexto(element.Text);
            element.SelectionStart = element.Text.Length;
        }

        private void TxtBoxCPFCNPJCadCliente_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                string texto = txt?.Text;
                txt.Text = Regex.Replace(texto, @"\D", "");
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void TxtBoxRGCadCliente_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                string texto = txt?.Text;
                txt.Text = Regex.Replace(texto, @"\D", "");
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void TxtBoxCEPCadCliente_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                string texto = txt?.Text;
                txt.Text = Regex.Replace(texto, @"\D", "");
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void TxtBoxTelefone1CadCliente_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                string texto = txt?.Text;
                txt.Text = Regex.Replace(texto, @"\D", "");
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void TxtBoxCEPCadCliente_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            if (TxtBoxCEPCadCliente.Text.Length == 8)
            {
                BuscarEndereco();
            }
        }

        private void TxtBoxCPFCNPJCadCliente_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(TxtBoxCPFCNPJCadCliente.Text.Length == 14)
            {
                BuscarCnpj();
            }
        }
    }
}
