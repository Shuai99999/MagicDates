namespace MagicDates
{
    public partial class Form_magicDates : Form
    {
        public Form_magicDates()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime chosenDate = dateTimePicker1.Value;
            int day = chosenDate.Day;
            int month = chosenDate.Month;
            int year = chosenDate.Year;

            String yearString = year.ToString();
            String lastTwoDigitsOfYear = yearString.Substring(2);
            int finalTwoValue = int.Parse(lastTwoDigitsOfYear);

            if(day + month == finalTwoValue)
            {
                lbl_magic.Text = "This is a magic date!";
                lbl_magic.ForeColor = Color.Red;
            }
            else
            {
                lbl_magic.Text = "This looks like an ordinary date.";
                lbl_magic.ForeColor = Color.Black;
            }

            lbl_day.Text = "Day: " + day;
            lbl_month.Text = "Month: " + month;
            lbl_year.Text = "Year: " + finalTwoValue;
            lbl_sum.Text = "Sum: " + (day + month);
        }
    }
}
