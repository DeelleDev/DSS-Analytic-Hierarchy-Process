using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;

namespace DSS_Lab1
{
	/// <summary>
	/// Логика взаимодействия для MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		Button activeButton;

		StartPage startPage = new StartPage();
		CriteriasPage criteriasPage;
		AlternativesPage alternativesPage;
		CompCritPage compCritPage;
		CompAltPage compAltPage;
		ResultPage resultPage;
		public MainWindow()
		{
			InitializeComponent();
			activeButton = Button1;
			mainFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
			mainFrame.NavigationService.Navigate(startPage);

			
		}

		internal void TabCriteriasShow()
		{
			criteriasPage = new CriteriasPage();
			Button2.IsEnabled = true;
			mainFrame.NavigationService.Navigate(criteriasPage);

			Button2.Foreground = Brushes.White;
			Button2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

			activeButton = Button2;
		}

		internal void TabAlternativesShow()
		{
			alternativesPage = new AlternativesPage();
			Button3.IsEnabled = true;
			mainFrame.NavigationService.Navigate(alternativesPage);

			Button3.Foreground = Brushes.White;
			Button3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			activeButton = Button3;
		}
		internal void TabCompCritShowFirst()
		{
			compCritPage = new CompCritPage();
			Button4.IsEnabled = true;
			mainFrame.NavigationService.Navigate(compCritPage);

			Button4.Foreground = Brushes.White;
			Button4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			activeButton = Button4;
		}

		internal void TabCompAltShowFirst()
		{
			compAltPage = new CompAltPage();
			Button5.IsEnabled = true;
			mainFrame.NavigationService.Navigate(compAltPage);

			Button5.Foreground = Brushes.White;
			Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			activeButton = Button5;
		}

		internal void TabResultsShow()
		{
			resultPage = new ResultPage();
			Button6.IsEnabled = true;
			mainFrame.NavigationService.Navigate(resultPage);

			Button6.Foreground = Brushes.White;
			Button6.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			activeButton = Button6;
		}
		private void Button1_Click(object sender, RoutedEventArgs e)
		{
			mainFrame.NavigationService.Navigate(startPage);
			Button1.Foreground = Brushes.White;
			Button1.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
			activeButton.Foreground = Brushes.Black;
			activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

			activeButton = Button1;
		}

		private void Button2_Click(object sender, RoutedEventArgs e)
		{
			if (criteriasPage != null)
			{

				mainFrame.NavigationService.Navigate(criteriasPage);
				Button2.Foreground = Brushes.White;
				Button2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button2;
			}
		}

		private void Button3_Click(object sender, RoutedEventArgs e)
		{
			if (alternativesPage != null)
			{

				mainFrame.NavigationService.Navigate(alternativesPage);
				Button3.Foreground = Brushes.White;
				Button3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button3;
			}
		}

		private void Button4_Click(object sender, RoutedEventArgs e)
		{
			if (compCritPage != null)
			{

				mainFrame.NavigationService.Navigate(compCritPage);
				Button4.Foreground = Brushes.White;
				Button4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button4;
			}
		}

		private void Button5_Click(object sender, RoutedEventArgs e)
		{
			if (compAltPage != null)
			{

				mainFrame.NavigationService.Navigate(compAltPage);
				Button5.Foreground = Brushes.White;
				Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button5;
			}
		}

		private void Button6_Click(object sender, RoutedEventArgs e)
		{
			if (resultPage != null)
			{

				mainFrame.NavigationService.Navigate(resultPage);
				Button6.Foreground = Brushes.White;
				Button6.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button6;
			}
		}



