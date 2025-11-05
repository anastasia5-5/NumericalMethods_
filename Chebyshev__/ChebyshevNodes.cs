using System.Runtime.InteropServices;

namespace Chebyshev__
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
            double h = (b - a) / n;
            double h_1 = (b - a) / m;
            double epsilon = 1e-6;
            double sqrtPi = Math.Sqrt(Math.PI);

            List<double> xValues1 = new List<double>();
            List<double> yValues1 = new List<double>();
            List<double> xValues2 = new List<double>();
            List<double> yValues2 = new List<double>();
            List<double> interpolatedValues = new List<double>();
            List<double> xValues3 = new List<double>();
            List<double> errorValues = new List<double>();

            Console.WriteLine($"Вычисление функции в узлах Чебышева\r\n");
            for (int i = 0; i <= n; i++)
            {
                double x = (a + b) / 2 + ((b - a) / 2 * Math.Cos((2 * i + 1) * Math.PI / (2 * n + 2)));
                double sum = CalculateErfOptimized(x, epsilon, sqrtPi);
                Console.WriteLine($"x = {x:F2}, f(x) = {sum:F6}\r\n");
                xValues1.Add(x);
                yValues1.Add(sum);
            }

            List<double> xNodes = new List<double>();
            List<double> yNodes = new List<double>();
            for (int i = 0; i <= n; i++)
            {
                double x = a + i * h;
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodes.Add(x);
                yNodes.Add(y);
            }


            Console.WriteLine($"Интерполяция в точках x_1 (используя узлы Чебышева)\r\n");
            Console.WriteLine($"x_1\t\tf(x_1)\t\t\tLn(x_1)\t\t\terr=|f(x_1)-Ln(x_1)|\r\n");
            double maxError = 0;
            for (int i = 0; i <= m; i++)
            {
                double x_1 = a + i * h_1;
                double sum_1 = CalculateErfOptimized(x_1, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation(x_1, xNodes, yNodes);
                double error = Math.Abs(sum_1 - interpolatedValue);

                xValues2.Add(x_1);
                yValues2.Add(sum_1);
                interpolatedValues.Add(interpolatedValue);
                xValues3.Add(x_1);
                errorValues.Add(error);

                if (error > maxError)
                {
                    maxError = error;
                }
                Console.WriteLine($"{x_1:F2}\t\t{sum_1:F6}\t\t{interpolatedValue:F6}\t\t{error:E2}\r\n");
            }
            Console.WriteLine($"\r\nМаксимальная ошибка: {maxError:E2}");
           
            PlotChebyshevNodes(xValues1, yValues1);
            PlotComparisonChebyshev(xValues2, yValues2, interpolatedValues, xNodes, yNodes);
            PlotErrorChebyshev(xValues3, errorValues);

            Console.WriteLine("Задание 3: Зависимость ошибки от количества узлов\r\n");
            Console.WriteLine($"n1\t\t\terr=|f(x_1)-Ln(x_1)|\r\n");
            List<int> nValues = new List<int>();
            List<double> maxErrors = new List<double>();
            for (int n1 = 0; n1 < 20; n1++)
            {
                if (n1 % 10 == 0)
                    continue;

                double currentMaxError = CalculateMaxErrorForN(a, b, n1, m, epsilon, sqrtPi);
                nValues.Add(n1);
                maxErrors.Add(currentMaxError);
                Console.WriteLine($"{n1}\t\t{currentMaxError:E2}\r\n");
            }

            PlotErrorVsN(nValues, maxErrors);
        }
        private double CalculateMaxErrorForN(double a, double b, double n, double m, double epsilon, double sqrtPi)
        {
            double h = (b - a) / n;
            double h_ = (b - a) / m;
            List<double> xNodes = new List<double>();
            List<double> yNodes = new List<double>();

            for (int i = 0; i <= n; i++)
            {
                double x = (a + b) / 2 + ((b - a) / 2 * Math.Cos((2 * i + 1) * Math.PI / (2 * n + 2)));
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodes.Add(x);
                yNodes.Add(y);
            }
            double maxError = 0;
            for (int i = 0; i <= m; i++)
            {
                double x_ = a + i * h_;
                double exactValue = CalculateErfOptimized(x_, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation(x_, xNodes, yNodes);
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
            double term = x; 
            double n = 0;

            sum += term;
            n++;

            do
            {
                double q = -x * x * (2 * n - 1) / (n * (2 * n + 1));
                term *= q;

                sum += term;
                n++;

            } while (Math.Abs(term) >= epsilon);

            return (2.0 / sqrtPi) * sum;
        }

        private void PlotChebyshevNodes(List<double> xValues, List<double> yValues)
        {
            formsPlot1.Plot.Clear();
            formsPlot1.Plot.Add.Scatter(xValues.ToArray(), yValues.ToArray());
            formsPlot1.Plot.Title("Задание 1: Функция f(x)");
            formsPlot1.Plot.XLabel("x");
            formsPlot1.Plot.YLabel("f(x)");
            formsPlot1.Refresh();
        }

        private void PlotComparisonChebyshev(List<double> xValues, List<double> yValues, List<double> interpolatedValues, List<double> xNodes, List<double> yNodes)
        {
            formsPlot2.Plot.Clear();

            var scatter1 = formsPlot2.Plot.Add.Scatter(xNodes.ToArray(), yNodes.ToArray());
            scatter1.Label = "f(x)";
            scatter1.Color = ScottPlot.Colors.Red;
            var scatter2 = formsPlot2.Plot.Add.Scatter(xValues.ToArray(), interpolatedValues.ToArray());
            scatter2.Label = "Ln(x)";
            scatter2.Color = ScottPlot.Colors.DarkBlue;

            formsPlot2.Plot.Title("Сравнение f(x) и интерполированной функции");
            formsPlot2.Plot.XLabel("x");
            formsPlot2.Plot.YLabel("Значение");
            formsPlot2.Plot.ShowLegend();
            formsPlot2.Refresh();

        }

        private void PlotErrorChebyshev(List<double> xValues, List<double> errorValues)
        {
            formsPlot3.Plot.Clear();
            formsPlot3.Plot.Clear();
            var scatter = formsPlot3.Plot.Add.Scatter(xValues.ToArray(), errorValues.ToArray());
            scatter.Color = ScottPlot.Colors.DeepPink;
            formsPlot3.Plot.Title("График погрешности");
            formsPlot3.Plot.XLabel("x");
            formsPlot3.Plot.YLabel("Ошибка");
            formsPlot3.Refresh();

        }

        private void PlotErrorVsN(List<int> nValues, List<double> maxErrors)
        {
            formsPlot4.Plot.Clear();
            double[] nValuesDouble = nValues.Select(n => (double)n).ToArray();
            var scatter1 = formsPlot4.Plot.Add.Scatter(nValuesDouble, maxErrors.ToArray());
            scatter1.Color = ScottPlot.Colors.Brown;
            formsPlot4.Plot.Title("Зависимость максимальной ошибки от количества узлов");
            formsPlot4.Plot.XLabel("Количество узлов интерполяции (n)");
            formsPlot4.Plot.YLabel("Максимальная ошибка");
            formsPlot4.Plot.ShowLegend();
            formsPlot4.Plot.Grid.MajorLineColor = ScottPlot.Colors.Gray.WithAlpha(0.3);
            formsPlot4.Plot.Axes.Margins(0.1, 0.1);
            formsPlot4.Refresh();
        }


    }
}


    

