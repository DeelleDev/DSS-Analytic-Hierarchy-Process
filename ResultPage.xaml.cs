using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DSS_Lab1
{
	/// <summary>
	/// Логика взаимодействия для ResultPage.xaml
	/// </summary>
	public partial class ResultPage : Page
	{
		public ResultPage()
		{
			InitializeComponent();
			ClearTab();
			FillTab();
			radioButton1.IsChecked = true;
		}
		private void ClearTab()
		{
			grid.Children.Clear();
		}
		private void FillTab()
		{

			for (int i = 0; i < AHP.results.Count; i++)
			{

				// Створення елементів
				Label label = new Label();
				label.Content = AHP.results[i].Key;
				label.FontSize = 14;
				label.VerticalAlignment = VerticalAlignment.Center;
				label.Margin = new Thickness(0, 5, 0, 0);
				Grid.SetColumn(label, 0);
				Grid.SetRow(label, i);

				ProgressBar progressBar = new ProgressBar();
				progressBar.VerticalAlignment = VerticalAlignment.Center;
				progressBar.Height = 20;
				progressBar.Margin = new Thickness(20, 0, 20, 0);
				progressBar.Maximum = 10000;
				progressBar.Value = Convert.ToInt32(AHP.results[i].Value * progressBar.Maximum);
				Grid.SetColumn(progressBar, 1);
				Grid.SetRow(progressBar, i);

				TextBox textBox = new TextBox();
				textBox.FontSize = 14;
				textBox.VerticalAlignment = VerticalAlignment.Center;
				textBox.Width = 80;
				textBox.IsEnabled = false;
				textBox.Text = Math.Round(AHP.results[i].Value, 4).ToString();
				Grid.SetColumn(textBox, 2);
				Grid.SetRow(textBox, i);

				// Додавання елементів до Grid
				grid.Children.Add(label);
				grid.Children.Add(progressBar);
				grid.Children.Add(textBox);
			}
			
		}

		private void radioButton2_Checked(object sender, RoutedEventArgs e)
		{
			radioButton1.IsChecked = false;
			AHP.SortResults(true);
			ClearTab();
			FillTab();
		}

		private void radioButton1_Checked(object sender, RoutedEventArgs e)
		{
			radioButton2.IsChecked = false;
			AHP.SortResults(false);
			ClearTab();
			FillTab();
		}
	}
}
