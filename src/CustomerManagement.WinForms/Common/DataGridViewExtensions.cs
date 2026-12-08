namespace CustomerManagement.WinForms.Common;

internal static class DataGridViewExtensions
{
    public static void ConfigureAsReadOnlyList(this DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.DataBindingComplete += (_, _) => FormatMoneyColumns(grid);
    }

    public static TRow? GetSelectedRow<TRow>(this DataGridView grid)
        where TRow : class =>
        grid.CurrentRow?.DataBoundItem as TRow;

    private static void FormatMoneyColumns(DataGridView grid)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (column.ValueType == typeof(decimal))
            {
                column.DefaultCellStyle.Format = "N2";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
}
