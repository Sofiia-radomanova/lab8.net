using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourierSeriesCalculator
{
    public class FourierSeriesCalculator 
    {
        
        private const double Pi = Math.PI;

        //з використанням циклу
        public double CalculateByLoop(double x, int n)
        {
            // n - кількість членів ряду для обчислення
            double sum = Pi / 2; //початкове значення суми - перший член ряду (a0/2)

            for (int i = 1; i <= n; i++)
            {
                int k = 2 * i - 1; // Обчислюємо непарний номер члена ряду 
                double term = (4 / (Pi * Math.Pow(k, 2))) * Math.Cos(k * x);
                // Додаємо черговий член ряду до загальної суми
                sum -= term;
            }
            return sum;
        }

        //з використанням рекурсії
        public double CalculateByRecursion(double x, int n)
        {
            // Базовий випадок рекурсії: коли n=0, повертаємо a0/2
            if (n == 0)
            {
                return Pi / 2;
            }

            //обчислюємо поточний член ряду і додаємо результат рекурсивного виклику для n-1
            int k = 2 * n - 1; //для поточного n обчислюємо відповідний k
            double currentTerm = (4 / (Pi * Math.Pow(k, 2))) * Math.Cos(k * x);
            return currentTerm - CalculateByRecursion(x, n - 1);
        }
    }
}
