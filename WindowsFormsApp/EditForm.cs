using Shared;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class EditForm : Form
    {
        private readonly Guid unitId;
        /// <summary>
        /// Передаёт идентификатор юнита и введённые значения после нажатия кнопки применения изменений.
        /// </summary>
        public event Action<EditUnitDto> ApplyRequest;
        /// <summary>
        /// Заполняет поля редактирования исходным базовым доходом и ценой выбранного юнита.
        /// </summary>
        /// <param name="dto">Идентификатор юнита и исходные значения базового дохода и цены.</param>
        public EditForm(EditUnitDto dto)
        {
            InitializeComponent();

            unitId = dto.Id;
            textBox_BaseYieldInput.Text = dto.BaseYield.ToString();
            textBox_PriceInput.Text = dto.Price.ToString();
        }

        private void textBox_PriceInput_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox_PriceInput.Text, out int value) && textBox_PriceInput.Text != null)
            {
                textBox_PriceInput.Text = null;
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (value < 1)
            {
                textBox_PriceInput.Text = null;
                MessageBox.Show("Price must be >= 1", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
            {
                textBox_PriceInput.Text = value.ToString();
            }
              
        }
        private void textBox_BaseYieldInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_BaseYieldInput.Text, out int value))
            {
                textBox_BaseYieldInput.Text = value.ToString();
            }
            else if (value < 0)
            {
                MessageBox.Show("Base Yield must be >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_BaseYieldInput.Text = null;
            }
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_PriceInput.Text))
            {
                MessageBox.Show("Price cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_BaseYieldInput.Text))
            {
                MessageBox.Show("Yeild cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //entity = new Entity(
            //    textBox_NameInput.Text,
            //    (Race)Enum.Parse(typeof(Race), comboBox_RaceInput.SelectedItem.ToString()),
            //    (Rank)Enum.Parse(typeof(Rank), comboBox_RankInput.SelectedItem.ToString()),
            //    int.Parse(textBox_DamageInput.Text),
            //    int.Parse(textBox_HealthInput.Text),
            //    int.Parse(textBox_PriceInput.Text),
            //    int.Parse(textBox_DefenseInput.Text)
            //);
            //entity.Yield = int.Parse(textBox_BaseYieldInput.Text);
            //entity.Price = int.Parse(textBox_PriceInput.Text);

            //logic.EditCatalogUnit(entity.Id, entity.GetBaseYield(), entity.Price);

            int baseYield = int.Parse(textBox_BaseYieldInput.Text);
            int price = int.Parse(textBox_PriceInput.Text);

            var changes = new EditUnitDto(unitId , baseYield, price);
            ApplyRequest?.Invoke(changes);
        }
    }
}
