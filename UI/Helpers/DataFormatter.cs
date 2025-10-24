using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CadastroClientes.UI.Helpers
{
    /// <summary>
    /// Utilitário de formatação de dados comuns: datas, horas, CPF, CNPJ, CPF/CNPJ, telefone/celular.
    /// </summary>
    public static class DataFormatter
    {
        /// <summary>Formata apenas a data: dd/MM/yyyy</summary>
        public static string ToDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return DateTime.TryParse(value, out var dt)
                ? dt.ToString("dd/MM/yyyy")
                : value;
        }

        /// <summary>Formata data e hora: dd/MM/yyyy HH:mm:ss</summary>
        public static string ToDateTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return DateTime.TryParse(value, out var dt)
                ? dt.ToString("dd/MM/yyyy HH:mm:ss")
                : value;
        }

        /// <summary>Formata CPF (000.000.000-00)</summary>
        public static string ToCpf(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            value = ExtractDigits(value);
            return value.Length == 11
                ? Convert.ToUInt64(value).ToString(@"000\.000\.000\-00")
                : value;
        }

        /// <summary>Formata CNPJ (00.000.000/0000-00)</summary>
        public static string ToCnpj(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            value = ExtractDigits(value);
            return value.Length == 14
                ? Convert.ToUInt64(value).ToString(@"00\.000\.000\/0000\-00")
                : value;
        }

        /// <summary>Formata RG automaticamente</summary>
        public static string ToRg(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            value = ExtractDigits(value);
            return value.Length == 7
                ? Convert.ToUInt64(value).ToString(@"0\.000\.000")
                : value;
        }

        /// <summary>Formata RG automaticamente</summary>
        public static string ToCep(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            value = ExtractDigits(value);
            return value.Length == 8
                ? Convert.ToUInt64(value).ToString(@"00\.000\-000")
                : value + " Erro";
        }

        /// <summary>Formata CPF ou CNPJ automaticamente</summary>
        public static string ToCpfOrCnpj(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var digits = ExtractDigits(value);
            return digits.Length == 11 ? ToCpf(digits) :
                   digits.Length == 14 ? ToCnpj(digits) :
                   value + " Erro";
        }

        /// <summary>Formata telefone ou celular automaticamente</summary>
        public static string ToPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            var digits = ExtractDigits(value);

            if (digits.Length == 10)
                return Convert.ToUInt64(digits).ToString(@"\(00\) 0000\-0000"); // telefone fixo
            else if (digits.Length == 11)
                return Convert.ToUInt64(digits).ToString(@"\(00\) 0 0000\-0000"); // celular
            else
                return value;
        }

        /// <summary>Remove todos os caracteres que não sejam dígitos</summary>
        private static string ExtractDigits(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : Regex.Replace(value, @"[^\d]", "");
        }
    }
}
