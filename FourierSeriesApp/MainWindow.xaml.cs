using FourierSeriesCalculator;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows;

namespace FourierSeriesApp
{
    public partial class MainWindow : Window
    {
        private FourierSeriesCalculator.FourierSeriesCalculator _calculator;

        // Колекції для графіків
        public SeriesCollection SeriesCollection { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            _calculator = new FourierSeriesCalculator.FourierSeriesCalculator();
            DataContext = this; // Для прив'язки даних графіка
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Встановлюємо культуру для коректного парсингу з комою
                var culture = new CultureInfo("uk-UA");

                // Зчитування вхідних даних з комою як десяткового роздільника
                double startX = double.Parse(txtStartX.Text, culture);
                double endX = double.Parse(txtEndX.Text, culture);
                double step = double.Parse(txtStep.Text, culture);
                int n = int.Parse(txtN.Text);

                // Створення таблиці для результатів
                DataTable dt = new DataTable();
                dt.Columns.Add("X", typeof(double));
                dt.Columns.Add("|x| (Фактично)", typeof(double));
                dt.Columns.Add("Цикл", typeof(double));
                dt.Columns.Add("Рекурсія", typeof(double));

                // Ініціалізація колекцій для графіків
                SeriesCollection = new SeriesCollection();
                var lineSeriesLoop = new LineSeries { Title = "Цикл", Values = new ChartValues<double>() };
                var lineSeriesRecursion = new LineSeries { Title = "Рекурсія", Values = new ChartValues<double>() };
                var lineSeriesActual = new LineSeries { Title = "Фактично |x|", Values = new ChartValues<double>() };

                // Обчислення значень для кожного x в заданому діапазоні
                for (double x = startX; x <= endX; x += step)
                {
                    double actualY = Math.Abs(x); // Фактичне значення функції
                    double loopY = _calculator.CalculateByLoop(x, n);
                    double recursionY = _calculator.CalculateByRecursion(x, n);

                    // Додавання рядка в таблицю
                    dt.Rows.Add(x, actualY, loopY, recursionY);

                    // Додавання точок на графік
                    lineSeriesActual.Values.Add(actualY);
                    lineSeriesLoop.Values.Add(loopY);
                    lineSeriesRecursion.Values.Add(recursionY);
                }

                // Оновлення DataGrid
                dataGridResults.ItemsSource = dt.DefaultView;

                // Оновлення графіка
                SeriesCollection.Add(lineSeriesActual);
                SeriesCollection.Add(lineSeriesLoop);
                SeriesCollection.Add(lineSeriesRecursion);
                cartesianChart.Series = SeriesCollection; // Оновлюємо прив'язку
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}