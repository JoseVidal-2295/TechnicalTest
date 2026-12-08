using CustomerManagement.Application.Customers;
using CustomerManagement.Application.CustomerTypes;
using CustomerManagement.Domain.Customers;
using CustomerManagement.WinForms.Common;
using CustomerManagement.WinForms.Rows;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.WinForms.Forms;

public partial class CustomerForm : Form
{
    private const int DetailsTab = 1;
    private const int FilterAll = 0;
    private const int StatusActive = 0;
    private const int StatusInactive = 1;

    private readonly CustomerService _customerService;
    private readonly CustomerTypeService _customerTypeService;
    private readonly ILogger<CustomerForm> _logger;

    public CustomerForm(
        CustomerService customerService,
        CustomerTypeService customerTypeService,
        ILogger<CustomerForm> logger)
    {
        _customerService = customerService;
        _customerTypeService = customerTypeService;
        _logger = logger;

        InitializeComponent();
        dgShowData.ConfigureAsReadOnlyList();
    }

    private int? SelectedCustomerId =>
        int.TryParse(textCustomerId.Text, out var id) ? id : null;

    private async void CustomerForm_Load(object? sender, EventArgs e)
    {
        cbFilter.SelectedIndex = FilterAll;

        await this.RunSafelyAsync(_logger, async () =>
        {
            await LoadCustomerTypesAsync();
            ClearDetails();
            await LoadGridAsync();
        });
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
        textCustomerName.Focus();
    }

    private void tsClear_Click(object? sender, EventArgs e) => ClearDetails();

    private void dgShowData_DoubleClick(object? sender, EventArgs e)
    {
        var row = dgShowData.GetSelectedRow<CustomerRow>();

        if (row is null)
        {
            return;
        }

        textCustomerId.Text = row.Id.ToString();
        textCustomerName.Text = row.Name;
        textAddress.Text = row.Address;
        cbCustomerType.SelectedValue = row.CustomerTypeId;
        cbStatus.SelectedIndex = row.IsActive ? StatusActive : StatusInactive;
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
            Dialogs.ShowWarning(this, "Enter a numeric customer ID.");
            return;
        }

        await LoadGridAsync(id);
    }

    private async Task SaveAsync()
    {
        var input = new CustomerInput(
            textCustomerName.Text,
            textAddress.Text,
            cbCustomerType.SelectedValue is int customerTypeId ? customerTypeId : 0,
            IsActive: cbStatus.SelectedIndex == StatusActive);

        if (SelectedCustomerId is int id)
        {
            await _customerService.UpdateAsync(id, input);
        }
        else
        {
            await _customerService.CreateAsync(input);
        }

        Dialogs.ShowInfo(this, "Customer saved successfully.");
        ClearDetails();
        await LoadGridAsync();
    }

    private async Task DeleteAsync()
    {
        if (SelectedCustomerId is not int id)
        {
            Dialogs.ShowWarning(this, "Double-click a customer in the search tab to select it first.");
            return;
        }

        if (!Dialogs.Confirm(this, "Do you want to delete the selected customer?"))
        {
            return;
        }

        await _customerService.DeleteAsync(id);

        Dialogs.ShowInfo(this, "Customer deleted successfully.");
        ClearDetails();
        await LoadGridAsync();
    }

    private async Task LoadCustomerTypesAsync()
    {
        var customerTypes = await _customerTypeService.GetAllAsync();

        cbCustomerType.DisplayMember = nameof(CustomerType.Description);
        cbCustomerType.ValueMember = nameof(CustomerType.Id);
        cbCustomerType.DataSource = customerTypes.ToList();
    }

    private async Task LoadGridAsync(int? id = null)
    {
        var customers = await _customerService.GetAllAsync();
        var rows = customers
            .Where(customer => id is null || customer.Id == id)
            .Select(CustomerRow.From)
            .ToList();

        if (id is not null && rows.Count == 0)
        {
            Dialogs.ShowWarning(this, $"No customer was found with ID {id}.");
        }

        dgShowData.DataSource = rows;
    }

    private void ClearDetails()
    {
        textCustomerId.Clear();
        textCustomerName.Clear();
        textAddress.Clear();
        cbStatus.SelectedIndex = StatusActive;
        cbCustomerType.SelectedIndex = cbCustomerType.Items.Count > 0 ? 0 : -1;
    }
}
