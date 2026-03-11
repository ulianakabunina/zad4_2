namespace zad4_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            Visitor v1 = new Visitor("Анна");
            Visitor v2 = new Visitor("Борис");
            Visitor v3 = new Visitor("Виктор");

            listBox1.Items.Add(v1.PrintInfo());
            listBox1.Items.Add(v2.PrintInfo());
            listBox1.Items.Add(v3.PrintInfo());

            listBox1.Items.Add("----------------");

            listBox1.Items.Add(Visitor.ShowTotalVisitors());
        }
    }
}
