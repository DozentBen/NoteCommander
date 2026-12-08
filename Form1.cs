using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        enableTodoControls(false);
        checkBoxTodos.Checked = false;
    }

    private void checkBoxTodos_CheckedChanged(object sender, EventArgs e)
    {
        enableTodoControls(checkBoxTodos.Checked);
    }

    private void enableTodoControls(bool enable)
    {
        textBoxTodoTitle.Enabled = enable;
        checkedListBoxTodos.Enabled = enable;
        buttonAddTodo.Enabled = enable;
        buttonDeleteTodo.Enabled = enable;
    }

}