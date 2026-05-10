using Lab7;

namespace SS_7_2
{
    public partial class fTown : Form
    {
        public Town theTown;
        public fTown(ref Town t)
        {
            InitializeComponent();
            theTown = t;
        }

    private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                theTown.Name = tbName.Text;
                theTown.Country = tbCountry.Text;
                theTown.Region = tbRegion.Text;

                theTown.Population = int.Parse(tbPopulation.Text);
                theTown.YearIncome = double.Parse(tbYearIncome.Text);
                theTown.Square = double.Parse(tbSquare.Text);

                theTown.HasPort = chbHasPort.Checked;
                theTown.HasAirport = chbHasAirport.Checked;

                string result = $"Дані про місто {theTown.Name}\n" +
                                $"--------------------------------------\n" +
                                $"Країна: {theTown.Country}\n" +
                                $"Регіон: {theTown.Region}\n" +
                                $"Кількість населення: {theTown.Population}\n" +
                                $"Річний дохід: {theTown.YearIncome:F2} грн\n" +
                                $"Площа: {theTown.Square:F3} кв. км\n\n" +
                                $"{(theTown.HasPort ? "У місті є порт" : "У місті нема порту")}\n" +
                                $"{(theTown.HasAirport ? "У місті є аеропорт" : "У місті нема аеропорту")}\n\n" +
                                $"Середній річний дохід на 1 громадянина: {theTown.GetYearIncomePerInhabitant():F2} грн";

                MessageBox.Show(result, "Інформація про місто", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, перевірте правильність введення числових даних (населення, дохід, площа).",
                                "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
