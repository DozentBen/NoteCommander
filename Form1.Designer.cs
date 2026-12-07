partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private void InitializeComponent()
    {
        this.Text = "NoteCommander";
        this.Width = 800;
        this.Height = 600;
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }
}
