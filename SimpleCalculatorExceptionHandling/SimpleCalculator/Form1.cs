namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try // try-catch start
            {

                decimal operand1 = Convert.ToDecimal(txtOperand1.Text);
                string operator1 = txtOperator.Text;
                decimal operand2 = Convert.ToDecimal(txtOperand2.Text);
                decimal result = Calculate(operand1, operator1, operand2);

                result = Math.Round(result, 4);
                txtResult.Text = result.ToString();
                txtOperand1.Focus();
            }
            catch(FormatException) //wrong format for operands
            {
                MessageBox.Show(
                    "Invalid numeric format. Please check all entries and try again.",
                    "Entry Error");
            }
            catch(OverflowException) //number too big
            {
                MessageBox.Show(
                    "Overflow error. Please reduce your input(s) and try again.",
                    "Entry Error");
            }
            catch(DivideByZeroException) //Dividing by zero
            {
                MessageBox.Show(
                    "You cannot divide by zero! Please change your 2nd Operand, and try again",
                    "Tried to Divide by zero");
            }
            catch (Exception ex) //catch anything else and display what it is
              {
                MessageBox.Show(ex.Message + "\n\n" + ex.GetType().ToString() + "\n" + ex.StackTrace, "Exception");
              } // try-catch end
        }
        private decimal Calculate(decimal operand1, string operator1, decimal operand2)
        {
            decimal result = 0;
            if (operator1 == "+")
                result = operand1 + operand2;
            else if (operator1 == "-")
                result = operand1 - operand2;
            else if (operator1 == "*")
                result = operand1 * operand2;
            else if (operator1 == "/")
                result = operand1 / operand2;
            return result;
        }

        private void ClearResult(object sender, EventArgs e)
        {
            txtResult.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}