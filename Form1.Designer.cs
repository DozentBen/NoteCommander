partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private void InitializeComponent()
    {
        listView1 = new ListView();
        tableLayoutPanel1 = new TableLayoutPanel();
        label1 = new Label();
        textBox1 = new TextBox();
        label2 = new Label();
        richTextBox1 = new RichTextBox();
        checkedListBox1 = new CheckedListBox();
        checkBox1 = new CheckBox();
        textBox2 = new TextBox();
        button1 = new Button();
        button2 = new Button();
        button3 = new Button();
        button4 = new Button();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // listView1
        // 
        listView1.Location = new Point(12, 6);
        listView1.Name = "listView1";
        listView1.Size = new Size(213, 520);
        listView1.TabIndex = 0;
        listView1.UseCompatibleStateImageBehavior = false;
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Controls.Add(label1, 0, 0);
        tableLayoutPanel1.Controls.Add(textBox1, 1, 0);
        tableLayoutPanel1.Controls.Add(label2, 0, 1);
        tableLayoutPanel1.Controls.Add(richTextBox1, 1, 1);
        tableLayoutPanel1.Location = new Point(232, 7);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 19.2156868F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80.78432F));
        tableLayoutPanel1.Size = new Size(469, 255);
        tableLayoutPanel1.TabIndex = 1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(3, 0);
        label1.Name = "label1";
        label1.Size = new Size(44, 25);
        label1.TabIndex = 0;
        label1.Text = "Titel";
        // 
        // textBox1
        // 
        textBox1.Location = new Point(237, 3);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(229, 31);
        textBox1.TabIndex = 1;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(3, 49);
        label2.Name = "label2";
        label2.Size = new Size(54, 25);
        label2.TabIndex = 2;
        label2.Text = "Notiz";
        // 
        // richTextBox1
        // 
        richTextBox1.BorderStyle = BorderStyle.None;
        richTextBox1.Location = new Point(237, 52);
        richTextBox1.Name = "richTextBox1";
        richTextBox1.Size = new Size(229, 200);
        richTextBox1.TabIndex = 3;
        richTextBox1.Text = "";
        // 
        // checkedListBox1
        // 
        checkedListBox1.FormattingEnabled = true;
        checkedListBox1.Location = new Point(235, 354);
        checkedListBox1.Name = "checkedListBox1";
        checkedListBox1.Size = new Size(463, 116);
        checkedListBox1.TabIndex = 2;
        // 
        // checkBox1
        // 
        checkBox1.AutoSize = true;
        checkBox1.Location = new Point(235, 277);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new Size(121, 29);
        checkBox1.TabIndex = 3;
        checkBox1.Text = "checkBox1";
        checkBox1.UseVisualStyleBackColor = true;
        // 
        // textBox2
        // 
        textBox2.Location = new Point(235, 312);
        textBox2.Name = "textBox2";
        textBox2.Size = new Size(316, 31);
        textBox2.TabIndex = 4;
        // 
        // button1
        // 
        button1.Location = new Point(586, 310);
        button1.Name = "button1";
        button1.Size = new Size(112, 34);
        button1.TabIndex = 5;
        button1.Text = "button1";
        button1.UseVisualStyleBackColor = true;
        // 
        // button2
        // 
        button2.Location = new Point(586, 492);
        button2.Name = "button2";
        button2.Size = new Size(112, 34);
        button2.TabIndex = 6;
        button2.Text = "button2";
        button2.UseVisualStyleBackColor = true;
        // 
        // button3
        // 
        button3.Location = new Point(129, 539);
        button3.Name = "button3";
        button3.Size = new Size(96, 34);
        button3.TabIndex = 7;
        button3.Text = "button3";
        button3.UseVisualStyleBackColor = true;
        // 
        // button4
        // 
        button4.Location = new Point(11, 538);
        button4.Name = "button4";
        button4.Size = new Size(101, 34);
        button4.TabIndex = 8;
        button4.Text = "button4";
        button4.UseVisualStyleBackColor = true;
        // 
        // Form1
        // 
        ClientSize = new Size(713, 594);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(textBox2);
        Controls.Add(checkBox1);
        Controls.Add(checkedListBox1);
        Controls.Add(tableLayoutPanel1);
        Controls.Add(listView1);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NoteCommander";
        tableLayoutPanel1.ResumeLayout(false);
        tableLayoutPanel1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private ListView listView1;
    private TableLayoutPanel tableLayoutPanel1;
    private Label label1;
    private TextBox textBox1;
    private Label label2;
    private RichTextBox richTextBox1;
    private CheckedListBox checkedListBox1;
    private CheckBox checkBox1;
    private TextBox textBox2;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
}
