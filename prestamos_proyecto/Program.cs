
using System;
using System.Windows.Forms;

namespace prestamos_proyecto
{

	internal sealed class Program
	{

		[STAThread]
		private static void Main(string[] args)
		{
			
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Iniciar_Sesion());
			
		}
		
	}
}
