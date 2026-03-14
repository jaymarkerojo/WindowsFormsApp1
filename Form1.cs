using ConShape;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Compute_Click(object sender, EventArgs e)
        {
            try
            {
                string resultText = "";

                if (rbtnSquare.Checked)
                {
                    // Parameters: name, color, noSide, sideLength
                    Square sq = new Square("Square", "Default", 4, double.Parse(txtSideLength.Text));
                    resultText = sq.ToString();
                }
                else if (rbtnRectangle.Checked)
                {
                    // Parameters: name, color, noSide, length, width
                    Rectangle rect = new Rectangle("Rectangle", "Default", 4, double.Parse(txtLength.Text), double.Parse(txtWidth.Text));
                    resultText = rect.ToString();
                }
                else if (rbtnCircle.Checked)
                {
                    // Parameters: name, color, noSide, radius
                    Circle circ = new Circle("Circle", "Default", 0, double.Parse(txtRadius.Text));
                    resultText = circ.ToString();
                }

                // Displays the full details from your Class ToString override
                lblResult.Text = resultText;
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid numeric values.");
            }
        }

        // --- Visibility Toggles ---

        private void rbtnSquare_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnSquare.Checked)
            {
                // Show Square items
                grpSquare.Visible = true;
                picSquare.Visible = true;

                // Hide others
                grpRectangle.Visible = false;
                picRectangle.Visible = false;
                grpCircle.Visible = false;
                picCircle.Visible = false;
            }
        }

        private void rbtnRectangle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnRectangle.Checked)
            {
                // Show Rectangle items
                grpRectangle.Visible = true;
                picRectangle.Visible = true;

                // Hide others
                grpSquare.Visible = false;
                picSquare.Visible = false;
                grpCircle.Visible = false;
                picCircle.Visible = false;
            }
        }

        private void rbtnCircle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnCircle.Checked)
            {
                // Show Circle items
                grpCircle.Visible = true;
                picCircle.Visible = true;

                // Hide others
                grpSquare.Visible = false;
                picSquare.Visible = false;
                grpRectangle.Visible = false;
                picRectangle.Visible = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initial state: Everything hidden until a RadioButton is clicked
            grpSquare.Visible = false;
            picSquare.Visible = false;

            grpRectangle.Visible = false;
            picRectangle.Visible = false;

            grpCircle.Visible = false;
            picCircle.Visible = false;

            lblResult.Text = "Waiting for input...";
        }

        private void picCircle_Click(object sender, EventArgs e)
        {
            picCircle.Visible = true;
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grpSquare_Enter(object sender, EventArgs e)
        {

        }

        private void grpRectangle_Enter(object sender, EventArgs e)
        {

        }
    }
}