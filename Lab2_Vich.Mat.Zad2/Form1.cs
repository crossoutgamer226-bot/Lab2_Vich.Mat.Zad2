using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab2_Vich.Mat.Zad2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbFunction.Items.AddRange(new string[] { "sin(x)", "exp(x)", "x^3 - x" });
            cmbFunction.SelectedIndex = 0;
        }

        // ---------------- ФУНКЦИЯ f(x) ----------------

        double f(double x)
        {
            switch (cmbFunction.SelectedItem.ToString())
            {
                case "sin(x)": return Math.Sin(x);
                case "exp(x)": return Math.Exp(x);
                case "x^3 - x": return x * x * x - x;
            }
            return 0;
        }

        // ---------------- ЛАГРАНЖ ----------------

        double LagrangeValue(double[] x, double[] y, double t)
        {
            int n = x.Length;
            double L = 0;

            for (int k = 0; k < n; k++)
            {
                double lk = 1;
                for (int j = 0; j < n; j++)
                {
                    if (j != k)
                        lk *= (t - x[j]) / (x[k] - x[j]);
                }
                L += y[k] * lk;
            }
            return L;
        }

        // ---------------- НЬЮТОН ----------------

        double[] DividedDifferences(double[] x, double[] y)
        {
            int n = x.Length;
            double[] coef = y.ToArray();

            for (int j = 1; j < n; j++)
            {
                for (int i = n - 1; i >= j; i--)
                {
                    coef[i] = (coef[i] - coef[i - 1]) / (x[i] - x[i - j]);
                }
            }
            return coef;
        }

        double NewtonValue(double[] x, double[] coef, double t)
        {
            double result = coef[0];
            double prod = 1;

            for (int i = 1; i < coef.Length; i++)
            {
                prod *= (t - x[i - 1]);
                result += coef[i] * prod;
            }
            return result;
        }

        // ---------------- СЛАУ (Вандермонд + Гаусс) ----------------

        double[] SolveSLAE(double[,] A, double[] b)
        {
            int n = b.Length;

            for (int k = 0; k < n; k++)
            {
                double max = Math.Abs(A[k, k]);
                int maxRow = k;

                for (int i = k + 1; i < n; i++)
                {
                    if (Math.Abs(A[i, k]) > max)
                    {
                        max = Math.Abs(A[i, k]);
                        maxRow = i;
                    }
                }

                for (int j = k; j < n; j++)
                {
                    double tmp = A[maxRow, j];
                    A[maxRow, j] = A[k, j];
                    A[k, j] = tmp;
                }
                {
                    double tmp = b[maxRow];
                    b[maxRow] = b[k];
                    b[k] = tmp;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double c = A[i, k] / A[k, k];
                    for (int j = k; j < n; j++)
                        A[i, j] -= c * A[k, j];
                    b[i] -= c * b[k];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = b[i];
                for (int j = i + 1; j < n; j++)
                    sum -= A[i, j] * x[j];
                x[i] = sum / A[i, i];
            }
            return x;
        }

        double[] PolynomialCoefficients(double[] x, double[] y)
        {
            int n = x.Length;
            double[,] A = new double[n, n];
            double[] b = y.ToArray();

            for (int i = 0; i < n; i++)
            {
                double pow = 1;
                for (int j = 0; j < n; j++)
                {
                    A[i, j] = pow;
                    pow *= x[i];
                }
            }
            return SolveSLAE(A, b);
        }

        double PolyValue(double[] a, double t)
        {
            double res = 0;
            double pow = 1;
            foreach (double c in a)
            {
                res += c * pow;
                pow *= t;
            }
            return res;
        }

        // ---------------- ПОСТРОЕНИЕ ГРАФИКОВ ----------------

        private void btnBuild_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtA.Text.Replace('.', ','));
            double b = double.Parse(txtB.Text.Replace('.', ','));
            double h = double.Parse(txtH.Text.Replace('.', ','));

            List<double> X = new List<double>();
            for (double x = a; x <= b + 1e-12; x += h)
                X.Add(x);

            double[] xNodes = X.ToArray();
            double[] yNodes = xNodes.Select(f).ToArray();

            chart1.Series.Clear();

            // Сетка
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            // Исходная функция
            Series sFunc = new Series("f(x)");
            sFunc.ChartType = SeriesChartType.Line;
            sFunc.BorderWidth = 10;
            sFunc.Color = Color.LightGreen;

            // Лагранж
            Series sLag = new Series("Lagrange");
            sLag.ChartType = SeriesChartType.Line;
            sLag.BorderWidth = 3;
            sLag.Color = Color.Yellow;
            sLag.MarkerStyle = MarkerStyle.Circle;
            sLag.MarkerSize = 8;

            // Ньютон
            Series sNewt = new Series("Newton");
            sNewt.ChartType = SeriesChartType.Line;
            sNewt.BorderWidth = 1;
            sNewt.Color = Color.Red;
            sNewt.MarkerStyle = MarkerStyle.Diamond;
            sNewt.MarkerSize = 6;

            // СЛАУ
            Series sSLAE = new Series("SLAE");
            sSLAE.ChartType = SeriesChartType.Line;
            sSLAE.BorderWidth = 3;
            sSLAE.Color = Color.Orange;
            sSLAE.MarkerStyle = MarkerStyle.Square;
            sSLAE.MarkerSize = 2;

            // Узлы
            Series sPoints = new Series("Узлы");
            sPoints.ChartType = SeriesChartType.Point;
            sPoints.MarkerStyle = MarkerStyle.Circle;
            sPoints.MarkerSize = 5;
            sPoints.Color = Color.Black;

            for (int i = 0; i < xNodes.Length; i++)
                sPoints.Points.AddXY(xNodes[i], yNodes[i]);

            double[] coefNewton = DividedDifferences(xNodes, yNodes);
            double[] coefSLAE = PolynomialCoefficients(xNodes, yNodes);

            for (double t = a; t <= b; t += 0.01)
            {
                sFunc.Points.AddXY(t, f(t));
                sLag.Points.AddXY(t, LagrangeValue(xNodes, yNodes, t));
                sNewt.Points.AddXY(t, NewtonValue(xNodes, coefNewton, t));
                sSLAE.Points.AddXY(t, PolyValue(coefSLAE, t));
            }

            chart1.Series.Add(sFunc);
            chart1.Series.Add(sLag);
            chart1.Series.Add(sNewt);
            chart1.Series.Add(sSLAE);
            chart1.Series.Add(sPoints);
        }

        // ---------------- СРАВНЕНИЕ СКОРОСТИ ----------------

        private void btnCompare_Click(object sender, EventArgs e)
        {
            double a = 0, b = 1;
            int n = 20;

            double[] x = Enumerable.Range(0, n).Select(i => a + i * (b - a) / (n - 1)).ToArray();
            double[] y = x.Select(f).ToArray();

            double[] coefNewton = DividedDifferences(x, y);

            Stopwatch sw = new Stopwatch();

            // ---- Лагранж ----
            sw.Restart();
            for (int i = 0; i < 5000; i++)
                LagrangeValue(x, y, 0.5);
            sw.Stop();

            double lagTicks = sw.ElapsedTicks;
            double lagMs = lagTicks * 1000.0 / Stopwatch.Frequency;

            // ---- Ньютон ----
            sw.Restart();
            for (int i = 0; i < 5000; i++)
                NewtonValue(x, coefNewton, 0.5);
            sw.Stop();

            double newtTicks = sw.ElapsedTicks;
            double newtMs = newtTicks * 1000.0 / Stopwatch.Frequency;

            MessageBox.Show(
                $"Лагранж:\n" +
                $"  {lagMs:F3} ms\n" +
                $"Ньютон:\n" +
                $"  {newtMs:F3} ms\n"
            );
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtA_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void txtB_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void txtH_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void cmbFunction_SelectedIndexChanged(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }

    }
}
