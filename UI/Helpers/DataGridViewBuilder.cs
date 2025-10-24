using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CadastroClientes.UI.Helpers
{
    public class DataGridViewBuilder<T>
    {
        private readonly DataGridView _grid;
        private readonly List<ColumnConfig> _columns = new();
        private readonly IEnumerable<T> _data;
        private readonly bool _stOrder;

        public DataGridViewBuilder(DataGridView grid, IEnumerable<T> data, bool stOrder)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _data = data.ToList();
            _stOrder = stOrder;
        }

        public enum TypeColumnEnum
        {
            txt,
            date,
            dateTime,
            image,
            checkbox
        }

        private class ColumnConfig
        {
            public TypeColumnEnum TypeColumn { get; set; }
            public string PropertyName { get; set; }
            public string HeaderText { get; set; }
            public int? Width { get; set; }
            public Func<object, string> Formatter { get; set; }
        }

        // ======== MÉTODOS DE ADIÇÃO DE COLUNAS ========
        public DataGridViewBuilder<T> AddTextColumn(string propertyName)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName });
            return this;
        }

        public DataGridViewBuilder<T> AddTextColumn(string propertyName, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddTextColumn(string propertyName, string headerText)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName, HeaderText = headerText });
            return this;
        }

        public DataGridViewBuilder<T> AddTextColumn(string propertyName, string headerText, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName, HeaderText = headerText, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddTextColumn(string propertyName, string headerText, int width, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName, HeaderText = headerText, Width = width, Formatter = formatter });
            return this;
        }

        public DataGridViewBuilder<T> AddTextColumn(string propertyName, string headerText, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.txt, PropertyName = propertyName, HeaderText = headerText, Formatter = formatter });
            return this;
        }

        // Coluna Tipo IMAGE
        public DataGridViewBuilder<T> AddImageColumn(string propertyName)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName });
            return this;
        }

        public DataGridViewBuilder<T> AddImageColumn(string propertyName, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddImageColumn(string propertyName, string headerText)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName, HeaderText = headerText });
            return this;
        }

        public DataGridViewBuilder<T> AddImageColumn(string propertyName, string headerText, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName, HeaderText = headerText, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddImageColumn(string propertyName, string headerText, int width, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName, HeaderText = headerText, Width = width, Formatter = formatter });
            return this;
        }

        public DataGridViewBuilder<T> AddImageColumn(string propertyName, string headerText, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.image, PropertyName = propertyName, HeaderText = headerText, Formatter = formatter });
            return this;
        }

        // Coluna Tipo CHECKBOX
        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName });
            return this;
        }

        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName, string headerText)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName, HeaderText = headerText });
            return this;
        }

        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName, string headerText, int width)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName, HeaderText = headerText, Width = width });
            return this;
        }

        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName, string headerText, int width, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName, HeaderText = headerText, Width = width, Formatter = formatter });
            return this;
        }

        public DataGridViewBuilder<T> AddCheckboxColumn(string propertyName, string headerText, Func<object, string> formatter)
        {
            _columns.Add(new ColumnConfig { TypeColumn = TypeColumnEnum.checkbox, PropertyName = propertyName, HeaderText = headerText, Formatter = formatter });
            return this;
        }

        // ======== MÉTODO PRINCIPAL ========
        public void Init()
        {
            PopularGrid();
        }

        // ======== CONVERTE LISTA PARA BINDINGSOURCE ========
        private BindingSource ConverterToBindingSource(IEnumerable<T> lista)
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

            return new BindingSource { DataSource = dt };
        }

        // ======== CONFIGURAÇÕES BÁSICAS DO GRID ========
        private void ConfigurarBase()
        {
            _grid.AutoGenerateColumns = true;
            _grid.Columns.Clear();
            _grid.AllowUserToAddRows = false;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;
            _grid.GridColor = SystemColors.ActiveCaption;
            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                BackColor = SystemColors.ActiveCaption,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.Black
            };
        }

        // ======== POPULA O GRID ========
        public void PopularGrid()
        {
            ConfigurarBase();

            foreach (var col in _columns)
            {
                DataGridViewColumn column;

                switch (col.TypeColumn)
                {
                    case TypeColumnEnum.image:
                        column = new DataGridViewImageColumn
                        {
                            DataPropertyName = col.PropertyName,
                            HeaderText = col.HeaderText ?? col.PropertyName,
                            Name = col.PropertyName,
                            ImageLayout = DataGridViewImageCellLayout.Zoom,
                            ReadOnly = true,
                            SortMode = DataGridViewColumnSortMode.Automatic
                        };
                        break;

                    case TypeColumnEnum.checkbox:
                        column = new DataGridViewCheckBoxColumn
                        {
                            DataPropertyName = col.PropertyName,
                            HeaderText = col.HeaderText ?? col.PropertyName,
                            Name = col.PropertyName,
                            ReadOnly = true,
                            SortMode = DataGridViewColumnSortMode.Automatic
                        };
                        break;

                    case TypeColumnEnum.date:
                    case TypeColumnEnum.dateTime:
                    case TypeColumnEnum.txt:
                    default:
                        column = new DataGridViewTextBoxColumn
                        {
                            DataPropertyName = col.PropertyName,
                            HeaderText = col.HeaderText ?? col.PropertyName,
                            Name = col.PropertyName,
                            ReadOnly = true,
                            DefaultCellStyle = { Padding = new Padding(5, 0, 0, 0) },
                            SortMode = DataGridViewColumnSortMode.Automatic
                        };
                        break;
                }

                if (col.Width.HasValue)
                {
                    column.Width = col.Width.Value;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                // Formatação customizada
                if (col.Formatter != null)
                {
                    _grid.CellFormatting += (s, e) =>
                    {
                        if (_grid.Columns[e.ColumnIndex].DataPropertyName == col.PropertyName)
                        {
                            var value = e.Value;
                            e.Value = value != null ? col.Formatter(value) : string.Empty;
                            e.FormattingApplied = true;
                        }
                    };
                }

                _grid.Columns.Add(column);
            }

            // Define a fonte de dados
            if (_stOrder)
            {
                _grid.DataSource = ConverterToBindingSource(_data);
            }
            else
            {
                _grid.DataSource = _data.ToList();
            }
        }
    }
}
