using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Conventator
{
    public partial class Form1 : Form
    {
        // Словарь для конвертации в метры (базовая единица)
        private readonly Dictionary<string, double> unitToMeters = new Dictionary<string, double>
        {
            {"Метры", 1.0},
            {"Сантиметры", 0.01},
            {"Миллиметры", 0.001},
            {"Километры", 1000.0},
            {"Мили", 1609.34},
            {"Ярды", 0.9144},
            {"Футы", 0.3048},
            {"Дюймы", 0.0254}
        };

        // Переменная для хранения последнего введенного значения
        private double lastInputValue = 0;

        public Form1()
        {
            InitializeComponent();

            // Заполняем комбобоксы при запуске
            string[] units = { "Метры", "Сантиметры", "Миллиметры", "Километры", "Мили", "Ярды", "Футы", "Дюймы" };
            value1ComboBox.Items.AddRange(units);
            value2ComboBox.Items.AddRange(units);

            // Устанавливаем значения по умолчанию
            value1ComboBox.SelectedIndex = 0;
            value2ComboBox.SelectedIndex = 1;
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            // Если в поле уже результат конвертации (число), просто ничего не делаем
            if (IsAlreadyConverted())
            {
                return;
            }

            // Сохраняем текущее значение как исходное
            if (!double.TryParse(valueTextBox.Text, out lastInputValue))
            {
                MessageBox.Show("Введите корректное число");
                return;
            }

            // Проверяем, что выбраны единицы измерения
            if (value1ComboBox.SelectedItem == null || value2ComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите единицы измерения");
                return;
            }

            string fromUnit = value1ComboBox.SelectedItem.ToString();
            string toUnit = value2ComboBox.SelectedItem.ToString();

            // Конвертируем через метры
            double valueInMeters = lastInputValue * unitToMeters[fromUnit];
            double result = valueInMeters / unitToMeters[toUnit];

            // Выводим результат
            valueTextBox.Text = result.ToString();
        }

        // Проверяем, является ли текущее значение в поле результатом конвертации
        private bool IsAlreadyConverted()
        {
            if (string.IsNullOrWhiteSpace(valueTextBox.Text))
                return false;

            // Пробуем распарсить текущее значение
            if (!double.TryParse(valueTextBox.Text, out double currentValue))
                return false;

            // Если текущее значение совпадает с последним вычисленным результатом
            // (с учетом возможного округления), значит это уже результат
            string fromUnit = value1ComboBox.SelectedItem?.ToString();
            string toUnit = value2ComboBox.SelectedItem?.ToString();

            if (fromUnit == null || toUnit == null)
                return false;

            double valueInMeters = lastInputValue * unitToMeters[fromUnit];
            double expectedResult = valueInMeters / unitToMeters[toUnit];

            // Сравниваем с небольшой погрешностью из-за округления
            return Math.Abs(currentValue - expectedResult) < 0.000001;
        }

        private void swapButton_Click(object sender, EventArgs e)
        {
            // Меняем местами единицы измерения
            if (value1ComboBox.SelectedItem != null && value2ComboBox.SelectedItem != null)
            {
                int tempIndex = value1ComboBox.SelectedIndex;
                value1ComboBox.SelectedIndex = value2ComboBox.SelectedIndex;
                value2ComboBox.SelectedIndex = tempIndex;
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // Очищаем поле и сбрасываем сохраненное значение
            valueTextBox.Clear();
            lastInputValue = 0;
        }

        private void valueTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != ',' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void valueTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Конвертация при нажатии Enter
            if (e.KeyCode == Keys.Enter)
            {
                convertButton_Click(sender, e);
            }
        }

        // Пустые обработчики для совместимости
        private void valueTextBox_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}