using System.Globalization;
using CustomerManagement.Application.Customers;
using CustomerManagement.Application.Invoicing;
using CustomerManagement.Domain.Customers;
using CustomerManagement.Domain.Invoicing;
using CustomerManagement.WinForms.Common;
using CustomerManagement.WinForms.Rows;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.WinForms.Forms;

public partial class InvoiceForm : Form
{
    private const int DetailsTab = 1;
    private const int FilterAll = 0;

    private readonly InvoiceService _invoiceService;
    private readonly CustomerService _customerService;
    private readonly ILogger<InvoiceForm> _logger;

    /// <summary>
    /// Lines of the invoice being created. Invoices are immutable once saved.
    /// </summary>
    private readonly List<InvoiceLineInput> _draftLines = [];

    public InvoiceForm(InvoiceService invoiceService, CustomerService customerService, ILogger<InvoiceForm> logger)
    {
        _invoiceService = invoiceService;
        _customerService = customerService;
        _logger = logger;

        InitializeComponent();
        dgShowData.ConfigureAsReadOnlyList();
        dgDetail.ConfigureAsReadOnlyList();
    }

    private bool IsEditingDraft => string.IsNullOrEmpty(textInvoiceId.Text);

    private async void InvoiceForm_Load(object? sender, EventArgs e)
    {
        cbFilter.SelectedIndex = FilterAll;
        cbTaxRate.DataSource = TaxRate.All.ToList();

        await this.RunSafelyAsync(_logger, async () =>
        {
            await LoadCustomersAsync();
            StartNewInvoice();
            await LoadGridAsync();
        });
    }

