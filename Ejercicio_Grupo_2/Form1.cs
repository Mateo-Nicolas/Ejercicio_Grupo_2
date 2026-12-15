namespace Ejercicio_Grupo_2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            txtEditor.Visible = true;
            txtEditor.Focus();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            txtEditor.Visible = false;

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {

        }
    }
}
