using Microsoft.Win32;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DOAXVV_Patch {
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window {

		DOAXVV? app = null;

		public MainWindow() {
			InitializeComponent();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e) {
			RegistryKey? key;
			key = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Steam App 958260", false);
			if (key == null)
				return;

			var path = key.GetValue("InstallLocation")?.ToString();
			if (path == null)
				return;

			path = Path.Combine(path, "DOAX_VV.exe");
			ResetApp(path);
		}

		private void ResetApp(string path) {
			app = DOAXVV.Load(path);
			if (app == null) {
				MessageBox.Show(
					this,
					"Failed to read data of DOAX_VV.exe\n",
					$"{Title}: Error",
					MessageBoxButton.OK,
					MessageBoxImage.Error
				);
				boxPath.Text = null;
				return;
			}
			boxPath.Text = path;
			ShowInfo();
		}

		private void ShowInfo() {
			if (app == null)
				return;
			app.Get(out float fovMin, out float fovMax, out uint w, out uint h);
			var fovMinA = fovMin * 180.0 / Math.PI;
			var fovMaxA = fovMax * 180.0 / Math.PI;
			boxFovMin.Text = fovMinA.ToString("F2");
			boxFovMax.Text = fovMaxA.ToString("F2");
			boxWidth.Text = w.ToString();
			boxHeight.Text = h.ToString();
		}

		private void Button_Select_Click(object sender, RoutedEventArgs e) {
			var dialog = new OpenFileDialog {
				FileName = "DOAX_VV",
				DefaultExt = ".exe",
				Filter = "DOAX Venus Vacation (.exe)|*.exe"
			};
			bool? result = dialog.ShowDialog();

			if (result == true) {
				ResetApp(dialog.FileName);
			}
		}

		private void Button_Reload_Click(object sender, RoutedEventArgs e) {
			ResetApp(boxPath.Text);
		}

		private void Button_Apply_Click(object sender, RoutedEventArgs e) {
			if (app == null) {
				MessageBox.Show(this, "DOAX_VV.exe not loaded yet.", $"{Title}: Info", MessageBoxButton.OK, MessageBoxImage.Information);
				return;
			}

			bool valFail = false;
			if (!uint.TryParse(boxWidth.Text, out var w) || w < 200 || w > 32768) {
				valFail = true;
				boxWidth.Background = System.Windows.Media.Brushes.LightPink;
			}
			if (!uint.TryParse(boxHeight.Text, out var h) || h < 200 || h > 32768) {
				valFail = true;
				boxHeight.Background = System.Windows.Media.Brushes.LightPink;
			}
			if (!double.TryParse(boxFovMin.Text, out var fmin) || fmin < 1.0 || fmin > 175.0) {
				valFail = true;
				boxFovMin.Background = System.Windows.Media.Brushes.LightPink;
			}
			if (!double.TryParse(boxFovMax.Text, out var fmax) || fmax < 1.0 || fmax > 175.0) {
				valFail = true;
				boxFovMax.Background = System.Windows.Media.Brushes.LightPink;
			}

			if (fmax - fmin < 1.0) {
				valFail = true;
				boxFovMax.Background = System.Windows.Media.Brushes.LightPink;
				boxFovMin.Background = System.Windows.Media.Brushes.LightPink;
			}

			if (valFail) {
				MessageBox.Show(
					this,
					"Please check values.",
					$"{Title}: Error",
					MessageBoxButton.OK,
					MessageBoxImage.Error
				);
				return;
			}

			try {
				var fovMin = (float)(fmin * Math.PI / 180.0);
				var fovMax = (float)(fmax * Math.PI / 180.0);
				app.Patch(fovMin, fovMax, w, h);

				MessageBox.Show(
					this,
					"Success.",
					$"{Title}: Apply",
					MessageBoxButton.OK,
					MessageBoxImage.Information
				);
			}
			catch (Exception ex) {
				MessageBox.Show(
					this,
					"Failed to apply.\n" +
					$"Exception: \n{ex.Message}",
					$"{Title}: Error",
					MessageBoxButton.OK,
					MessageBoxImage.Error
				);
				app = null;
			}
		}


		private void NumBox_TextChanged(object sender, TextChangedEventArgs e) {
			if (sender is not TextBox box)
				return;
			box.Background = System.Windows.Media.Brushes.White;
		}

		/*private void NumBox_PreviewTextInput(object sender, TextCompositionEventArgs e) {
			e.Handled = !e.Text.All(c => c >= '0' && c <= '9');
		}
		private bool isTextChanging = false;
		private void NumBox_TextChanged(object sender, TextChangedEventArgs e) {
			if (sender is not TextBox box)
				return;
			if (isTextChanging)
				return;
			isTextChanging = true;
			int t = box.SelectionStart;
			box.Text = MyRegex().Replace(box.Text, "");
			box.SelectionStart = t;
			isTextChanging = false;
		}

		[GeneratedRegex("[^0-9]")]
		private static partial Regex MyRegex();*/
	}
}