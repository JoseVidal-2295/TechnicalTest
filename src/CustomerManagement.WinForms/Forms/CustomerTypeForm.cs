using CustomerManagement.Application.CustomerTypes;
using CustomerManagement.Domain.Customers;
using CustomerManagement.WinForms.Common;
using CustomerManagement.WinForms.Rows;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.WinForms.Forms;

public partial class CustomerTypeForm : Form
{
    private const int DetailsTab = 1;
    private const int FilterAll = 0;

    private readonly CustomerTypeService _customerTypeService;
    private readonly ILogger<CustomerTypeForm> _logger;

    public CustomerTypeForm(CustomerTypeService customerTypeService, ILogger<CustomerTypeForm> logger)
    {
        _customerTypeService = customerTypeService;
        _logger = logger;

        InitializeComponent();
        dgShowData.ConfigureAsReadOnlyList();
    }

    private int? SelectedCustomerTypeId =>
        int.TryParse(textCustomerTypeId.Text, out var id) ? id : null;

    private async void CustomerTypeForm_Load(object? sender, EventArgs e)
    {
        cbFilter.SelectedIndex = FilterAll;
        await this.RunSafelyAsync(_logger, () => LoadGridAsync());
    }

    private async void btnSearch_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, SearchAsync);

    private async void tsSave_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, SaveAsync);

    private async void tsDelete_Click(object? sender, EventArgs e) =>
        await this.RunSafelyAsync(_logger, DeleteAsync);

    private void tsNew_Click(object? sender, EventArgs e)
    {
        ClearDetails();
        tabControl1.SelectedIndex = DetailsTab;
        textDescription.Focus();
    }

    private void tsClear_Click(object? sender, EventArgs e) => ClearDetails();

    private void dgShowData_DoubleClick(object? sender, EventArgs e)
    {
        var row = dgShowData.GetSelectedRow<CustomerTypeRow>();

        if (row is null)
        {
            return;
        }

        textCustomerTypeId.Text = row.Id.ToString();
        textDescription.Text = row.Description;
        tabControl1.SelectedIndex = DetailsTab;
    }

    private void textSearch_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (cbFilter.SelectedIndex != FilterAll)
        {
            InputFilters.AllowIntegerOnly(e);
        }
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
            Dialogs.ShowWarning(this, "Enter a numeric customer type ID.");
            return;
        }

        await LoadGridAsync(id);
    }

    private async Task SaveAsync()
    {
        if (SelectedCustomerTypeId is int id)
        {
            await _customerTypeService.UpdateAsync(id, textDescription.Text);
        }
        else
        {
            await _customerTypeService.CreateAsync(textDescription.Text);
        }

        Dialogs.ShowInfo(this, "Customer type saved successfully.");
        ClearDetails();
        await LoadGridAsync();
    }

    private async Task DeleteAsync()
    {
        if (SelectedCustomerTypeId is not int id)
        {
            Dialogs.ShowWarning(this, "Double-click a customer type in the search tab to select it first.");
            return;
        }

        if (!Dialogs.Confirm(this, "Do you want to delete the selected customer type?"))
        {
            return;
        }

        await _customerTypeService.DeleteAsync(id);

        Dialogs.ShowInfo(this, "Customer type deleted successfully.");
        ClearDetails();
        await LoadGridAsync();
    }

    private async Task LoadGridAsync(int? id = null)
    {
        IReadOnlyList<CustomerType> customerTypes;

        if (id is null)
        {
            customerTypes = await _customerTypeService.GetAllAsync();
        }
        else
        {
            customerTypes = [await _customerTypeService.GetByIdAsync(id.Value)];
        }

        dgShowData.DataSource = customerTypes.Select(CustomerTypeRow.From).ToList();
    }

    private void ClearDetails()
    {
        textCustomerTypeId.Clear();
        textDescription.Clear();
    }
}
