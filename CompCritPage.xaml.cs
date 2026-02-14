using System;
using System.Collections.Generic;
using System.Data;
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
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DSS_Lab1
{
	/// <summary>
	/// Логика взаимодействия для CompCritPage.xaml
	/// </summary>
	public partial class CompCritPage : Page
	{

		public int lvl;
		public string curCriteria;
		List<PairedMatrix> matrixes = new List<PairedMatrix>();
		public TextBox[,] tboxes;
		Grid table;

		List<TextBox> tboxesVectors = new List<TextBox>();
		List<TextBox> tboxesWeights = new List<TextBox>();
		Label labelCR;
		Label labelMessage;

		public CompCritPage()
		{
			InitializeComponent();

			lvl = 0;
			curCriteria = AHP.problemName;
			TabItem tab = new TabItem();
			tabControl.Items.Add(tab);
			TabCompCritShow(ref tab);
		}

		public event EventHandler t_text_changed;
		public virtual void Ont_text_changed(object sender, EventArgs e)
		{
			t_text_changed?.Invoke(this, e);
			TextBox tbox = sender as TextBox;
			int tJ = Convert.ToInt32(tbox.Tag.ToString().Substring(0, tbox.Tag.ToString().IndexOf("-")));
			int tI = Convert.ToInt32(tbox.Tag.ToString().Substring(tbox.Tag.ToString().IndexOf("-") + 1));
			tboxes[tI, tJ].TextChanged -= Ont_text_changed;
			try
			{
				if (!tbox.Text.Contains("/"))
				{
					if (tbox.Text == "1")
						tboxes[tI, tJ].Text = "1";
					else
						tboxes[tI, tJ].Text = "1/" + tbox.Text;
				}
				else if (tbox.Text.Length == 0)
					tboxes[tI, tJ].Text = "";
				else if (tbox.Text.Substring(0, tbox.Text.IndexOf("/")) == "1")
					tboxes[tI, tJ].Text = tbox.Text.Substring(tbox.Tag.ToString().IndexOf("-") + 1);
				else
					tboxes[tI, tJ].Text = tbox.Text.Substring(tbox.Text.IndexOf("/") + 1).ToString() + "/" + tbox.Text.Substring(0, tbox.Text.IndexOf("/")).ToString();

				int q = AHP.criterias[lvl].Length;
				double[,] matrix = new double[q, q];
				for (int j = 0; j < q; j++)
					matrix[j, j] = 1;
				for (int i = 0; i < q - 1; i++)
					for (int j = i + 1; j < q; j++)
					{
						double value = ParseValue(tboxes[j, i].Text);

						matrix[i, j] = value;
						matrix[j, i] = 1.0 / value;
						if (matrix[i, j] == 0 || Double.IsInfinity(matrix[i, j]))
						{
							return;
						}
					}
				PairedMatrix pairedMatrix = new PairedMatrix(curCriteria, AHP.criterias[lvl], matrix);
				for (int k = 0; k < pairedMatrix.GetWeightsRow().Length; k++) {
					tboxesVectors[k].Text = Math.Round(pairedMatrix.GetGeomMeanVectorRow()[k], 3).ToString();
					tboxesWeights[k].Text = Math.Round(pairedMatrix.GetWeightsRow()[k], 2).ToString();

				}
				labelCR.Content = "CR: " + Math.Round(pairedMatrix.GetCR(),4);
				if (pairedMatrix.GetCR() <= 0.1)
				{
					labelMessage.Content = "Матриця порівнянь узгоджена, оскільки CR <= 0.1.\nОцінки не потребують уточнення.";
									}
				else
				{
					labelMessage.Content = "Матриця порівнянь погано узгоджена, оскільки CR > 0.1.\nПотрібно змінити оцінки порівняння.";
				}

			}
			catch { }
			tboxes[tI, tJ].TextChanged += Ont_text_changed;
		}

		public void TabCompCritShow(ref TabItem tab)
		{
			tab.FontSize = 16;

			tboxes = new TextBox[AHP.criterias[lvl].Length, AHP.criterias[lvl].Length];
			if (lvl == 0)
{
				tab.Header = "Основна ціль";
				tab.Tag = "Основна ціль";

			}
			else
{
				tab.Header = String.Format("Критерій \"{0}\"", curCriteria);
				tab.Tag = curCriteria;

			}
			// Створення ScrollViewer
			ScrollViewer scrollViewer = new ScrollViewer();
			scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;

			// Створення StackPanel
			StackPanel stackPanel = new StackPanel();
			stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

			// Створення Label
			Label compCrit = new Label();
			compCrit.Content = "Порівняння критеріїв";
			compCrit.VerticalAlignment = VerticalAlignment.Top;
			compCrit.HorizontalAlignment = HorizontalAlignment.Center;
			compCrit.FontSize = 16;
			compCrit.Margin = new Thickness(0, 5, 0, 5);
			stackPanel.Children.Add(compCrit);

			// Створення Grid
			table = new Grid();
			table.HorizontalAlignment = HorizontalAlignment.Center;
			table.VerticalAlignment = VerticalAlignment.Center;
			for (int i = 0; i < 12; i++)
			{
				table.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
			}
			for (int i = 0; i < 10; i++)
			{
				table.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
			}

			int Count = AHP.criterias[lvl].Length + 1;

			Label compCrit1 = new Label();

			if (AHP.levels >= 3)
			{
				compCrit1.VerticalAlignment = VerticalAlignment.Top;
				compCrit1.HorizontalAlignment = HorizontalAlignment.Center;
				compCrit1.FontSize = 18;
				compCrit1.FontWeight = FontWeights.Bold;
				compCrit1.FontStyle = FontStyles.Italic;

				compCrit1.Margin = new Thickness(0, 0, 0, 5);

				compCrit.Content += String.Format(" {0}-го рівня", lvl + 1);
				if (lvl > 0)
				{
					compCrit.Content += String.Format(" за критерієм:");
					compCrit1.Content = curCriteria;
				}

			}
			stackPanel.Children.Add(compCrit1);

			table.Children.Add(genTextBox(0, "X", 0, 0));

			for (int k = 0; k < AHP.criterias[lvl].Length; k++)
			{
				string text = AHP.criterias[lvl][k];

				table.Children.Add(genTextBox(0, text, 0, k + 1));
				table.Children.Add(genTextBox(0, text, k + 1, 0));
			}
			table.Children.Add(genTextBox(0, "Власний\nвектор", Count, 0));
			table.Children.Add(genTextBox(0, "Вага", Count + 1, 0));



			for (int i = 1; i < Count; i++)
				for (int j = 1; j < Count; j++)
				{
					int tI = i - 1;
					int tJ = j - 1;
					if (tI == tJ)
					{
						tboxes[tJ, tI] = genTextBox(1, "1", j, i, tJ.ToString() + "-" + tI.ToString());
					}
					else
					{
						tboxes[tJ, tI] = genTextBox(2, "", j, i, tJ.ToString() + "-" + tI.ToString());
					}
					tboxes[tJ, tI].TextChanged += Ont_text_changed;
					table.Children.Add(tboxes[tJ, tI]);
				}

			tboxesVectors.Clear();
			tboxesWeights.Clear();

			for (int i = 1; i < Count; i++) { 
				TextBox textBox = genTextBox(1, "", Count, i,"noSave");
				tboxesVectors.Add(textBox);
				table.Children.Add(textBox);
				textBox = genTextBox(1, "", Count + 1, i, "noSave");
				tboxesWeights.Add(textBox);	
				table.Children.Add(textBox);
			}

			stackPanel.Children.Add(table);


			Label l1 = new Label();
			l1.Content = "CR: ";
			l1.VerticalAlignment = VerticalAlignment.Top;
			l1.HorizontalAlignment = HorizontalAlignment.Center;
			l1.FontSize = 16;
			l1.Margin = new Thickness(0, 5, 0, 5);
			stackPanel.Children.Add(l1);
			labelCR = l1;

			Label l2 = new Label();
			l2.Content = "Почніть заповнювати матрицю парних порівнянь,\nщоб отримати розрахунок узгодженості оцінок";
			l2.VerticalAlignment = VerticalAlignment.Top;
			l2.HorizontalAlignment = HorizontalAlignment.Center;
			l2.HorizontalContentAlignment = HorizontalAlignment.Center;
			l2.FontSize = 16;
			l2.Margin = new Thickness(0, 0, 0, 5);
			stackPanel.Children.Add(l2);
			labelMessage = l2;


			Button button = new Button();
			button.HorizontalAlignment = HorizontalAlignment.Center;
			button.VerticalAlignment = VerticalAlignment.Center;
			button.Content = "Далі";
			button.FontSize = 16;
			button.FontWeight = FontWeights.Bold;
			button.Padding = new Thickness(10, 5, 10, 5);
			button.BorderThickness = new Thickness(1);
			button.Margin = new Thickness(0, 5, 0, 0);
			button.Click += btnCompCrit_Click;
			stackPanel.Children.Add(button);

			// Додавання StackPanel у ScrollViewer
			scrollViewer.Content = stackPanel;

			// Додавання ScrollViewer в вікно
			tab.Content = scrollViewer;
		}

		private void btnCompCrit_Click(object sender, EventArgs e)
		{
			int q = AHP.criterias[lvl].Length;
			double[,] matrix = new double[q, q];
			for (int j = 0; j < q; j++)
				matrix[j, j] = 1;
			for (int i = 0; i < q - 1; i++)
				for (int j = i + 1; j < q; j++)
				{
					double value = ParseValue(tboxes[j, i].Text);

					matrix[i, j] = value;
					matrix[j, i] = 1.0 / value;
					if (matrix[i, j] == 0 || Double.IsInfinity(matrix[i, j]))
					{
						MessageBox.Show("Перевірте правильність заповнення полів!");
						return;
					}
				}
			matrixes.Add(new PairedMatrix(curCriteria, AHP.criterias[lvl], matrix));

			int Count = AHP.criterias[lvl].Length + 1;
			for (int i = 1; i < Count; i++)
				for (int j = 1; j < Count; j++)
				{
					int tI = i - 1;
					int tJ = j - 1;
					tboxes[tJ, tI].IsEnabled = false;
				}


			// якщо головний критерій на поточному рівні - останній
			if (curCriteria == AHP.problemName || Array.IndexOf(AHP.criterias[lvl - 1], curCriteria) == AHP.criterias[lvl - 1].Length - 1)
			{
				AHP.criteriasComparison.Add(new List<PairedMatrix>(matrixes));
				// перейти до слід. рівень критеріїв або на слід. форму
				if (lvl == AHP.levels - 2)
				{
					matrixes.Clear();
					MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

					if (mainWindow != null)
					{
						mainWindow.TabCompAltShowFirst();
					}
				}
				else
				{
					lvl++;
					curCriteria = AHP.criterias[lvl - 1][0];

					TabItem tabp = new TabItem();
					tabControl.Items.Add(tabp);
					matrixes.Clear();
					TabCompCritShow(ref tabp);
					tabControl.SelectedIndex = tabControl.Items.Count-1;
				}
			}
			else
			{
				curCriteria = AHP.criterias[lvl - 1][Array.IndexOf(AHP.criterias[lvl - 1], curCriteria) + 1];
				TabItem tabp = new TabItem();
				tabControl.Items.Add(tabp);
				TabCompCritShow(ref tabp);
				tabControl.SelectedIndex = tabControl.Items.Count - 1;
			}

			(sender as Button).Visibility = Visibility.Hidden;

		}

		public TextBox genTextBox(int style, string text, int col, int row, string tag = null)
		{
			TextBox tb = new TextBox();
			tb.Tag = tag;
			tb.MaxLength = 15;
			tb.MinWidth = 50;
			tb.MinHeight = 50;
			tb.Text = text;
			tb.FontSize = 16;
			tb.FontWeight = FontWeights.Bold;
			tb.VerticalContentAlignment = VerticalAlignment.Center;
			tb.HorizontalContentAlignment = HorizontalAlignment.Center;
			Grid.SetColumn(tb, col);
			Grid.SetRow(tb, row);

			switch (style)
			{
				case 0:
					tb.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFABADB3"));
					tb.BorderBrush = System.Windows.Media.Brushes.Black;
					tb.IsEnabled = false;
					break;
				case 1:
					tb.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3E3E3"));
					tb.BorderBrush = System.Windows.Media.Brushes.Black;
					tb.IsEnabled = false;
					break;
				case 2:
					tb.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF707070"));
					break;
			}
			return tb;
		}

		public double ParseValue(string s)
		{
			double res = 0.0;
			if (s.Contains("/"))
			{
				double numer = Convert.ToDouble(s.Substring(0, s.IndexOf("/")));
				double denom = Convert.ToDouble(s.Substring(s.IndexOf("/") + 1));
				res = numer / denom;
			}
			else
				res = Convert.ToDouble(s);
			return res;
		}
	}
}
