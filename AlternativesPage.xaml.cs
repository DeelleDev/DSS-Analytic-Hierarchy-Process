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
	/// Логика взаимодействия для AlternativesPage.xaml
	/// </summary>
	public partial class AlternativesPage : Page
	{
		public List<TextBox> textBoxes = new List<TextBox>();

		public AlternativesPage()
		{
			InitializeComponent();

			for (int i = 0; i < AHP.alternatives_q; i++)
			{ 
				Label label = new Label();
					label.FontSize = 14;
					label.VerticalAlignment = VerticalAlignment.Center;
					label.Margin = new Thickness(0, 5, 0, 0);
					Grid.SetRow(label, i);
					label.Content = String.Format("Назва альтернативи №{0}:", i + 1);

					CritGrid.Children.Add(label);

					TextBox textBox = new TextBox();
					textBox.FontSize = 14;
					textBox.VerticalAlignment = VerticalAlignment.Center;
					textBox.HorizontalAlignment = HorizontalAlignment.Stretch;
					Grid.SetColumn(textBox, 1);
					Grid.SetRow(textBox, i);
					CritGrid.Children.Add(textBox);
					textBoxes.Add(textBox);
				}
			}

		

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			if (this.textBoxes.Any(x => x.Text == ""))
			{
				MessageBox.Show("Заповніть всі поля!");
				return;
			}
			AHP.alternatives = new string[AHP.alternatives_q];
			for (int i = 0; i < AHP.alternatives_q; i++)
				AHP.alternatives[i] = textBoxes[i].Text;

			foreach (TextBox textBox in textBoxes)
			{
				textBox.IsEnabled = false;
			}
			MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

			if (mainWindow != null)
			{
				mainWindow.TabCompCritShowFirst();
			}

			(sender as Button).Visibility = Visibility.Hidden;
		}
	}
}
