namespace CustomerManagement.WinForms.Common;

public interface IFormFactory
{
    TForm Create<TForm>()
        where TForm : Form;
}
