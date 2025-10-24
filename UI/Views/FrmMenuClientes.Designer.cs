namespace CadastroClientes.UI.Views
{
    partial class FrmMenuClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuClientes));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GrpBxAcoes = new System.Windows.Forms.GroupBox();
            this.BtnFichaCadastral = new System.Windows.Forms.Button();
            this.BtnRelatorioCliente = new System.Windows.Forms.Button();
            this.BtnEditar = new System.Windows.Forms.Button();
            this.BtnAdd = new System.Windows.Forms.Button();
            this.DgListaClientes = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.PesqDataNascFund = new System.Windows.Forms.MaskedTextBox();
            this.PesqEstadoCivil = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.PesqEndereco = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.PesqNomeCpfCnpj = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.PesqCod = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PesqGenero = new System.Windows.Forms.ComboBox();
            this.LblTotalLocalizado = new System.Windows.Forms.Label();
            this.LblTotalAtivo = new System.Windows.Forms.Label();
            this.LblTotalInativo = new System.Windows.Forms.Label();
            this.LblAvisoTabela = new System.Windows.Forms.Label();
            this.rpFichaCadastral = new Microsoft.Reporting.WinForms.ReportViewer();
            this.rpRelatorioClientes = new Microsoft.Reporting.WinForms.ReportViewer();
            this.GrpBxAcoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgListaClientes)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpBxAcoes
            // 
            this.GrpBxAcoes.BackColor = System.Drawing.Color.Transparent;
            this.GrpBxAcoes.Controls.Add(this.BtnFichaCadastral);
            this.GrpBxAcoes.Controls.Add(this.BtnRelatorioCliente);
            this.GrpBxAcoes.Controls.Add(this.BtnEditar);
            this.GrpBxAcoes.Controls.Add(this.BtnAdd);
            this.GrpBxAcoes.ForeColor = System.Drawing.Color.Silver;
            this.GrpBxAcoes.Location = new System.Drawing.Point(12, 12);
            this.GrpBxAcoes.Name = "GrpBxAcoes";
            this.GrpBxAcoes.Size = new System.Drawing.Size(223, 91);
            this.GrpBxAcoes.TabIndex = 0;
            this.GrpBxAcoes.TabStop = false;
            this.GrpBxAcoes.Text = "Ações";
            // 
            // BtnFichaCadastral
            // 
            this.BtnFichaCadastral.BackColor = System.Drawing.Color.Transparent;
            this.BtnFichaCadastral.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnFichaCadastral.BackgroundImage")));
            this.BtnFichaCadastral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnFichaCadastral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnFichaCadastral.Enabled = false;
            this.BtnFichaCadastral.FlatAppearance.BorderSize = 0;
            this.BtnFichaCadastral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnFichaCadastral.Location = new System.Drawing.Point(168, 32);
            this.BtnFichaCadastral.Name = "BtnFichaCadastral";
            this.BtnFichaCadastral.Size = new System.Drawing.Size(48, 48);
            this.BtnFichaCadastral.TabIndex = 1;
            this.BtnFichaCadastral.UseVisualStyleBackColor = false;
            this.BtnFichaCadastral.Click += new System.EventHandler(this.BtnFichaCadastral_Click);
            // 
            // BtnRelatorioCliente
            // 
            this.BtnRelatorioCliente.BackColor = System.Drawing.Color.Transparent;
            this.BtnRelatorioCliente.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnRelatorioCliente.BackgroundImage")));
            this.BtnRelatorioCliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnRelatorioCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRelatorioCliente.FlatAppearance.BorderSize = 0;
            this.BtnRelatorioCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRelatorioCliente.Location = new System.Drawing.Point(114, 32);
            this.BtnRelatorioCliente.Name = "BtnRelatorioCliente";
            this.BtnRelatorioCliente.Size = new System.Drawing.Size(48, 48);
            this.BtnRelatorioCliente.TabIndex = 1;
            this.BtnRelatorioCliente.UseVisualStyleBackColor = false;
            this.BtnRelatorioCliente.Click += new System.EventHandler(this.BtnRelatorioCliente_Click);
            // 
            // BtnEditar
            // 
            this.BtnEditar.BackColor = System.Drawing.Color.Transparent;
            this.BtnEditar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnEditar.BackgroundImage")));
            this.BtnEditar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEditar.Enabled = false;
            this.BtnEditar.FlatAppearance.BorderSize = 0;
            this.BtnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditar.Location = new System.Drawing.Point(60, 32);
            this.BtnEditar.Name = "BtnEditar";
            this.BtnEditar.Size = new System.Drawing.Size(48, 48);
            this.BtnEditar.TabIndex = 1;
            this.BtnEditar.UseVisualStyleBackColor = false;
            this.BtnEditar.Click += new System.EventHandler(this.BtnEditar_Click);
            // 
            // BtnAdd
            // 
            this.BtnAdd.BackColor = System.Drawing.Color.Transparent;
            this.BtnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnAdd.BackgroundImage")));
            this.BtnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAdd.FlatAppearance.BorderSize = 0;
            this.BtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAdd.Location = new System.Drawing.Point(6, 32);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(48, 48);
            this.BtnAdd.TabIndex = 1;
            this.BtnAdd.UseVisualStyleBackColor = false;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // DgListaClientes
            // 
            this.DgListaClientes.AllowUserToAddRows = false;
            this.DgListaClientes.AllowUserToDeleteRows = false;
            this.DgListaClientes.AllowUserToOrderColumns = true;
            this.DgListaClientes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.AliceBlue;
            this.DgListaClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DgListaClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DgListaClientes.BackgroundColor = System.Drawing.Color.Azure;
            this.DgListaClientes.ColumnHeadersHeight = 30;
            this.DgListaClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgListaClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DgListaClientes.EnableHeadersVisualStyles = false;
            this.DgListaClientes.Location = new System.Drawing.Point(12, 120);
            this.DgListaClientes.Name = "DgListaClientes";
            this.DgListaClientes.ReadOnly = true;
            this.DgListaClientes.RowHeadersWidth = 30;
            this.DgListaClientes.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DgListaClientes.RowTemplate.Height = 28;
            this.DgListaClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgListaClientes.Size = new System.Drawing.Size(1234, 521);
            this.DgListaClientes.TabIndex = 1;
            this.DgListaClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgListaClientes_CellClick);
            this.DgListaClientes.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgListaClientes_CellMouseDoubleClick);
            this.DgListaClientes.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgListaClientes_CellMouseEnter);
            this.DgListaClientes.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgListaClientes_CellMouseLeave);
            this.DgListaClientes.Sorted += new System.EventHandler(this.DgListaClientes_Sorted);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.PesqDataNascFund);
            this.groupBox1.Controls.Add(this.PesqEstadoCivil);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.PesqEndereco);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.PesqNomeCpfCnpj);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.PesqCod);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.PesqGenero);
            this.groupBox1.ForeColor = System.Drawing.Color.Silver;
            this.groupBox1.Location = new System.Drawing.Point(241, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1005, 91);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Opções de Consulta";
            // 
            // PesqDataNascFund
            // 
            this.PesqDataNascFund.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqDataNascFund.HidePromptOnLeave = true;
            this.PesqDataNascFund.Location = new System.Drawing.Point(847, 47);
            this.PesqDataNascFund.Mask = "00/00/0000";
            this.PesqDataNascFund.Name = "PesqDataNascFund";
            this.PesqDataNascFund.Size = new System.Drawing.Size(132, 33);
            this.PesqDataNascFund.TabIndex = 5;
            this.PesqDataNascFund.TextChanged += new System.EventHandler(this.PesqDataNascFund_TextChanged);
            // 
            // PesqEstadoCivil
            // 
            this.PesqEstadoCivil.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.PesqEstadoCivil.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.PesqEstadoCivil.DropDownHeight = 120;
            this.PesqEstadoCivil.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqEstadoCivil.FormattingEnabled = true;
            this.PesqEstadoCivil.IntegralHeight = false;
            this.PesqEstadoCivil.ItemHeight = 26;
            this.PesqEstadoCivil.Items.AddRange(new object[] {
            "Todos",
            "Solteiro(a)",
            "Casado(a)",
            "União Estável",
            "Divorciado(a)",
            "Separado(a)",
            "Viúvo(a)"});
            this.PesqEstadoCivil.Location = new System.Drawing.Point(464, 47);
            this.PesqEstadoCivil.Name = "PesqEstadoCivil";
            this.PesqEstadoCivil.Size = new System.Drawing.Size(189, 34);
            this.PesqEstadoCivil.TabIndex = 3;
            this.PesqEstadoCivil.Text = "Todos";
            this.PesqEstadoCivil.SelectedIndexChanged += new System.EventHandler(this.CmbBoxEstadoCivilCadCliente_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.SteelBlue;
            this.label3.Location = new System.Drawing.Point(459, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 26);
            this.label3.TabIndex = 20;
            this.label3.Text = "Estado Civil";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.Color.SteelBlue;
            this.label6.Location = new System.Drawing.Point(300, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 26);
            this.label6.TabIndex = 20;
            this.label6.Text = "Genero";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Consolas", 11F);
            this.label5.ForeColor = System.Drawing.Color.SteelBlue;
            this.label5.Location = new System.Drawing.Point(842, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 26);
            this.label5.TabIndex = 18;
            this.label5.Text = "Data Nasc/Fund";
            // 
            // PesqEndereco
            // 
            this.PesqEndereco.Font = new System.Drawing.Font("Consolas", 11F);
            this.PesqEndereco.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqEndereco.Location = new System.Drawing.Point(659, 47);
            this.PesqEndereco.Name = "PesqEndereco";
            this.PesqEndereco.Size = new System.Drawing.Size(177, 33);
            this.PesqEndereco.TabIndex = 4;
            this.PesqEndereco.TabStop = false;
            this.PesqEndereco.TextChanged += new System.EventHandler(this.PesqNomeCpfCnpj_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Consolas", 11F);
            this.label4.ForeColor = System.Drawing.Color.SteelBlue;
            this.label4.Location = new System.Drawing.Point(654, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 26);
            this.label4.TabIndex = 18;
            this.label4.Text = "Endereços Gerais";
            // 
            // PesqNomeCpfCnpj
            // 
            this.PesqNomeCpfCnpj.Font = new System.Drawing.Font("Consolas", 11F);
            this.PesqNomeCpfCnpj.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqNomeCpfCnpj.Location = new System.Drawing.Point(95, 47);
            this.PesqNomeCpfCnpj.Name = "PesqNomeCpfCnpj";
            this.PesqNomeCpfCnpj.Size = new System.Drawing.Size(204, 33);
            this.PesqNomeCpfCnpj.TabIndex = 1;
            this.PesqNomeCpfCnpj.TabStop = false;
            this.PesqNomeCpfCnpj.TextChanged += new System.EventHandler(this.PesqNomeCpfCnpj_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Consolas", 11F);
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(95, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 26);
            this.label2.TabIndex = 18;
            this.label2.Text = "Nome/CPF ou CNPJ";
            // 
            // PesqCod
            // 
            this.PesqCod.Font = new System.Drawing.Font("Consolas", 11F);
            this.PesqCod.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqCod.Location = new System.Drawing.Point(6, 47);
            this.PesqCod.Name = "PesqCod";
            this.PesqCod.Size = new System.Drawing.Size(83, 33);
            this.PesqCod.TabIndex = 0;
            this.PesqCod.TabStop = false;
            this.PesqCod.TextChanged += new System.EventHandler(this.PesqCod_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Consolas", 11F);
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 26);
            this.label1.TabIndex = 18;
            this.label1.Text = "Código";
            // 
            // PesqGenero
            // 
            this.PesqGenero.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.PesqGenero.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.PesqGenero.DropDownHeight = 120;
            this.PesqGenero.ForeColor = System.Drawing.Color.SteelBlue;
            this.PesqGenero.FormattingEnabled = true;
            this.PesqGenero.IntegralHeight = false;
            this.PesqGenero.ItemHeight = 26;
            this.PesqGenero.Items.AddRange(new object[] {
            "Todos",
            "Masculino",
            "Feminino",
            "Outros"});
            this.PesqGenero.Location = new System.Drawing.Point(305, 47);
            this.PesqGenero.Name = "PesqGenero";
            this.PesqGenero.Size = new System.Drawing.Size(153, 34);
            this.PesqGenero.TabIndex = 2;
            this.PesqGenero.Text = "Todos";
            this.PesqGenero.SelectedIndexChanged += new System.EventHandler(this.CmbBoxEstadoCivilCadCliente_SelectedIndexChanged);
            // 
            // LblTotalLocalizado
            // 
            this.LblTotalLocalizado.AutoSize = true;
            this.LblTotalLocalizado.BackColor = System.Drawing.Color.Transparent;
            this.LblTotalLocalizado.Font = new System.Drawing.Font("Consolas", 11F);
            this.LblTotalLocalizado.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblTotalLocalizado.Location = new System.Drawing.Point(90, 644);
            this.LblTotalLocalizado.Name = "LblTotalLocalizado";
            this.LblTotalLocalizado.Size = new System.Drawing.Size(240, 26);
            this.LblTotalLocalizado.TabIndex = 18;
            this.LblTotalLocalizado.Text = "Total Localizado: 0";
            // 
            // LblTotalAtivo
            // 
            this.LblTotalAtivo.AutoSize = true;
            this.LblTotalAtivo.BackColor = System.Drawing.Color.Transparent;
            this.LblTotalAtivo.Font = new System.Drawing.Font("Consolas", 11F);
            this.LblTotalAtivo.ForeColor = System.Drawing.Color.ForestGreen;
            this.LblTotalAtivo.Location = new System.Drawing.Point(541, 644);
            this.LblTotalAtivo.Name = "LblTotalAtivo";
            this.LblTotalAtivo.Size = new System.Drawing.Size(180, 26);
            this.LblTotalAtivo.TabIndex = 18;
            this.LblTotalAtivo.Text = "Total Ativo: 0";
            // 
            // LblTotalInativo
            // 
            this.LblTotalInativo.AutoSize = true;
            this.LblTotalInativo.BackColor = System.Drawing.Color.Transparent;
            this.LblTotalInativo.Font = new System.Drawing.Font("Consolas", 11F);
            this.LblTotalInativo.ForeColor = System.Drawing.Color.Crimson;
            this.LblTotalInativo.Location = new System.Drawing.Point(1016, 644);
            this.LblTotalInativo.Name = "LblTotalInativo";
            this.LblTotalInativo.Size = new System.Drawing.Size(204, 26);
            this.LblTotalInativo.TabIndex = 18;
            this.LblTotalInativo.Text = "Total Inativo: 0";
            // 
            // LblAvisoTabela
            // 
            this.LblAvisoTabela.BackColor = System.Drawing.Color.Azure;
            this.LblAvisoTabela.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblAvisoTabela.Font = new System.Drawing.Font("Consolas", 20F);
            this.LblAvisoTabela.Location = new System.Drawing.Point(12, 149);
            this.LblAvisoTabela.Name = "LblAvisoTabela";
            this.LblAvisoTabela.Size = new System.Drawing.Size(1234, 492);
            this.LblAvisoTabela.TabIndex = 19;
            this.LblAvisoTabela.Text = "Nada Encontrado...";
            this.LblAvisoTabela.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblAvisoTabela.Visible = false;
            // 
            // rpFichaCadastral
            // 
            this.rpFichaCadastral.LocalReport.EnableExternalImages = true;
            this.rpFichaCadastral.LocalReport.ReportEmbeddedResource = "CadastroClientes.Reports.FichaCadastral.rdlc";
            this.rpFichaCadastral.Location = new System.Drawing.Point(18, 120);
            this.rpFichaCadastral.Name = "rpFichaCadastral";
            this.rpFichaCadastral.ServerReport.BearerToken = null;
            this.rpFichaCadastral.Size = new System.Drawing.Size(141, 164);
            this.rpFichaCadastral.TabIndex = 20;
            this.rpFichaCadastral.Visible = false;
            // 
            // rpRelatorioClientes
            // 
            this.rpRelatorioClientes.DocumentMapWidth = 31;
            this.rpRelatorioClientes.LocalReport.ReportEmbeddedResource = "CadastroClientes.Reports.Reports.RelatorioClientes.rdlc";
            this.rpRelatorioClientes.Location = new System.Drawing.Point(165, 120);
            this.rpRelatorioClientes.Name = "rpRelatorioClientes";
            this.rpRelatorioClientes.ServerReport.BearerToken = null;
            this.rpRelatorioClientes.Size = new System.Drawing.Size(155, 164);
            this.rpRelatorioClientes.TabIndex = 21;
            this.rpRelatorioClientes.Visible = false;
            // 
            // FrmMenuClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CadastroClientes.Properties.Resources.Gradient;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1258, 724);
            this.Controls.Add(this.rpRelatorioClientes);
            this.Controls.Add(this.rpFichaCadastral);
            this.Controls.Add(this.LblAvisoTabela);
            this.Controls.Add(this.DgListaClientes);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GrpBxAcoes);
            this.Controls.Add(this.LblTotalInativo);
            this.Controls.Add(this.LblTotalAtivo);
            this.Controls.Add(this.LblTotalLocalizado);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Consolas", 11F);
            this.ForeColor = System.Drawing.Color.SteelBlue;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMenuClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Clientes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMenuClientes_Load);
            this.GrpBxAcoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgListaClientes)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpBxAcoes;
        private System.Windows.Forms.Button BtnAdd;
        private System.Windows.Forms.Button BtnFichaCadastral;
        private System.Windows.Forms.Button BtnRelatorioCliente;
        private System.Windows.Forms.Button BtnEditar;
        private System.Windows.Forms.DataGridView DgListaClientes;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.TextBox PesqCod;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox PesqNomeCpfCnpj;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox PesqGenero;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox PesqEstadoCivil;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox PesqEndereco;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox PesqDataNascFund;
        private System.Windows.Forms.Label LblTotalLocalizado;
        private System.Windows.Forms.Label LblTotalAtivo;
        private System.Windows.Forms.Label LblTotalInativo;
        private System.Windows.Forms.Label LblAvisoTabela;
        private Microsoft.Reporting.WinForms.ReportViewer rpFichaCadastral;
        private Microsoft.Reporting.WinForms.ReportViewer rpRelatorioClientes;
    }
}