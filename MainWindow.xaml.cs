using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace penzvalto
{
	public partial class MainWindow : Window
	{
		bool enged = false;
		Dictionary<string, double> atvaltasi = new Dictionary<string, double>
		{
			{ "EUR", 400.0 },
			{ "USD", 370.0 },
			{ "GBP", 450.0 }
		};

		public MainWindow()
		{
			InitializeComponent();
			if (chkReverse.IsChecked==true)
			{
				AtvaltText.Text = "Ft";
			}
			else
						{
				AtvaltText.Text = "";
			}
		}

		private void btnConvert_Click(object sender, RoutedEventArgs e)
		{
			ConvertSingle();

			AtvaltText.Text = "";
		}

		private void btnAll_Click(object sender, RoutedEventArgs e)
		{
			ConvertAll();
		}

		private void ConvertSingle()
		{
			if (!ValidateInput(out double menny)) return;

			string currency = ((ComboBoxItem)valasztVal.SelectedItem)?.Content.ToString() ?? "EUR";
			bool reverse = chkReverse.IsChecked == true;
			bool fee = chkFee.IsChecked == true;

			double eredm;
			if (!reverse)
			{

				eredm = menny / atvaltasi[currency];
				if (fee) eredm *= 0.95;
				txteredm.Text = $"{eredm:0.##} {currency}";
				lstHistory.Items.Add($"{menny} Ft - {eredm:0.##} {currency}");
			}
			else
			{
				eredm = menny * atvaltasi[currency];
				if (fee) eredm *= 0.95;
				txteredm.Text = $"{eredm:0.##} Ft";
				lstHistory.Items.Add($"{menny} {currency} - {eredm:0.##} Ft");
			}
		}

		private void ConvertAll()
		{
			if (!ValidateInput(out double menny)) return;

			bool reverse = chkReverse.IsChecked == true;
			bool fee = chkFee.IsChecked == true;
			List<string> eredmenyek = new List<string>();

			if (!reverse)
			{
				foreach (var pair in atvaltasi)
				{
					double val = menny / pair.Value;
					if (fee) val *= 0.95;
					eredmenyek.Add($"{val:0.##} {pair.Key}");
				}
				txteredm.Text = $"{menny} Ft = " + string.Join(", ", eredmenyek);
				lstHistory.Items.Add($"{menny} Ft → {string.Join(", ", eredmenyek)}");
			}
			else
			{
				foreach (var pair in atvaltasi)
				{
					double valut = menny * pair.Value;
					if (fee) valut *= 0.95;
					eredmenyek.Add($"{valut:0.##} Ft ({pair.Key})");
				}
				txteredm.Text = $"{menny} [valuta] = " + string.Join(", ", eredmenyek);
				lstHistory.Items.Add($"{menny} → {string.Join(", ", eredmenyek)}");
			}
		}

		private bool ValidateInput(out double menny)
		{
			txteredm.Text = "";
			if (!double.TryParse(txtAmount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out menny))
			{
				MessageBox.Show("Adj meg számot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
				txtAmount.Focus();
				return false;
			}
			return true;
		}

		private void btnClear_Click(object sender, RoutedEventArgs e)
		{
			txtAmount.Text = "";
			txteredm.Text ="";
		}
		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				ConvertSingle();
			}
			else if (e.Key == Key.Escape)
			{
				btnClear_Click(sender, e);
			}
		}
	}
}