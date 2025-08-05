using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;

namespace prestamos_proyecto
{

	public partial class Gestion_cliente : Form
	{
		
		private static readonly Random _random = new Random();
		static string cod;
		ProcesosClientes x = new ProcesosClientes();
		Cliente v = new Cliente();
		int avat = 0;
		int contador_clic = 0;	
		int codigo_contador=-1;		
		ProcesosPrestamos lista_prestamo = new ProcesosPrestamos();
		Prestamo pr = new Prestamo();
		Gestion_prestamo gp = new Gestion_prestamo();
		
		public Gestion_cliente()
		{
	
			InitializeComponent();
			/*
			DateTime k = new DateTime(2003,02,07);
			Cliente p = new Cliente("DDJSK1","Luis","Rodriguez",30125183,"puta",k,
			                        DateTime.Now,2,true,"luis@gmail.com");
			
		
			x.Agregar_Cliente(p);
			*/
			
		btnBuscar.Click += new EventHandler(btnBuscar_Click);
		btnAgregar.Click += new EventHandler(btnAgregar_Click);
		imgCambio.Click += new EventHandler(imgCambio_Click);
		btnEliminar.Click += new EventHandler(btnEliminar_Click);
		btnActualizar.Click += new EventHandler(btnActualizar_Click);
		btnReiniciar.Click += new EventHandler(btnReiniciar_Click);
		codigo_anterior.Click+= new EventHandler(codigo_anterior_Click);
		codigo_siguiente.Click+= new EventHandler(codigo_siguiente_Click);
		
		mostrar_codigo_siguiente();
		
		}

		
		
		void codigo_siguiente_Click(object sender, EventArgs e)
		{
			
			codigo_contador++;		
			
			
			if(codigo_contador>=ProcesosClientes.Clientes.Count)
			codigo_contador=0;
			
			
			
			if(ProcesosClientes.Clientes.Count>0)
			{
			Codigo.Text = ProcesosClientes.Clientes[codigo_contador].Codigo;
			btnActualizar.Enabled=true;
			btnEliminar.Enabled=true;
			}	
			contador_clic=1;
			btnBuscar_Click(null,null);	
			
		}
			
		
		
		

		void codigo_anterior_Click(object sender, EventArgs e)
		{
			
			if(codigo_contador<=0)			
			
			codigo_contador=ProcesosClientes.Clientes.Count-1;			
			
			else
			--codigo_contador;
			
			
			if(ProcesosClientes.Clientes.Count>0)
			{
			Codigo.Text = ProcesosClientes.Clientes[codigo_contador].Codigo;
			btnActualizar.Enabled=true;
			btnEliminar.Enabled=true;
			}
				
			contador_clic=1;
			btnBuscar_Click(null,null);

		}

		
		
		
		public void mostrar_codigo_siguiente()
		{
			
			cod= generarCodigo();
			Codigo.Text=cod;
			Codigo.ReadOnly=true;
		}
		
		
		
		 public string generarCodigo()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            
            
            
            return new string(Enumerable.Repeat(chars,6)
                              .Select(s => s[_random.Next(s.Length)]).ToArray());
            
            
        }

		
		
		 
		void btnReiniciar_Click(object sender, EventArgs e)
		{
			reinicio();
			mostrar_codigo_siguiente();
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			Avatarlbl.ImageIndex=0;
		}

		
		
		
		
