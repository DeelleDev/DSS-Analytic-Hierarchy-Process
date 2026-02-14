using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DSS_Lab1
{
	/// <summary>
	/// Логика взаимодействия для StartPage.xaml
	/// </summary>
	public partial class StartPage : Page
	{


		public List<TextBox> textBoxes = new List<TextBox>();

		public StartPage()
		{
			InitializeComponent();
		}


		private void Button_Click(object sender, RoutedEventArgs e)
		{


			if (problemName.Text == "" || levels.Text == "" || textBox1.Text == "" || (textBox2.Visibility == Visibility.Visible && textBox2.Text == ""))
			{
				MessageBox.Show("Заповніть всі поля!");
				return;
			}
			if (Convert.ToInt32(levels.Text) < 3 || Convert.ToInt32(levels.Text) > 9 || Convert.ToInt32(textBox1.Text) < 2 || Convert.ToInt32(textBox1.Text) > 10 || (textBox2.Visibility == Visibility.Visible && (Convert.ToInt32(textBox2.Text) < 2 || Convert.ToInt32(textBox2.Text) > 10)))
			{
				MessageBox.Show("Перевірте правильність заповнення полів!");
				return;
			}
			AHP.problemName = problemName.Text;
			AHP.levels = Convert.ToInt32(levels.Text) - 1;
			AHP.alternatives_q = Convert.ToInt32(textBox1.Text);
			AHP.criterias_q = new int[AHP.levels - 1];
			if (AHP.levels == 2)
			{
				AHP.criterias_q[0] = Convert.ToInt32(textBox2.Text);

				MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

				if (mainWindow != null)
				{
					mainWindow.TabCriteriasShow();
				}
			}
			else if (AHP.levels >= 3)
			{
				TabCriteriaLevelsShow();
			}
			problemName.IsEnabled = levels.IsEnabled = textBox1.IsEnabled = textBox2.IsEnabled = false;


			(sender as Button).Visibility = Visibility.Hidden;

		}

		public void TabCriteriaLevelsShow()
		{

			for (int i = 0; i < AHP.levels - 1; i++)
			{
				Label label = new Label();
				label.Content = $"Кількість критеріїв на рівні №{i + 2} (2-10): ";
				label.FontSize = 14;
				label.VerticalAlignment = VerticalAlignment.Center;
				label.Margin = new Thickness(0, 5, 0, 0);
				Grid.SetRow(label, i);
				grid.Children.Add(label);

				TextBox textBox = new TextBox();
				textBox.FontSize = 14;
				textBox.VerticalAlignment = VerticalAlignment.Center;
				textBox.HorizontalAlignment = HorizontalAlignment.Stretch;
				Grid.SetColumn(textBox, 1);
				Grid.SetRow(textBox, i);
				grid.Children.Add(textBox);
				textBoxes.Add(textBox);
			}
			tabItem2.Visibility = Visibility.Visible;
			tabControl.SelectedIndex = 1;
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{

			if (this.textBoxes.Any(x => x.Text == ""))
			{
				MessageBox.Show("Заповніть всі поля!");
				return;
			}
			try
			{
				if (this.textBoxes.Any(x => Convert.ToInt32(x.Text) < 2 || Convert.ToInt32(x.Text) > 10))
				{
					MessageBox.Show("Перевірте правильність заповнення полів!");
					return;
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Перевірте правильність заповнення полів!");
				return;
			}

			foreach (TextBox textBox in textBoxes)
			{
				textBox.IsEnabled = false;
			}

			for (int i = 0; i < AHP.criterias_q.Length; i++)
				AHP.criterias_q[i] = Convert.ToInt32(textBoxes[i].Text);
			MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

			if (mainWindow != null)
			{
				mainWindow.TabCriteriasShow();
			}


			tabControl.SelectedIndex = 0;
			(sender as Button).Visibility = Visibility.Hidden;
		}

		private void levels_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			if (textBox.Text == "" && ((e.Key < Key.D3 || e.Key > Key.D9) && e.Key != Key.Back && e.Key != Key.Delete))
			{
				e.Handled = true;
				return;
			}
			if (!((e.Key >= Key.D0 && e.Key <= Key.D9) || Keyboard.Modifiers == ModifierKeys.Control))
			{
				e.Handled = true;
				return;
			}
		}

		private void levels_TextChanged(object sender, TextChangedEventArgs e)
		{
			if ((sender as TextBox).Text == "3")
			{
				label4.Visibility = Visibility.Visible;
				textBox2.Visibility = Visibility.Visible;
			}
			else
			{
				label4.Visibility = Visibility.Hidden;
				textBox2.Visibility = Visibility.Hidden;
			}
		}

		private void textBox1_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			if (textBox.Text == "" && e.Key == Key.D0)
			{
				e.Handled = true;
				return;
			}
			if (!((e.Key >= Key.D0 && e.Key <= Key.D9) || Keyboard.Modifiers == ModifierKeys.Control))
			{
				e.Handled = true;
				return;
			}
		}

		private void textBox2_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			if (textBox.Text == "" && e.Key == Key.D0)
			{
				e.Handled = true;
				return;
			}
			if (!((e.Key >= Key.D0 && e.Key <= Key.D9) || Keyboard.Modifiers == ModifierKeys.Control))
			{
				e.Handled = true;
				return;
			}
		}
	}
}
