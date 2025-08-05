
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace prestamos_proyecto
{

	public partial class Iniciar_Sesion : Form
	{
		Cuenta x = new Cuenta();
		Opciones_usuario opciones = new Opciones_usuario();
		
		public Iniciar_Sesion()
		{
		
			InitializeComponent();
			Ingresar.Click += new EventHandler(Ingresar_Click);	
			x.definir_cuentas();
			
		
		}

		
		void reiniciarTxt(){
			
			//Usuario.Text="";
			ContrasenaTxt.Text=null;
		}
			
		
			
		void Ingresar_Click(object sender, EventArgs e)
		{				
			bool esAdmin = false;
			string tipo;
			
			if(x.Verificar_usuario(Usuariotxt.Text,ContrasenaTxt.Text))
			{
				Cuenta user = new Cuenta();
				user = x.ObtenerDatos(Usuariotxt.Text);			
				
				
				if(user.Tipo_Cuenta == "Administrador")
				{					
					esAdmin=true;	
					 tipo = "Ha iniciado sesión como Administrador";
					 
				}else
				 tipo = "Ha iniciado sesión como Gerente";						
					
				
				this.Hide();				
				MessageBox.Show(tipo ,"Aviso",MessageBoxButtons.OK,MessageBoxIcon.Information);
				opciones.mostrar(esAdmin);
				opciones.ShowDialog();
				reiniciarTxt();
				this.Show();	
							
			}
			else
			MessageBox.Show("Usuario o contraseña incorrecta","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
	}
	
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			this.Dispose();
		}
		
		void UsuarioTextChanged(object sender, EventArgs e)
		{
			
		}
		
		void IngresarClick(object sender, EventArgs e)
		{
			
		}
	}
	
}
