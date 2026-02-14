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
	/// Логика взаимодействия для CriteriasPage.xaml
	/// </summary>
	public partial class CriteriasPage : Page
	{

		public List<TextBox> textBoxes = new List<TextBox>();
		public CriteriasPage()
		{
			InitializeComponent();


			int i = 0;
			for (int j = 0; j < AHP.criterias_q.Length; j++)
			{
				for (int k = 0; k < AHP.criterias_q[j]; k++)
				{
					Label label = new Label();
					label.FontSize = 14;
					label.VerticalAlignment = VerticalAlignment.Center;
					label.Margin = new Thickness(0, 5, 0, 0);
					Grid.SetRow(label, i);
					if (AHP.levels == 2)
						label.Content = String.Format("Назва критерія №{0}:", k + 1);
					else
						label.Content = String.Format("критерій {0}-го рівня №{1}:", j + 1, k + 1);
					CritGrid.Children.Add(label);

					TextBox textBox = new TextBox();
					textBox.FontSize = 14;
					textBox.VerticalAlignment = VerticalAlignment.Center;
					textBox.HorizontalAlignment = HorizontalAlignment.Stretch;
					Grid.SetColumn(textBox, 1);
					Grid.SetRow(textBox, i);
					CritGrid.Children.Add(textBox);
					textBoxes.Add(textBox);
					i++;
				}
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			if (this.textBoxes.Any(x => x.Text == ""))
			{
				MessageBox.Show("Заповніть всі поля!");
				return;
			}
			AHP.criterias.Clear();
			int ind = 0;
			for (int i = 0; i < AHP.criterias_q.Length; i++)
			{
				string[] crits = new string[AHP.criterias_q[i]];
				for (int j = 0; j < crits.Length; j++)
				{
					crits[j] = textBoxes[ind].Text;
					ind++;
				}
				AHP.criterias.Add(crits);
			}

			foreach (TextBox textBox in textBoxes)
			{
				textBox.IsEnabled = false;
			}
			MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

			if (mainWindow != null)
			{
				mainWindow.TabAlternativesShow();
			}

			(sender as Button).Visibility = Visibility.Hidden;
		}
	}
}
