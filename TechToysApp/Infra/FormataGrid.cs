namespace TechToysApp.Infra
{
    /// <summary>Formata as colunas das grades (valores com 2 casas e datas no padrão brasileiro).</summary>
    public static class FormataGrid
    {
        public static void Aplicar(DataGridView grid)
        {
            foreach (DataGridViewColumn coluna in grid.Columns)
            {
                var tipo = Nullable.GetUnderlyingType(coluna.ValueType ?? typeof(object)) ?? coluna.ValueType;
                if (tipo == typeof(double) || tipo == typeof(decimal))
                {
                    coluna.DefaultCellStyle.Format = "#,##0.00##";
                    coluna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (tipo == typeof(DateTime))
                {
                    coluna.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }

            // "Descricao" é só o texto usado nos combos; não precisa aparecer na grade.
            if (grid.Columns["Descricao"] is DataGridViewColumn descricao)
                descricao.Visible = false;

            if (grid.Columns["Id"] is DataGridViewColumn id)
            {
                id.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                id.Width = 50;
            }
        }
    }
}
