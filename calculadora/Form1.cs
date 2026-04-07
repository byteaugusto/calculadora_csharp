namespace Calculadora
{
    public partial class frmCalculadora : Form
    {
        public frmCalculadora()
        {
            InitializeComponent();
        }
        public bool ValidarEntrada(string s1, string s2, out float n1 , out float n2 )
        {
            n1 = 0;
            n2 = 0;
            if (float.TryParse(s1, out n1) && (float.TryParse(s2,out n2)))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        private void btSomar_Click(object sender, EventArgs e)
        {   if (ValidarEntrada(txtNro1.Text, txtNro2.Text, out float n1, out float n2))
            {

                lblResultado.Text = (n1 + n2).ToString();

            }
            else
            {
                lblResultado.Text = ("Insira um nùmero válido");
            }
            }

        private void btSubtrair_Click(object sender, EventArgs e)
        {
            if (ValidarEntrada(txtNro1.Text, txtNro2.Text, out float n1, out float n2))
            {

                lblResultado.Text = (n1 - n2).ToString();

            }
            else
            {
                lblResultado.Text = ("Insira um nùmero válido");
            }
        }

        private void btMultiplicar_Click(object sender, EventArgs e)
        {
            if (ValidarEntrada(txtNro1.Text, txtNro2.Text, out float n1, out float n2))
            {

                lblResultado.Text = (n1 * n2).ToString();

            }
            else
            {
                lblResultado.Text = ("Insira um nùmero válido");
            }
        }

        private void btDividir_Click(object sender, EventArgs e)
        {
            if (ValidarEntrada(txtNro1.Text, txtNro2.Text, out float n1, out float n2))
            {

                lblResultado.Text = (n1 / n2).ToString();

            }
            else
            {
                lblResultado.Text = ("Insira um nùmero válido");
            }
        }
    }
}
