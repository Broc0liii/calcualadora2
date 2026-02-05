
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using System.Runtime.InteropServices.ObjectiveC;

namespace calcualadora2
{
	public partial class MainPage : ContentPage
	{
		int count = 0;

		public MainPage()
		{
			InitializeComponent();
		}

		private void Boton_Presionado(object sender, EventArgs e)
		{
			var button = (Button)sender;
			if (Display.Text.Contains(".") && button.Text == ".")
			{
				return;
			}

			if (Display.Text == "0")
			{
				Display.Text = "";
			}
			Display.Text += "";

			Display.Text = Display.Text + button.Text;
		}


		private void OnClearClicked(object sender, EventArgs e)
		{
			Display.Text = "0";
		}

		private void Boton_Presionado_Igual(object sender, EventArgs e)
		{
			string texto = Display.Text;
			double resultado = 0;

			// SUMA
			if (texto.Contains("+"))
			{
				string[] operandos = texto.Split("+");
				foreach (var op in operandos)
					resultado += double.Parse(op);
			}
			// RESTA
			else if (texto.Contains("-"))
			{
				string[] operandos = texto.Split("-");
				// El primer número es nuestra base, los demás se le restan
				resultado = double.Parse(operandos[0]);
				for (int i = 1; i < operandos.Length; i++)
				{
					resultado -= double.Parse(operandos[i]);
				}
			}
			// MULTIPLICACIÓN
			else if (texto.Contains("*") || texto.Contains("x"))
			{
				string[] operandos = texto.Split(new char[] { '*', 'x' });
				resultado = 1; // Para multiplicar empezamos en 1
				foreach (var op in operandos)
					resultado *= double.Parse(op);
			}
			// DIVISIÓN
			else if (texto.Contains("/"))
			{
				string[] operandos = texto.Split("/");
				resultado = double.Parse(operandos[0]);
				for (int i = 1; i < operandos.Length; i++)
				{
					double divisor = double.Parse(operandos[i]);
					if (divisor != 0)
						resultado /= divisor;
					else
					{
						Display.Text = "Error: Div 0";
						return;
					}
				}
			}

			Display.Text = resultado.ToString();
		}
	}
}