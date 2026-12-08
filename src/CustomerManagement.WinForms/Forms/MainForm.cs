using CustomerManagement.WinForms.Common;

namespace CustomerManagement.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly IFormFactory _formFactory;

    public MainForm(IFormFactory formFactory)
    {
        _formFactory = formFactory;
        InitializeComponent();
    }

    private void miCustomerTypes_Click(object? sender, EventArgs e) => ShowChild<CustomerTypeForm>();

    private void miCustomers_Click(object? sender, EventArgs e) => ShowChild<CustomerForm>();

    private void tsInvoices_Click(object? sender, EventArgs e) => ShowChild<InvoiceForm>();

    /// <summary>
    /// Shows a single instance of the requested child window, reusing it if it is already open.
    /// </summary>
    private void ShowChild<TForm>()
        where TForm : Form
    {
        var existing = MdiChildren.OfType<TForm>().FirstOrDefault();

        if (existing is not null)
        {
            existing.WindowState = FormWindowState.Normal;
            existing.Activate();
            return;
        }

        var child = _formFactory.Create<TForm>();
        child.MdiParent = this;
        child.Show();
    }
}
