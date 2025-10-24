using CadastroClientes.Application.Services;
using CadastroClientes.Domain.Interfaces;
using CadastroClientes.Infrastructure.Data;
using CadastroClientes.UI.Presenters;
using CadastroClientes.UI.Views;
using System;
using FormsApp = System.Windows.Forms.Application;

namespace CadastroClientes.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            
            FormsApp.EnableVisualStyles();
            FormsApp.SetCompatibleTextRenderingDefault(false);

            IClienteRepository repo = new ClienteRepository();
            ClienteService service = new(repo);
            FrmMenuClientes form = new();

            new MenuPresenter(form, service);

            FormsApp.Run(form);
        }
    }
}