		private void saveState_Click(object sender, RoutedEventArgs e)
		{
			SaveFileDialog sfd = new SaveFileDialog();
			sfd.Filter = "Data File|*.dat";
			sfd.Title = "Save state";
			sfd.FileName = "AHP_State.dat";
			if (sfd.ShowDialog() == true)
			{
				DataHandle dh = new DataHandle();
				dh.CollectData(compCritPage, compAltPage);

				string data = JsonConvert.SerializeObject(dh, Formatting.Indented);
				string filename = sfd.FileName;
				System.IO.File.WriteAllText(filename, data);
				MessageBox.Show("Стан збережено!");
			}
		}
		private void loadState_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Data File|*.dat";
			if (ofd.ShowDialog() == true)
			{
				if (AHP.problemName != null)
				{
					MessageBoxResult confirm = MessageBox.Show("Буде втрачено поточний стан!", "Загрузка", MessageBoxButton.OKCancel);
					if (confirm == MessageBoxResult.Cancel)
						return;
				}
				string filename = ofd.FileName;
				string data = System.IO.File.ReadAllText(filename);
				AHP.Reset();
				DataHandle dh = JsonConvert.DeserializeObject<DataHandle>(data);
				this.Hide();
				MainWindow f = new MainWindow();
				f.Show();
				f.LoadData(dh);
				this.Close();
			}
		}


		private void LoadData(DataHandle dh)
		{
			AHP.problemName = dh.problemName;
			AHP.levels = dh.levels;
			AHP.criterias_q = dh.criterias_q;
			AHP.alternatives_q = dh.alternatives_q;
			if (dh.alternatives != null)
				AHP.alternatives = dh.alternatives;
			if (dh.criterias != null)
				AHP.criterias = new List<string[]>(dh.criterias);
			if (dh.results.Count != 0)
			{
				AHP.results = new List<KeyValuePair<string, double>>(dh.results);
				AHP.SortResults(false);
			}
			List<PairedMatrix> matrixes = new List<PairedMatrix>();

			for (int i = 0; i < dh.matrixs.Count; i++)
			{
				string[,] matrix = dh.matrixs[i].Value;
				double[,] res = new double[matrix.GetLength(0), matrix.GetLength(1)];
				for (int k = 0; k < matrix.GetLength(0); k++)
					for (int s = 0; s < matrix.GetLength(1); s++)
					{
						string v = matrix[k, s];
						if (v.Contains("/"))
							res[k, s] = Convert.ToDouble(matrix[k, s].Substring(0, matrix[k, s].IndexOf("/"))) / Convert.ToDouble(matrix[k, s].Substring(matrix[k, s].IndexOf("/") + 1));
						else
							res[k, s] = Convert.ToDouble(matrix[k, s]);
					}
				matrixes.Add(new PairedMatrix(dh.matrixs[i].Key, res));
			}

			for (int i = 0; i < dh.criteriasComparison.Count; i++)
			{
				List<PairedMatrix> lpm = new List<PairedMatrix>();
				for (int j = 0; j < dh.criteriasComparison[i].Count; j++)
				{
					string[,] matrix = dh.criteriasComparison[i][j].Value;
					double[,] res = new double[matrix.GetLength(0), matrix.GetLength(1)];
					for (int k = 0; k < matrix.GetLength(0); k++)
						for (int s = 0; s < matrix.GetLength(1); s++)
						{
							string v = matrix[k, s];
							if (v.Contains("/"))
								res[k, s] = Convert.ToDouble(matrix[k, s].Substring(0, matrix[k, s].IndexOf("/"))) / Convert.ToDouble(matrix[k, s].Substring(matrix[k, s].IndexOf("/") + 1));
							else
								res[k, s] = Convert.ToDouble(matrix[k, s]);
						}
					lpm.Add(new PairedMatrix(dh.criteriasComparison[i][j].Key, res));
				}
				AHP.criteriasComparison.Add(new List<PairedMatrix>(lpm));
			}

			// Початок

			startPage.problemName.Text = dh.problemName;
			startPage.levels.Text = (dh.levels + 1).ToString();
			startPage.textBox1.Text = dh.alternatives_q.ToString();
			if (dh.levels == 2)
				startPage.textBox2.Text = dh.criterias_q[0].ToString();
			startPage.problemName.IsEnabled = startPage.levels.IsEnabled = startPage.textBox1.IsEnabled = startPage.textBox2.IsEnabled = false;
			((Button)((StackPanel)((TabItem)startPage.tabControl.Items[0]).Content).Children[2]).Visibility = Visibility.Hidden;

			if (dh.levels >= 3 && dh.criterias_q != null)
			{
				startPage.tabItem2.Visibility = Visibility.Visible;

				startPage.TabCriteriaLevelsShow();

				for (int i = 0; i < startPage.textBoxes.Count; i++)
				{
					startPage.textBoxes[i].Text = dh.criterias_q[i].ToString();
					startPage.textBoxes[i].IsEnabled = false;
				}
				((Button)((StackPanel)startPage.tabItem2.Content).Children[1]).Visibility = Visibility.Hidden;
				startPage.tabControl.SelectedIndex = 1;
			}


			criteriasPage = new CriteriasPage();
			Button2.IsEnabled = true;
			Button2.Foreground = Brushes.Black;
			Button2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			// Критерії
			if (dh.criterias == null || dh.criterias.Count == 0)
			{
				if (dh.levels >= 3)
				{
					startPage.tabControl.SelectedIndex = 1;


				}

				mainFrame.NavigationService.Navigate(criteriasPage);

				Button2.Foreground = Brushes.White;
				Button2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button2;
				return;

			}
			int ind = 0;
			for (int i = 0; i < dh.criterias.Count; i++)
				for (int j = 0; j < dh.criterias[i].Length; j++)
				{
					criteriasPage.textBoxes[ind].Text = dh.criterias[i][j];
					criteriasPage.textBoxes[ind].IsEnabled = false;

					ind++;
				}

			criteriasPage.button.Visibility = Visibility.Hidden;

			alternativesPage = new AlternativesPage();
			Button3.IsEnabled = true;
			Button3.Foreground = Brushes.Black;
			Button3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			// Альтернативи
			if (dh.alternatives == null)
			{
				mainFrame.NavigationService.Navigate(alternativesPage);

				Button3.Foreground = Brushes.White;
				Button3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button3;

				return;
			}
			for (int i = 0; i < dh.alternatives.Length; i++)
			{
				alternativesPage.textBoxes[i].Text = dh.alternatives[i];
				alternativesPage.textBoxes[i].IsEnabled = false;

			}
			alternativesPage.button.Visibility = Visibility.Hidden;

			compCritPage = new CompCritPage();
			Button4.IsEnabled = true;
			Button4.Foreground = Brushes.Black;
			Button4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			// Порівняння критеріїв
			if (dh.criteriasComparison.Count == 0)
			{
				mainFrame.NavigationService.Navigate(compCritPage);

				Button4.Foreground = Brushes.White;
				Button4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button4;
				return;
			}
			int alt_q = 0;
			if (dh.criteriasComparison.Count == AHP.levels)
				alt_q = 1;

			TabItem tabp = new TabItem();
			for (int i = 0; i < dh.criteriasComparison.Count - alt_q; i++)
			{
				for (int j = 0; j < dh.criteriasComparison[i].Count; j++)
				{
					if (i != 0 || j != 0)
					{
						compCritPage.curCriteria = dh.criteriasComparison[i][j].Key;
						tabp = new TabItem();
						compCritPage.tabControl.Items.Add(tabp);
						compCritPage.TabCompCritShow(ref tabp);
					}
					string[,] matrix = dh.criteriasComparison[i][j].Value;
					for (int k = 0; k < matrix.GetLength(0) - 1; k++)
						for (int s = k + 1; s < matrix.GetLength(1); s++)
						{
							compCritPage.tboxes[s, k].Text = matrix[k, s];
						}
					if (i == 0 && j == 0)
					{
						((StackPanel)((ScrollViewer)((TabItem)compCritPage.tabControl.Items[0]).Content).Content)
							.Children[((StackPanel)((ScrollViewer)((TabItem)compCritPage.tabControl.Items[0]).Content).Content).Children.Count - 1].Visibility = Visibility.Hidden;
						foreach (var obj in ((Grid)((StackPanel)((ScrollViewer)((TabItem)compCritPage.tabControl.Items[0]).Content).Content).Children[2]).Children)
						{
							if (obj is TextBox)
							{
								((TextBox)obj).IsEnabled = false;
							}

						}
					}
					else
					{
						((StackPanel)((ScrollViewer)tabp.Content).Content)
							.Children[((StackPanel)((ScrollViewer)tabp.Content).Content).Children.Count - 1].Visibility = Visibility.Hidden;

						foreach (var obj in ((Grid)((StackPanel)((ScrollViewer)tabp.Content).Content).Children[2]).Children)
						{
							if (obj is TextBox)
							{
								((TextBox)obj).IsEnabled = false;
							}

						}
					}
				}
				compCritPage.lvl++;
			}
			if (alt_q == 0 && dh.criteriasComparison.Count != (AHP.levels - 1))
			{
				bool done = false;
				for (int i = 0; i < dh.criterias.Count; i++)
					for (int j = 0; j < dh.criterias[i].Length; j++)
						if (dh.criterias[i][j] == ((TabItem)compCritPage.tabControl.Items[compCritPage.tabControl.Items.Count - 1]).Tag.ToString())
						{
							compCritPage.curCriteria = dh.criterias[i][j];
							tabp = new TabItem();
							compCritPage.tabControl.Items.Add(tabp);
							compCritPage.TabCompCritShow(ref tabp);
							done = true;
						}
				if (!done)
				{
					compCritPage.curCriteria = dh.criterias[0][0];
					tabp = new TabItem();
					compCritPage.tabControl.Items.Add(tabp);
					compCritPage.TabCompCritShow(ref tabp);
				}
			}

			if (dh.matrixs != null && dh.matrixs.Count != 0)
				foreach (KeyValuePair<string, string[,]> m in dh.matrixs)
					for (int l = 0; l < dh.criterias.Count - 1; l++)
						foreach (string c in dh.criterias[l])
							if (m.Key == c)
							{
								for (int i = 0; i < dh.matrixs.Count; i++)
								{
									string[,] matrix = dh.matrixs[i].Value;
									for (int k = 0; k < matrix.GetLength(0) - 1; k++)
										for (int s = k + 1; s < matrix.GetLength(1); s++)
										{
											compCritPage.tboxes[s, k].Text = matrix[k, s];
										}

									((StackPanel)((ScrollViewer)tabp.Content).Content).Children[((StackPanel)((ScrollViewer)tabp.Content).Content).Children.Count - 1].Visibility = Visibility.Hidden;
									foreach (var obj in ((Grid)((StackPanel)((ScrollViewer)tabp.Content).Content).Children[2]).Children)
									{
										if (obj is TextBox)
										{
											((TextBox)obj).IsEnabled = false;
										}

									}

								}
								for (int i = 0; i < dh.criterias.Count - 1; i++)
								{
									bool done = false;
									for (int j = 0; j < dh.criterias[i].Length; j++)
										if (dh.criterias[i][j] == ((TabItem)compCritPage.tabControl.Items[compCritPage.tabControl.Items.Count - 1]).Tag.ToString() && !done && dh.criteriasComparison.Count != (AHP.levels - 1))
										{
											compCritPage.curCriteria = dh.criterias[i][j+1];
											tabp = new TabItem();
											compCritPage.tabControl.Items.Add(tabp);
											compCritPage.TabCompCritShow(ref tabp);
											done = true;
										}
								}

							}




			// Порівняння альтернатив
			if ((dh.matrixs != null && dh.matrixs.Any(x => !dh.criterias[dh.criterias.Count - 1].Contains(x.Key))) || compCritPage.tabControl.Items.Count != (AHP.criterias_q.Sum() - AHP.criterias_q[AHP.criterias_q.Length - 1] + 1))
			{

				mainFrame.NavigationService.Navigate(compCritPage);

				Button4.Foreground = Brushes.White;
				Button4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button4;

				compCritPage.tabControl.SelectedItem = compCritPage.tabControl.Items[compCritPage.tabControl.Items.Count - 1];
				return;
			}
			else if ((dh.matrixs == null || dh.matrixs.Count == 0) && dh.criteriasComparison[dh.criteriasComparison.Count - 1][0].Key != dh.criterias[dh.criterias.Count - 1][0] && dh.criteriasComparison.Count == (AHP.levels - 1))
			{
				compAltPage = new CompAltPage();
				Button5.IsEnabled = true;
				Button5.Foreground = Brushes.Black;
				Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				mainFrame.NavigationService.Navigate(compAltPage);

				Button5.Foreground = Brushes.White;
				Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button5;
				return;
			}

			if (compAltPage == null && compCritPage.tabControl.Items.Count == (AHP.criterias_q.Sum() - AHP.criterias_q[AHP.criterias_q.Length - 1] + 1))
{
				compAltPage = new CompAltPage();
				Button5.IsEnabled = true;
				Button5.Foreground = Brushes.Black;
				Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));
			}			
			int count = (dh.matrixs == null || dh.matrixs.Count == 0) ? dh.criteriasComparison[dh.criteriasComparison.Count - 1].Count : dh.matrixs.Count;
			for (int i = 0; i < count; i++)
			{
				if (i != 0)
				{
					compAltPage.curCriteria = dh.criterias[dh.criterias.Count - 1][i];
					tabp = new TabItem();
					compAltPage.tabControl.Items.Add(tabp);
					compAltPage.TabCompAltShow(ref tabp);
				}
				string[,] matrix = (dh.matrixs == null || dh.matrixs.Count == 0) ? dh.criteriasComparison[dh.criteriasComparison.Count - 1][i].Value : dh.matrixs[i].Value;
				for (int k = 0; k < matrix.GetLength(0) - 1; k++)
					for (int s = k + 1; s < matrix.GetLength(1); s++)
					{
						compAltPage.tboxes[s, k].Text = matrix[k, s];
					}
				if (i == 0)
				{

					((StackPanel)((ScrollViewer)((TabItem)compAltPage.tabControl.Items[0]).Content).Content)
							.Children[((StackPanel)((ScrollViewer)((TabItem)compAltPage.tabControl.Items[0]).Content).Content).Children.Count - 1].Visibility = Visibility.Hidden;
					
					foreach(var obj in ((Grid)((StackPanel)((ScrollViewer)((TabItem)compAltPage.tabControl.Items[0]).Content).Content).Children[2]).Children)
					{
						if (obj is TextBox)
						{
							((TextBox)obj).IsEnabled = false;
						}

					}
					
				}
				else
				{
					((StackPanel)((ScrollViewer)tabp.Content).Content)
							.Children[((StackPanel)((ScrollViewer)tabp.Content).Content).Children.Count - 1].Visibility = Visibility.Hidden;


					foreach (var obj in ((Grid)((StackPanel)((ScrollViewer)tabp.Content).Content).Children[2]).Children)
					{
						if (obj is TextBox)
						{
							((TextBox)obj).IsEnabled = false;
						}

					}
				}
			}
			if (dh.matrixs != null && dh.matrixs.Count != 0)
			{
				bool done = false;
				for (int i = 0; i < dh.criterias[dh.criterias.Count - 1].Length; i++)
					if (((TabItem)compAltPage.tabControl.Items[compAltPage.tabControl.Items.Count - 1]).Tag.ToString() == dh.criterias[dh.criterias.Count - 1][i] && !done)
					{
						compAltPage.curCriteria = dh.criterias[dh.criterias.Count - 1][i+1];
						tabp = new TabItem();
						compAltPage.tabControl.Items.Add(tabp);
						compAltPage.TabCompAltShow(ref tabp);
						done = true;
					}
			}

			//Результати
			if (dh.results == null || dh.results.Count == 0)
			{
				mainFrame.NavigationService.Navigate(compAltPage);

				Button5.Foreground = Brushes.White;
				Button5.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000B4"));
				activeButton.Foreground = Brushes.Black;
				activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC8C8C8"));

				activeButton = Button5;

				compAltPage.tabControl.SelectedItem = compAltPage.tabControl.Items[compAltPage.tabControl.Items.Count - 1];
				return;
			}
			TabResultsShow();
		}

	}




}