		void btnActualizar_Click(object sender, EventArgs e)
		{
			if(Nombres.Text == "" || Apellidos.Text == "" || Cedula.Text == "" || Direccion.Text == "" || Correo.Text == "")
			{
	MessageBox.Show("Ingresa los datos correspondientes en los espacios en blanco!",
			"Llena los espacios en blanco",MessageBoxButtons.OK,MessageBoxIcon.Information);
			}
			
		else
		{
			
		
			if(x.validacion_cedula(Cedula.Text))
			{
				if(x.Validacion_correo(Correo.Text))
				{
				
			
			
				int pos=0;
					
					foreach(Cliente cl in ProcesosClientes.Clientes)
					{
						
						if(cl.Codigo==Codigo.Text)
							break;
						
							pos++;
					}


			if(ProcesosClientes.Clientes[pos].PrestamoActivo==false)
			{

					
			DialogResult s = MessageBox.Show("Esta seguro de que desea actualizar los datos del cliente actual?","Eliminar Cliente",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			if(s == DialogResult.Yes)
			{
				
			string z = Codigo.Text;
			v = x.Buscar(z);


			
			v.Cedula = Cedula.Text;
			v.Nombre = Nombres.Text;
			v.Apellido = Apellidos.Text;
			v.Direccion = Direccion.Text;			
			v.Nacimiento = fecha_nac.Value;
			v.Avatar = Convert.ToInt32(Avatarlbl.ImageIndex);
			v.Correo = Correo.Text;
			if (Masculino.Checked == true)
			{
			v.Sex = true;		
			}
			else
			{
			v.Sex = false;
			}
			
		
			MessageBox.Show("Se han Actualizado los datos correctamente","Actualizacion completada",MessageBoxButtons.OK);
			reinicio();
			mostrar_codigo_siguiente();
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			}
			
			
			}	
			else
					MessageBox.Show("No puede actualizar el prestamo si el cliente posee algun prestamo activo.",
				                "Pago registrado",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					
				}else{
					
					
				MessageBox.Show("Ingresa un correo electronico valido!","Correo electronico",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
				Correo.Text = "";
				
				}
				
			}else
				
					MessageBox.Show("Verifica si ingresaste de forma correcta la cedula\n " +
					                "verifica que siga el siguiente ejemplo: V30125183 para caso " +
					                "extranjero E8543332!","Error en ingreso de Cedula",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
					
			
			}
				
			
	
		}
		
		
		
		

		
		
		void btnEliminar_Click(object sender, EventArgs e)
		{
			string codigo = Codigo.Text;
			string cedulita = Cedula.Text;
			Cliente cliente = new Cliente();	
			
			int prestamoActPos=-1;
			int contador=0;			
			int cantidadPrestamos=0;
			
			
			foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
			{
					if(cedulita == pr.Cedula)
					{
						cantidadPrestamos++;
						if(pr.PrestamoActivo==true)
						  prestamoActPos=contador;
					}
			contador++;
			}
			
			
			if(cantidadPrestamos>0){
				
				if(prestamoActPos==-1)
				{
DialogResult s = MessageBox.Show("El cliente posee uno o mas prestamos cancelados en el registro."
		+" Sin embargo ninguno de ellos se encuentra activo. Desea eliminar a este cliente de"
		+ " todas formas?",
	"Eliminar Cliente",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			if(s == DialogResult.Yes)
			{	
				
				
			cliente = x.Buscar(codigo);
			ProcesosClientes.Clientes.Remove(cliente);	

			reinicio();
			mostrar_codigo_siguiente();
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			gp.reiniciar();			
				
			}
				
				
				}
				else				
			
		 MessageBox.Show("El cliente posee uno o mas prestamos activos en el registro"
		+ "en la pos " + prestamoActPos +". Por lo tanto no puede eliminarlo.",
		"Eliminar Cliente",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				
				
		/*	if(ss == DialogResult.Yes)
			{	
				
			
				int []pagous = new int[36];
				
				for(int i=0;i<36;i++)
					pagous[i]=-1;
				
				
				int pagosPrestamos=0;				
				
				contador=0;
				
				foreach(Pago pg in ProcesosPagos.Pagos)
				{
					if(pg.Cedula==cedulita)
					{
						pagous[pagosPrestamos]=contador;
						pagosPrestamos++;
					}
					
					contador++;
				}
				
				
				ProcesosPagos px = new ProcesosPagos();
				
				
				for(int i=pagosPrestamos;i>0;--i)				
					px.Eliminar_Pago(pagous[i]);
		
			
				
				int []posPrestamo = new int[10];
				
				for (int i = 0; i < 10; i++)						
    						posPrestamo[i] = -1;

			
				int cantprestamo = 0;
				contador=0;	
				
				
				//guardamos las posiciones respectivas del prestamo
			
				
				
				
				
				foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
				{
					
					if(pr.Cedula==cedulita)
					{
						posPrestamo[cantprestamo]=contador;
						cantprestamo++;							
					}
					contador++;
				}
		
				
				ProcesosPrestamos zzz = new ProcesosPrestamos();
				for(int i=cantprestamo;i>0;--i)
				{
					zzz.eliminar_prestamo(posPrestamo[i]);
				}
				

				
			cliente = x.Buscar(codigo);
			ProcesosClientes.Clientes.Remove(cliente);				
					
			
			reinicio();
			mostrar_codigo_siguiente();
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			gp.reiniciar();
						
				*/
				
				}	
		
		}
		
		
		void btnBuscar_Click(object sender, EventArgs e)
		{
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			
			if(Codigo.Text == "")
			{
				MessageBox.Show("Debes ingresar un codigo valido para buscar","Llena el espacio codigo",MessageBoxButtons.OK,MessageBoxIcon.Error);
				mostrar_codigo_siguiente();
				Codigo.ReadOnly = true;
			}
			else{
			string _codigo = Codigo.Text;
			v = x.Buscar(_codigo);
			
			contador_clic ++;
			btnAgregar.Enabled = false;
			btnAgregar.Visible = false;
			btnReiniciar.Enabled = true;
			btnReiniciar.Visible = true;
			
			
		if(contador_clic == 2)
		{
			
			if(Codigo.Text== v.Codigo)
			{
				btnAgregar.Enabled=false;
				btnActualizar.Enabled=true;
				btnEliminar.Enabled=true;
				
				Codigo.Text = Convert.ToString(v.Codigo);
				Cedula.Text = Convert.ToString(v.Cedula);
				Nombres.Text = v.Nombre;
				Apellidos.Text = v.Apellido;
				Direccion.Text = v.Direccion;
				fecha_nac.Value = v.Nacimiento;
				fecha_registro.Value = v.Registro;
				Avatarlbl.ImageIndex = v.Avatar;
				Correo.Text = v.Correo;
				Codigo.ReadOnly = true;
				if (v.Sex) 
				Masculino.Checked = true;	
				
				else 
				Femenino.Checked = true;
						
			}
			else
			{
				MessageBox.Show("Codigo No Registrado!","Atencion!",
				                MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				btnReiniciar.Enabled = false;
				btnReiniciar.Visible = false;
				btnAgregar.Enabled = true;
				btnAgregar.Visible = true;
				
				mostrar_codigo_siguiente();
				reinicio();				
			}
			
			contador_clic = 0;
		
			
		}
		else
			Codigo.ReadOnly = false;
			}
	}

		
		
		void imgCambio_Click(object sender, EventArgs e)
		{			
			avat ++;
			
			if(avat >= 8)
				avat = 0;
			Avatarlbl.ImageIndex = avat;
		}

	
	
			
		void btnAgregar_Click(object sender, EventArgs e)
		{
		
		if(Nombres.Text == "" || Apellidos.Text == "" || Cedula.Text == ""
		   || Direccion.Text == "" || Correo.Text == "" || !Masculino.Checked && !Femenino.Checked)
			{
MessageBox.Show("Ingresa los datos correspondientes en los espacios en blanco! \n o asegurate que hayas marcado el sexo",
	"Llena los espacios en blanco",MessageBoxButtons.OK,MessageBoxIcon.Information);
			}
			
			else{
			bool sexo = false;
			
				string cod = Codigo.Text;
				string cedu = Cedula.Text;
				
				
				if(x.codigo_registrado(cod)==false){
				if(x.cedula_registrada(cedu)==false){
				
				string nom = Nombres.Text;
				string ape = Apellidos.Text;
				string dir = Direccion.Text;
				DateTime nac = fecha_nac.Value;				
				DateTime reg = fecha_registro.Value;
				int ava = Convert.ToInt32(Avatarlbl.ImageIndex);
				string cor = Correo.Text;
				if(Masculino.Checked == true)
				{
				sexo = true;
				}
				
				
				if(x.Validacion_correo(cor))
				{
					if(x.validacion_cedula(cedu))
					   {
				Cliente w = new Cliente(cod,nom,ape,cedu,dir,nac,reg,ava,sexo,cor);
				x.Agregar_Cliente(w);
				
				MessageBox.Show("Se ha ingresado correctamente los datos","Correcto",
				                MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
				
		
				
				
				reinicio();
				mostrar_codigo_siguiente();
					   }
					   	else{
					MessageBox.Show("Verifica si ingresaste de forma correcta la cedula\n " +
					                "verifica que siga el siguiente ejemplo: V30125183 para caso " +
					                "extranjero E8543332!","Error en ingreso de Cedula",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
					}
				}
				
				else{
				MessageBox.Show("Ingresa un correo electronico valido!","Correo electronico",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
				Correo.Text = "";
				}
				
			}
				else
				MessageBox.Show("Ingresa una cedula de identidad valida!","CEDULA YA REGISTRADA",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
				else
				MessageBox.Show("Ingresa un codigo valido","CODIGO YA REGISTRADO",
					                MessageBoxButtons.OK,MessageBoxIcon.Error);
			}
			
	
			
		}
		
		
	
		
		private void reinicio()
		{
			Cedula.Text = "";
			Nombres.Text = "";
			Apellidos.Text = "";
			Direccion.Text = "";
			fecha_nac.Value = DateTime.Now;
			fecha_registro.Value = DateTime.Now;
			Correo.Text = "";
			Masculino.Checked= false;
			Femenino.Checked=false;
			btnActualizar.Enabled=false;
			btnEliminar.Enabled=false;
			
		}
		
	
		
		public void grabar_txt()
		{
			 string archivo = "CLIENTES.txt";
	
			 if(File.Exists(archivo)==false)
			{
       	
       			 DialogResult s = MessageBox.Show("Archivo CLIENTES no existe. Desea crearlo?",
			          "CREACION CLIENTES TXT",MessageBoxButtons.YesNo,MessageBoxIcon.Question);	
				  	
				  	if(s == DialogResult.Yes) 
				  	{
				  	
				  	File.Create(archivo).Close();
				 MessageBox.Show("El archivo fue creado correctamente.",
				  "Creacion de CLIENTES TXT",MessageBoxButtons.OK,MessageBoxIcon.Information);
			 		}
			 	
			 }
			 else
			 	File.Delete(archivo);
		
				
		try{

			using (StreamWriter escribirCliente = new StreamWriter(archivo, append: true))
    		{
			 char t=',';
			
			foreach(Cliente cl in ProcesosClientes.Clientes)
			{
			
		string cod= cl.Codigo;
		string ced= Convert.ToString(cl.Cedula);		
		string nom=cl.Nombre;
		string ape= cl.Apellido;		
		string dir = cl.Direccion;
    	string naci = Convert.ToString(cl.Nacimiento);		 
		string regi = Convert.ToString(cl.Registro);
		string ava = Convert.ToString(cl.Avatar);
		string corr= cl.Correo;
		
		 string sex;
		 if(cl.Sex)
		 	sex="M";
		 else
		 	sex="F";
		 
		
		 
        string cliente =cod+t+ced+t+nom+t+ape+t+dir+t+naci+t+regi+t+ava+t+sex+t+corr;
       
		escribirCliente.WriteLine(cliente);
   		
			}
			
			
			MessageBox.Show("CLIENTES GUARDADOS CORRECTAMENTE EN EL TXT",
				              "TXT GUARDADO",MessageBoxButtons.OK,MessageBoxIcon.Information);
			
			
			
			escribirCliente.Close();
       	}       			
       		
	}
		catch (Exception ex)
			{
	MessageBox.Show("Error al escribir en el archivo: PRESTAMOS "+ ex.Message,
				                " ERROR TXT ",MessageBoxButtons.OK,MessageBoxIcon.Error);    
			}
}
			
	
		
		public void leer_clientes_txt()
		{
			string rutaArchivo = "CLIENTES.txt";

			
			if(File.Exists(rutaArchivo)==false)
			{
				 DialogResult s = MessageBox.Show("Archivo CLIENTES no existe. Desea crearlo?",
			          "CREACION CLIENTES TXT",MessageBoxButtons.YesNo,MessageBoxIcon.Question);	
				  	
				  	if(s == DialogResult.Yes) {
				  	
				  	
				 MessageBox.Show("El archivo fue creado correctamente.",
				  "Creacion de CLIENTES TXT",MessageBoxButtons.OK,MessageBoxIcon.Information);
        
				 File.Create(rutaArchivo).Close();
				 
				  	}
				
			}
			
        try
        {
            using (StreamReader lectorCliente = new StreamReader(rutaArchivo))
            {
                while (!lectorCliente.EndOfStream)
                {
                    string linea = lectorCliente.ReadLine();
                    
                    string[] valores = linea.Split(',');
                    
                    string cod= valores[0];
                    string cedu= valores[1];
                    string nom = valores[2];
                    string ape = valores[3];                    
                    string dir= valores[4];
                    DateTime nac = Convert.ToDateTime(valores[5]);
                    DateTime reg = Convert.ToDateTime(valores[6]);
                    int ava = Convert.ToInt32(valores[7]);
                    
                    bool sexo=false;
                    if(valores[8] =="M")
                    	sexo=true;
                    
                    string cor = valores[9];
                    
                    Cliente w = new Cliente(cod,nom,ape,cedu,dir,nac,reg,ava,sexo,cor);
					x.Agregar_Cliente(w);
                   
                }
               lectorCliente.Close(); 
            }
           
        }
        catch (Exception ex)
        {
   MessageBox.Show("Error al leer el archivo: CLIENTES "+ ex.Message,"ERROR TXT",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
        
       
				}
		
		Panel p = new Panel();
		
		private void mouseEnter(object sender, EventArgs e)
		{
			Color darkSlateBlue = Color.DarkSlateBlue;
		Button btn = sender as Button;
		panel1.Controls.Add(p);
		p.BackColor = Color.FromArgb(212, 175, 55);
		p.Size = new Size(108,7);
		p.Location = new Point(btn.Location.X,btn.Location.Y + 33 );
		}
		
		private void mouseLeave(object sender, EventArgs e)
		{
			panel1.Controls.Remove(p);
		}
		
		}		
	}		
	