    private async void btnSearch_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, SearchAsync);

    private async void tsSave_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, SaveAsync);

    private async void tsDelete_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, DeleteAsync);

    private async void dgShowData_DoubleClick(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, OpenSelectedInvoiceAsync);

    private void tsNew_Click(object? sender, EventArgs e)
    {
        StartNewInvoice();
        tabControl1.SelectedIndex = DetailsTab;
    }

    private void tsClear_Click(object? sender, EventArgs e) => StartNewInvoice();

    private async void btnAdd_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, () =>
        {
            AddDraftLine();
            return Task.CompletedTask;
        });

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var index = dgDetail.CurrentRow?.Index ?? -1;

        if (!IsEditingDraft || index < 0 || index >= _draftLines.Count)
        {
            Dialogs.ShowWarning(this, "Select the line you want to remove.");
            return;
        }

        _draftLines.RemoveAt(index);
        RefreshDraft();
    }

    /// <summary>
    /// Moves the selected line back to the input fields so it can be corrected.
    /// </summary>
    private void dgDetail_DoubleClick(object? sender, EventArgs e)
    {
        var index = dgDetail.CurrentRow?.Index ?? -1;

        if (!IsEditingDraft || index < 0 || index >= _draftLines.Count)
        {
            return;
        }

        var line = _draftLines[index];
        textItemId.Text = line.ItemCode;
        textQty.Text = line.Quantity.ToString(CultureInfo.CurrentCulture);
        textPrice.Text = line.UnitPrice.ToString(CultureInfo.CurrentCulture);
        cbTaxRate.SelectedItem = line.TaxRate;

        _draftLines.RemoveAt(index);
        RefreshDraft();
    }

    private void textQty_KeyPress(object? sender, KeyPressEventArgs e) => InputFilters.AllowIntegerOnly(e);

    private void textPrice_KeyPress(object? sender, KeyPressEventArgs e) => InputFilters.AllowDecimalOnly(textPrice, e);

    private void textSearch_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (cbFilter.SelectedIndex != FilterAll)
        {
            InputFilters.AllowIntegerOnly(e);
        }
    }

    private void AddDraftLine()
    {
        if (!int.TryParse(textQty.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var quantity))
        {
            Dialogs.ShowWarning(this, "Enter a valid quantity.");
            return;
        }

        if (!decimal.TryParse(textPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var unitPrice))
        {
            Dialogs.ShowWarning(this, "Enter a valid unit price.");
            return;
        }

        if (cbTaxRate.SelectedItem is not TaxRate taxRate)
        {
            Dialogs.ShowWarning(this, "Select a tax rate.");
            return;
        }

        var input = new InvoiceLineInput(textItemId.Text, quantity, unitPrice, taxRate);

        // Building the line validates the input with the same rules used when saving.
        _ = ToLine(input);

        _draftLines.Add(input);
        RefreshDraft();
        ClearLineInputs();
    }

    private async Task SaveAsync()
    {
        if (!IsEditingDraft)
        {
            Dialogs.ShowWarning(this, "Saved invoices cannot be modified. Click New to create another invoice.");
            return;
        }

        if (cbCustomer.SelectedValue is not int customerId)
        {
            Dialogs.ShowWarning(this, "Select the customer to invoice.");
            return;
        }

        var invoiceId = await _invoiceService.CreateAsync(customerId, _draftLines);

        Dialogs.ShowInfo(this, $"Invoice {invoiceId} saved successfully.");
        await LoadGridAsync();
        await ShowInvoiceAsync(invoiceId);
    }

    private async Task DeleteAsync()
    {
        if (IsEditingDraft || !int.TryParse(textInvoiceId.Text, out var invoiceId))
        {
            Dialogs.ShowWarning(this, "Double-click an invoice in the search tab to select it first.");
            return;
        }

        if (!Dialogs.Confirm(this, $"Do you want to delete invoice {invoiceId}?"))
        {
            return;
        }

        await _invoiceService.DeleteAsync(invoiceId);

        Dialogs.ShowInfo(this, "Invoice deleted successfully.");
        StartNewInvoice();
        await LoadGridAsync();
    }

    private async Task SearchAsync()
    {
        if (cbFilter.SelectedIndex == FilterAll)
        {
            await LoadGridAsync();
            return;
        }

        if (!int.TryParse(textSearch.Text, out var id))
        {
            Dialogs.ShowWarning(this, "Enter a numeric invoice ID.");
            return;
        }

        var invoice = await _invoiceService.GetByIdAsync(id);
        dgShowData.DataSource = new List<InvoiceRow> { InvoiceRow.From(invoice) };
    }

    private async Task OpenSelectedInvoiceAsync()
    {
        var row = dgShowData.GetSelectedRow<InvoiceRow>();

        if (row is not null)
        {
            await ShowInvoiceAsync(row.Id);
        }
    }

    private async Task ShowInvoiceAsync(int invoiceId)
    {
        var invoice = await _invoiceService.GetByIdAsync(invoiceId);

        _draftLines.Clear();
        textInvoiceId.Text = invoice.Id.ToString(CultureInfo.CurrentCulture);
        cbCustomer.SelectedValue = invoice.CustomerId;
        dgDetail.DataSource = invoice.Lines.Select(InvoiceLineRow.From).ToList();
        ShowTotals(invoice.SubTotal, invoice.TaxTotal, invoice.Total);

        SetEditMode(false);
        tabControl1.SelectedIndex = DetailsTab;
    }

    private async Task LoadCustomersAsync()
    {
        var customers = await _customerService.GetAllAsync(activeOnly: true);

        cbCustomer.DisplayMember = nameof(Customer.Name);
        cbCustomer.ValueMember = nameof(Customer.Id);
        cbCustomer.DataSource = customers.ToList();
    }

    private async Task LoadGridAsync()
    {
        var invoices = await _invoiceService.GetAllAsync();
        dgShowData.DataSource = invoices.Select(InvoiceRow.From).ToList();
    }

    private void StartNewInvoice()
    {
        _draftLines.Clear();
        textInvoiceId.Clear();
        ClearLineInputs();
        RefreshDraft();
        SetEditMode(true);
    }

    private void RefreshDraft()
    {
        var lines = _draftLines.Select(ToLine).ToList();

        dgDetail.DataSource = lines.Select(InvoiceLineRow.From).ToList();
        ShowTotals(
            lines.Sum(line => line.SubTotal),
            lines.Sum(line => line.TaxAmount),
            lines.Sum(line => line.Total));
    }

    private void ShowTotals(decimal subTotal, decimal taxTotal, decimal total)
    {
        textSubTotal.Text = subTotal.ToString("N2", CultureInfo.CurrentCulture);
        textTaxTotal.Text = taxTotal.ToString("N2", CultureInfo.CurrentCulture);
        textTotal.Text = total.ToString("N2", CultureInfo.CurrentCulture);
    }

    private void ClearLineInputs()
    {
        textItemId.Clear();
        textQty.Clear();
        textPrice.Clear();

        if (cbTaxRate.Items.Count > 0)
        {
            cbTaxRate.SelectedIndex = 0;
        }

        textItemId.Focus();
    }

    private void SetEditMode(bool enabled)
    {
        btnAdd.Enabled = enabled;
        btnDelete.Enabled = enabled;
        tsSave.Enabled = enabled;
        tsDelete.Enabled = !enabled;
        cbCustomer.Enabled = enabled;
        cbTaxRate.Enabled = enabled;
        textItemId.ReadOnly = !enabled;
        textQty.ReadOnly = !enabled;
        textPrice.ReadOnly = !enabled;
    }

    private static InvoiceLine ToLine(InvoiceLineInput input) =>
        new(input.ItemCode, input.Quantity, input.UnitPrice, input.TaxRate);
}
