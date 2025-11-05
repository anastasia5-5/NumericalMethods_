using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using ScottPlot;
using ScottPlot.WinForms;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace NumericalMethods
{
    public partial class ChebyshevNodes : Form
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();
        public ChebyshevNodes()
        {
            AllocConsole();
            InitializeComponent();
            InitializePlots();
        }

        private void InitializePlots()
        {
            double a = 0.0;
            double b = 2.0;
            double n = 5;
            double m = 10;
            double epsilon = 1e-6;
            double sqrtPi = Math.Sqrt(Math.PI);

            List<double> xValues1 = new List<double>();
            List<double> yValues1 = new List<double>();
            List<double> xValues2 = new List<double>();
            List<double> yValues2 = new List<double>();
            List<double> interpolatedValues = new List<double>();
            List<double> xValues3 = new List<double>();
            List<double> errorValues = new List<double>();

            Console.WriteLine($"Задание 1: Вычисление функции в узлах Чебышева\r\n");

            List<double> xNodesChebyshev = new List<double>();
            List<double> yNodesChebyshev = new List<double>();

            for (int i = 0; i <= n; i++)
            {
                double x = (b + a) / 2 + (b - a) / 2 * Math.Cos((2 * i + 1) * Math.PI / (2 * n + 2));
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodesChebyshev.Add(x);
                yNodesChebyshev.Add(y);
                xValues1.Add(x);
                yValues1.Add(y);
                Console.WriteLine($"Узел Чебышева {i}: x = {x:F6}, f(x) = {y:F6}");
            }
            // Сортируем по возрастанию x
            //var sorted = xNodesChebyshev.Zip(yNodesChebyshev, (x, y) => new { x, y })
            //                          .OrderBy(item => item.x)
            //                          .ToList();
            //xNodesChebyshev = sorted.Select(item => item.x).ToList();
            //yNodesChebyshev = sorted.Select(item => item.y).ToList();

            Console.WriteLine($"\r\nЗадание 2: Интерполяция в точках x_1 (используя узлы Чебышева)\r\n");
            Console.WriteLine($"x_1\t\tf(x_1)\t\t\tLn(x_1)\t\t\terr=|f(x_1)-Ln(x_1)|\r\n");

            double maxErrorChebyshev = 0;
            double h_1 = (b - a) / m;

            for (int i = 0; i <= m; i++)
            {
                double x_1 = a + i * h_1;
                double exactValue = CalculateErfOptimized(x_1, epsilon, sqrtPi);

                double interpolatedValue = LagrangeInterpolation(x_1, xNodesChebyshev, yNodesChebyshev);
                double error = Math.Abs(exactValue - interpolatedValue);

                xValues2.Add(x_1);
                yValues2.Add(exactValue);
                interpolatedValues.Add(interpolatedValue);
                xValues3.Add(x_1);
                errorValues.Add(error);

                if (error > maxErrorChebyshev)
                {
                    maxErrorChebyshev = error;
                }
                Console.WriteLine($"{x_1:F2}\t\t{exactValue:F6}\t\t{interpolatedValue:F6}\t\t{error:E2}");
            }
            Console.WriteLine($"\r\nМаксимальная ошибка (узлы Чебышева): {maxErrorChebyshev:E2}");

            List<double> xNodesUniform = new List<double>();
            List<double> yNodesUniform = new List<double>();
            double h = (b - a) / n;
            for (int i = 0; i <= n; i++)
            {
                double x = a + i * h;  
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodesUniform.Add(x);
                yNodesUniform.Add(y);
            }

            double maxErrorUniform = 0;
            for (int i = 0; i <= m; i++)
            {
                double x_1 = a + i * h_1;
                double exactValue = CalculateErfOptimized(x_1, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation(x_1, xNodesUniform, yNodesUniform);
                double error = Math.Abs(exactValue - interpolatedValue);

                if (error > maxErrorUniform)
                {
                    maxErrorUniform = error;
                }
            }
            Console.WriteLine($"Максимальная ошибка (равномерные узлы): {maxErrorUniform:E2}");
            Console.WriteLine($"Выигрыш Чебышева: {maxErrorUniform / maxErrorChebyshev:F2} раз\r\n");

            PlotChebyshevNodes(xNodesChebyshev, yNodesChebyshev, a, b);
            PlotComparisonChebyshev(xValues2, yValues2, interpolatedValues, xNodesChebyshev, yNodesChebyshev);
            PlotErrorChebyshev(xValues3, errorValues);
            
            Console.WriteLine("Задание 3: Зависимость ошибки от количества узлов\r\n");
            Console.WriteLine($"n\t\tОшибка (Чебышев)\tОшибка (равномерные)\tВыигрыш\r\n");

            List<int> nValues = new List<int>();
            List<double> maxErrorsChebyshev = new List<double>();
            List<double> maxErrorsUniform = new List<double>();

            for (int n1 = 3; n1 < 20; n1++)
            {
                double errorChebyshev = CalculateMaxErrorForNChebyshev(a, b, n1, (int)m, epsilon, sqrtPi);
                double errorUniform = CalculateMaxErrorForNUniform(a, b, n1,(int) m, epsilon, sqrtPi);

                nValues.Add(n1);
                maxErrorsChebyshev.Add(errorChebyshev);
                maxErrorsUniform.Add(errorUniform);

                double advantage = errorUniform / errorChebyshev;
                Console.WriteLine($"{n1}\t\t{errorChebyshev:E2}\t\t{errorUniform:E2}\t\t{advantage:F2}");
            }
            PlotErrorComparison(nValues, maxErrorsChebyshev, maxErrorsUniform);
        }
        private double CalculateMaxErrorForNUniform(double a, double b, int n, int m, double epsilon, double sqrtPi)
        {
            double h = (b - a) / n;
            List<double> xNodes = new List<double>();
            List<double> yNodes = new List<double>();

            for (int i = 0; i <= n; i++)
            {
                double x = a + i * h;
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodes.Add(x);
                yNodes.Add(y);
            }

            double maxError = 0;
            double h_ = (b - a) / m;
            for (int i = 0; i <= m; i++)
            {
                double x = a + i * h_;
                double exactValue = CalculateErfOptimized(x, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation(x, xNodes, yNodes);
                double error = Math.Abs(exactValue - interpolatedValue);

                if (error > maxError)
                {
                    maxError = error;
                }
            }
            return maxError;
        }
        private List<double> CalculateChebyshevNodes(double a, double b, int n)
        {
            List<double> nodes = new List<double>();
            int count = n + 1;

            for (int i = 0; i < count; i++)
            {
                double chebNode = Math.Cos((2 * i + 1) * Math.PI / (2 * n + 2));
                double node = (b + a) / 2 + (b - a) / 2 * chebNode;
                nodes.Add(node);
            }
            nodes.Sort();
            return nodes;
        }

        private double CalculateMaxErrorForNChebyshev(double a, double b, int n, int m, double epsilon, double sqrtPi)
        {
            List<double> xNodes = CalculateChebyshevNodes(a, b, n);
            List<double> yNodes = new List<double>();

            for (int i = 0; i < xNodes.Count; i++)
            {
                double y = CalculateErfOptimized(xNodes[i], epsilon, sqrtPi);
                yNodes.Add(y);
            }

            double maxError = 0;
            double h = (b - a) / m;
            for (int i = 0; i <= m; i++)
            {
                double x = a + i * h;
                double exactValue = CalculateErfOptimized(x, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation(x, xNodes, yNodes);
                double error = Math.Abs(exactValue - interpolatedValue);

                if (error > maxError)
                {
                    maxError = error;
                }
            }
            return maxError;
        }
        static double LagrangeInterpolation(double x, List<double> xNodes, List<double> yNodes)
        {
            double result = 0;
            int n = xNodes.Count;

            for (int i = 0; i < n; i++)
            {
                double term = yNodes[i];

                for (int j = 0; j < n; j++)
                {
                    if (j != i)
                    {
                        term *= (x - xNodes[j]) / (xNodes[i] - xNodes[j]);
                    }
                }
                result += term;
            }

            return result;
        }
        static double CalculateErfOptimized(double x, double epsilon, double sqrtPi)
        {

            double sum = 0;
            double n = 0;
            double term;
            do
            {
                term = Math.Pow(-1, n) * Math.Pow(x, 2 * n + 1) /
                   (Factorial(n) * (2 * n + 1));

                sum += term;
                n++;

            } while (Math.Abs(term) >= epsilon);

            return (2.0 / sqrtPi) * sum;
        }
        static double Factorial(double n)
        {
            if (n == 0 || n == 1) return 1.0;

            double result = 1.0;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        private void PlotChebyshevNodes(List<double> xNodes, List<double> yNodes, double a, double b)
        {
            formsPlot1.Plot.Clear();

            var nodesPlot = formsPlot1.Plot.Add.Scatter(xNodes.ToArray(), yNodes.ToArray());
            nodesPlot.Color = ScottPlot.Colors.Red;
            nodesPlot.MarkerSize = 10;
            nodesPlot.MarkerShape = ScottPlot.MarkerShape.FilledCircle;
            nodesPlot.Label = "Узлы Чебышева";

            formsPlot1.Plot.Title("Распределение узлов Чебышева");
            formsPlot1.Plot.XLabel("x");
            formsPlot1.Plot.YLabel("f(x)");
            formsPlot1.Plot.ShowLegend();
            formsPlot1.Refresh();
        }

        private void PlotComparisonChebyshev(List<double> xValues, List<double> yValues,
                                           List<double> interpolatedValues, List<double> xNodes, List<double> yNodes)
        {
            formsPlot2.Plot.Clear();

            var originalPlot = formsPlot2.Plot.Add.Scatter(xValues.ToArray(), yValues.ToArray());
            originalPlot.Color = ScottPlot.Colors.DarkBlue;
            originalPlot.LineWidth = 3;
            originalPlot.Label = "Исходная функция f(x)";

            var interpPlot = formsPlot2.Plot.Add.Scatter(xValues.ToArray(), interpolatedValues.ToArray());
            interpPlot.Color = ScottPlot.Colors.Red;
            interpPlot.LineWidth = 2;
            interpPlot.Label = "Интерполяция (Чебышев)";

            var nodesPlot = formsPlot2.Plot.Add.Scatter(xNodes.ToArray(), yNodes.ToArray());
            nodesPlot.Color = ScottPlot.Colors.Green;
            nodesPlot.MarkerSize = 8;
            nodesPlot.MarkerShape = ScottPlot.MarkerShape.FilledCircle;
            nodesPlot.Label = "Узлы Чебышева";

            formsPlot2.Plot.Title("Интерполяция с узлами Чебышева");
            formsPlot2.Plot.XLabel("x");
            formsPlot2.Plot.YLabel("Значение функции");
            formsPlot2.Plot.ShowLegend();
            formsPlot2.Refresh();
        }

        private void PlotErrorChebyshev(List<double> xValues, List<double> errorValues)
        {
            formsPlot3.Plot.Clear();

            var errorPlot = formsPlot3.Plot.Add.Scatter(xValues.ToArray(), errorValues.ToArray());
            errorPlot.Color = ScottPlot.Colors.OrangeRed;
            errorPlot.LineWidth = 2;
            errorPlot.Label = "Ошибка интерполяции";

            double maxError = errorValues.Max();
            var maxLine = formsPlot3.Plot.Add.HorizontalLine(maxError);
            maxLine.Color = ScottPlot.Colors.Red;
            maxLine.LineWidth = 1;

            formsPlot3.Plot.Title("Погрешность интерполяции (узлы Чебышева)");
            formsPlot3.Plot.XLabel("x");
            formsPlot3.Plot.YLabel("Абсолютная ошибка |f(x) - Ln(x)|");
            formsPlot3.Plot.ShowLegend();
            formsPlot3.Refresh();
        }

        private void PlotErrorComparison(List<int> nValues, List<double> maxErrorsChebyshev, List<double> maxErrorsUniform)
        {
            formsPlot4.Plot.Clear();

            double[] nValuesDouble = nValues.Select(n => (double)n).ToArray();

            var chebPlot = formsPlot4.Plot.Add.Scatter(nValuesDouble, maxErrorsChebyshev.ToArray());
            chebPlot.Color = ScottPlot.Colors.Red;
            chebPlot.LineWidth = 2;
            chebPlot.Label = "Узлы Чебышева";

            var uniformPlot = formsPlot4.Plot.Add.Scatter(nValuesDouble, maxErrorsUniform.ToArray());
            uniformPlot.Color = ScottPlot.Colors.Blue;
            uniformPlot.LineWidth = 2;
            uniformPlot.Label = "Равномерные узлы";

            formsPlot4.Plot.Title("Сравнение погрешностей интерполяции");
            formsPlot4.Plot.XLabel("Количество узлов (n)");
            formsPlot4.Plot.YLabel("Максимальная ошибка");
            formsPlot4.Plot.ShowLegend();
            formsPlot4.Refresh();
        }

    }
}
