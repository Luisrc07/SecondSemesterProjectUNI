using System;
using System.Drawing;
using System.Windows.Forms;

namespace prestamos_proyecto
{

	public partial class Opciones_usuario : Form
	{
		Gestion_cliente cliente_gestion = new Gestion_cliente();
		Consulta_clientes cliente_consulta = new Consulta_clientes();
		Gestion_prestamo prestamo_gestion = new Gestion_prestamo();		
		Registro_Pago pago_registro = new Registro_Pago();
		
		Consulta_prestamos_Y_Pagos prestamos_pagos_consulta = new Consulta_prestamos_Y_Pagos();
		
		
		public Opciones_usuario()
		{

			InitializeComponent();
			
			btnGestionClientes.Click += new EventHandler(btnGestionClientes_Click);
			btnConsultaClientes.Click += new EventHandler(btnConsultaClientes_Click);
			btnGestionPrestamos.Click += new EventHandler(btnGestionPrestamos_Click);
			btnConsultaPrestamosyPagos.Click+= new EventHandler(btnConsultaPrestamos_Click);
			btnRegistroPagos.Click += new EventHandler(btnRegistroPagos_Click);
			btnOpcion_cliente.Click += new EventHandler(btnOpcion_cliente_Click);
			btnOpciones_prestamo.Click += new EventHandler(btnOpciones_prestamo_Click);
			Grabar_TXT.Click+= new EventHandler(Grabar_TXT_Click);
			cliente_gestion.leer_clientes_txt();
			prestamo_gestion.leer_prestamos_txt();
			pago_registro.Leer_txt();
			cliente_gestion.mostrar_codigo_siguiente();			
			prestamo_gestion.mostrar_numero_siguiente();
		
			
		}

		void btnOpciones_prestamo_Click(object sender, EventArgs e)
		{
			if(!btnGestionPrestamos.Visible){
				
				btnGestionPrestamos.Visible = true;
				panel_cliente.Visible = false;
			}
			else
				btnGestionPrestamos.Visible = false;
				
			
		}

		void btnOpcion_cliente_Click(object sender, EventArgs e)
		{
			if(!panel_cliente.Visible){
				panel_cliente.Visible = true;
				
				btnGestionPrestamos.Visible = false;
			}
			else
				panel_cliente.Visible = false;
				
		}

		
		
		
		void Grabar_TXT_Click(object sender, EventArgs e)
		{
			cliente_gestion.grabar_txt();
			prestamo_gestion.grabar_txt();
			pago_registro.Grabar_txt();
		}

		
		
		
		
			public void mostrar(Boolean esAdmin)
		{
			if(esAdmin==false){
				label1.Text = "GERENTE";
				btnGestionClientes.Hide();
				btnRegistroPagos.Visible=false;
				//lblPagos.Visible=false;
				Grabar_TXT.Visible=false;
				btnGestionPrestamos.Visible = false;
				btnGestionClientes.Visible = true;
				btnGestionClientes.Enabled = false;
				prestamo_gestion.ocultar_opciones_registro();
				Foto.Visible =true;
				nirvana.Visible = true;
				
			}
			else{
				btnGestionClientes.Visible=true;
				btnGestionPrestamos.Visible=false;
				Grabar_TXT.Visible=true;
				label1.Text = "ADMIN"; 
				btnRegistroPagos.Visible = true;
				nirvana.Visible = false;
				Foto.Visible = true;
				btnGestionClientes.Enabled = true;
			}			
			
		}
		
			

		void btnConsultaPrestamos_Click(object sender, EventArgs e)
		{
			this.Hide();
			prestamos_pagos_consulta.Mostrar_Prestamos();			
			prestamos_pagos_consulta.ShowDialog();
			this.Show();
			prestamos_pagos_consulta.actualizarTabla();
			//btnGestionClientes.Visible = false;
				panel_cliente.Visible = false;
		}

		
		void btnGestionPrestamos_Click(object sender, EventArgs e)
		{
			prestamo_gestion.agregar_lista_clientes();
			this.Hide();
			prestamo_gestion.ShowDialog();
			this.Show();
		}

		void btnConsultaClientes_Click(object sender, EventArgs e)
		{	
			cliente_consulta.agregar_lista_clientes();
			this.Hide();			
			cliente_consulta.ShowDialog();
			this.Show();
		}

		
			void btnRegistroPagos_Click(object sender, EventArgs e)
		{
			this.Hide();
			prestamo_gestion.agregar_lista_clientes();
			pago_registro.agregar_prestamos();
			pago_registro.ShowDialog();			
			
				panel_cliente.Visible = false;
			
			this.Show();
		}
		
		
		void btnGestionClientes_Click(object sender, EventArgs e)
		{					
			this.Hide();			
			cliente_gestion.ShowDialog();
			this.Show();
		}
		
		


			
		void Opcion_AdminClick(object sender, EventArgs e)
		{
			
		}
		
		void BtnGestionClientesClick(object sender, EventArgs e)
		{
			
		}
		Panel p = new Panel();
		
		private void mouseEnter(object sender, EventArgs e)
		{
			Color darkSlateBlue = Color.DarkSlateBlue;
		Button btn = sender as Button;
		panelsito.Controls.Add(p);
		p.BackColor = Color.FromArgb(79,60,129);
		p.Size = new Size(273,7);
		p.Location = new Point(btn.Location.X,btn.Location.Y + 33 );
		}
		
		private void mouseLeave(object sender, EventArgs e)
		{
			panelsito.Controls.Remove(p);
		}
		
		void PanelsitoPaint(object sender, PaintEventArgs e)
		{
			
		}
		
	
		
		void BtnRegistroPagosClick(object sender, EventArgs e)
		{
			
		}
		
		void Opciones_usuarioLoad(object sender, EventArgs e)
		{
			
		}
	}
}
