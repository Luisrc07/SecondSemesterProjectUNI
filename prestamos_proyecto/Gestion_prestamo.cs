using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace prestamos_proyecto
{

	public partial class Gestion_prestamo : Form
	{		
		ProcesosPrestamos lista_prestamo = new ProcesosPrestamos();
	
		Prestamo pres = new Prestamo();
		static List<string> cedulas;
		int clientes_cantidad=-1;
		int contador_clic=0;
		int numero_contador=-1;
		
		
		public Gestion_prestamo()
		{
			
	
			InitializeComponent();
			
			btnAgregar.Click += new EventHandler(btnAgregar_Click);
			btnBuscar.Click += new EventHandler(btnBuscar_Click);
			btnActualizar.Click+= new EventHandler(btnActualizar_Click);
			btnEliminar.Click+= new EventHandler(btnEliminar_Click);
			btnReiniciar.Click+= new EventHandler(btnReiniciar_Click);
			numero_anterior.Click+= new EventHandler(numero_anterior_Click);
			numero_siguiente.Click+= new EventHandler(numero_siguiente_Click);
			
			
			cmbxCedulaCliente.SelectedIndexChanged+= new EventHandler(cmbxCedulaCliente_SelectedIndexChanged);
			
			btnAgregar.Enabled = true;
			
			
			/*
			DateTime ini = new DateTime(2023,12,12);			
			int meses = 3;			
			DateTime venci = calculo_vencimiento(ini,meses);			
			float interes = CalcularInteres(450,meses);			
		    Prestamo p = new Prestamo(1,0,,nom,ape,ini,meses,450,venci,interes);			
			lista_prestamo.Agregar_Prestamo(p);
			 */
			
			
			mostrar_numero_siguiente();
			
		}

		
		
		
		void numero_siguiente_Click(object sender, EventArgs e)
		{
				numero_contador++;		
			
			
			if(numero_contador>=ProcesosPrestamos.Prestamos.Count)
			numero_contador=0;
			
			
			
			if(ProcesosPrestamos.Prestamos.Count>0)
			{
				reiniciar();
				
							
			NumeroPrestamo.Text = Convert.ToString(ProcesosPrestamos.Prestamos[numero_contador].Numero);
			btnEliminar.Enabled=true;
			
			if(NombreCliente.Text!="")
				btnActualizar.Enabled=true;
			else
			btnActualizar.Enabled=false;
			
			}
			contador_clic=1;
			btnBuscar_Click(null,null);	
		}

		
		
		
		void numero_anterior_Click(object sender, EventArgs e)
		{
				
			if(numero_contador<=0)			
			
			numero_contador=ProcesosPrestamos.Prestamos.Count-1;			
			
			else
			--numero_contador;
			
			
			if(ProcesosPrestamos.Prestamos.Count>0)
			{
				reiniciar();
				
							
			NumeroPrestamo.Text = Convert.ToString(ProcesosPrestamos.Prestamos[numero_contador].Numero);
			btnEliminar.Enabled=true;
			if(NombreCliente.Text!="")
				btnActualizar.Enabled=true;
			else
			btnActualizar.Enabled=false;
			
			}
			contador_clic=1;
			btnBuscar_Click(null,null);
			
		}

		
		
		void cmbxCedulaCliente_SelectedIndexChanged(object sender, EventArgs e)
		{
			int pos=cmbxCedulaCliente.SelectedIndex;			
			
			if(pos>-1)			
		NombreCliente.Text=ProcesosClientes.Clientes[pos].Nombre+" "+
				ProcesosClientes.Clientes[pos].Apellido;					
		
		}
		

		
		 float CalcularInteres(float monto, int meses)
    {
        if (monto >= 10 && monto <= 500)
        {
            if (meses >= 1 && meses <= 3)
                return 16;
            else if (meses >= 4 && meses <= 6)
                return 14;
            else if (meses >= 7 && meses <= 12)
                return 12;
        }
        else if (monto >= 501 && monto <= 2500)
        {
            if (meses >= 1 && meses <= 3)
                return 12;
            else if (meses >= 4 && meses <= 6)
                return 10;
            else if (meses >= 7 && meses <= 12)
                return 8;
        }
        else if (monto > 2500 && monto <= 30000)
        {
            if (meses >= 1 && meses <= 3)
                return 10;
            else if (meses >= 4 && meses <= 6)
                return 9;
            else if (meses >= 7 && meses <= 12)
                return 7.5f;
        }

        return 0;
    }
		
		 
		 
		
		 public void agregar_lista_clientes()
		 {
		 	cmbxCedulaCliente.Items.Clear();
		 	 cedulas = new List<string>();
		
			
			string ced;
			
			foreach(Cliente cl in ProcesosClientes.Clientes){
				
				ced = cl.Cedula;	
								
		
				
			cedulas.Add(ced);				
			cmbxCedulaCliente.Items.Add(Convert.ToString(ced));
				
				
				clientes_cantidad++;
			}			
			
	
			
	MessageBox.Show("CLIENTES CONTADOS: " + Convert.ToString(ProcesosClientes.Clientes.Count),
			   "cantidad clientes",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);			
			
		}
		

	
	int encontrar_cedula(string cedulita)
	{
		
		
				int contador=0;
				int posicion=-1;				
				
				foreach(Cliente cl in ProcesosClientes.Clientes)
				{
					if(cl.Cedula==cedulita)
						posicion=contador;
					
					contador++;
				}
				
				return posicion;
	}

	
	
		void btnBuscar_Click(object sender, EventArgs e)
		{
			
			
			NumeroPrestamo.ReadOnly = false;
			btnAgregar.Enabled = true;
			btnActualizar.Enabled=true;
			btnEliminar.Enabled=true;
			btnReiniciar.Visible = true;
			
				
			if(NumeroPrestamo.Text == "")
			{
				
				
				MessageBox.Show("Debes ingresar un numero valido para buscar",
				                "Llena el espacio codigo",MessageBoxButtons.OK,MessageBoxIcon.Error);
				mostrar_numero_siguiente();
				NumeroPrestamo.ReadOnly = true;
				}
			
			else
			{
				
				contador_clic ++;
				NumeroPrestamo.ReadOnly = false;
			btnAgregar.Enabled = false;
			btnReiniciar.Enabled = true;
			btnReiniciar.Visible = true;
			
			
			
			if(contador_clic == 2)
			{
				
				int _num = Convert.ToInt32(NumeroPrestamo.Text);
			
				pres = lista_prestamo.Buscar(_num);
				
				
			if(Convert.ToInt32(NumeroPrestamo.Text) == pres.Numero)
			{
				
					string ced="";
				foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
				{
					if(pr.Numero==_num)
						ced=pr.Cedula;
				}
				
				bool existente = false;
				
				
				foreach(Cliente cl in ProcesosClientes.Clientes)
					if(ced==cl.Cedula)
						existente=true;
				
			
				
				if(existente){
				
				pres = lista_prestamo.Buscar(_num);	
				
				
						
				if(clientes_cantidad>=0){
						
				NumeroPrestamo.Text = Convert.ToString(pres.Numero);			
			
				
				int pos=encontrar_cedula(pres.Cedula);
				if(pos>=0){
				cmbxCedulaCliente.SelectedIndex = pos;
				
				cmbxCedulaCliente.Enabled=false;
										
				MesesCantidad.Value = pres.Meses_cantidad;
				Fecha_Inicio.Value = pres.Inicio_prestamo;
				Monto.Text = Convert.ToString(pres.Monto);
				Fecha_Vencimiento.Value = pres.Vencimiento_prestamo;
				Interes_simple.Text = Convert.ToString(pres.Interes_simple);
				Saldodeudor.Text = Convert.ToString(pres.Saldo_deudor);
				InteresGan.Text = Convert.ToString(pres.Interes_Ganado);
				}
				}

			}
		}
			else
			{
				btnActualizar.Enabled=false;
				MessageBox.Show("Numero No Registrado!","Atencion!",MessageBoxButtons.OK,
				                MessageBoxIcon.Exclamation);
				
				btnAgregar.Enabled = true;
				btnAgregar.Visible = true;
				
				
				reiniciar();
				mostrar_numero_siguiente();				
			}
			
			contador_clic = 0;
			}
			
			else {
				reiniciar();
				NumeroPrestamo.ReadOnly = false;
				
				}
			}
		}
			  
			
		
		
		
		
		
		void btnReiniciar_Click(object sender, EventArgs e)
		{
			cmbxCedulaCliente.SelectedIndex=-1;
			reiniciar();
		
		}

		
		
		
		
		void btnEliminar_Click(object sender, EventArgs e)
		{
			int _num = Convert.ToInt32(NumeroPrestamo.Text);
			
			DialogResult s = MessageBox.Show("Quieres Eliminar los datos del prestamo actual?",
			           "ELIMINAR PRESTAMO",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			
			if(s == DialogResult.Yes)
			{	
			
				int prestamoPos=0;
				
				foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
				{
					if(_num==pr.Numero)
						break;
					
					prestamoPos++;
				}
						
			
				
				int []pagoPos = new int[12];
				
				for(int i=0;i<12;i++)
					pagoPos[i]=-1;
				
				
				int pagosPrestamo=0;				
				int contador=0;
				
				
				foreach(Pago pg in ProcesosPagos.Pagos)
				{
					if(pg.Numero_seleccionado==prestamoPos)
					{
						pagoPos[pagosPrestamo]=contador;
						pagosPrestamo++;
					}
					
					contador++;
				}

				if(pagosPrestamo>0){
					
				DialogResult ss = MessageBox.Show("Esta seguro de que desea eliminar el prestamo?"
			+"Se borraran sus respectivos pagos tambien.",
		"ELIMINAR PRESTAMO",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			
			if(ss == DialogResult.Yes)
			{	
				
				ProcesosPagos px = new ProcesosPagos();
				
				for(int i=pagosPrestamo;i>0;--i)				
					px.Eliminar_Pago(pagoPos[i]);
					
				
				
				
			
		
				
			pres = lista_prestamo.Buscar(_num);			
		
			ProcesosPrestamos.Prestamos.Remove(pres);
			
				
			int pos=0;
		
		foreach(Cliente cl in ProcesosClientes.Clientes)
		{
		 if(pos==cmbxCedulaCliente.SelectedIndex)
		 			break;
		 
		 
				pos++;
		}
		
		
		
		bool prestamoActivo=false;
		
		if(ProcesosPrestamos.Prestamos.Count>0)
				{
					
					foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
					{
						if(ProcesosClientes.Clientes[pos].Cedula==pr.Cedula)
							if(pr.PrestamoActivo==true)
								prestamoActivo=true;
						
					}
					
				}
				
				
				
				if(!prestamoActivo)				
			ProcesosClientes.Clientes[pos].PrestamoActivo=false;
				
			
			
			
			reiniciar();
			mostrar_numero_siguiente();
			
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			}
			}
			}
		}
	
		
		
		void btnActualizar_Click(object sender, EventArgs e)
		{
			
			
			int _num = Convert.ToInt32(NumeroPrestamo.Text);
			
			
			
			

			if(Convert.ToSingle(Monto.Text) >= 30000 || Convert.ToSingle(Monto.Text) <= 0)
            {
                MessageBox.Show("No se permiten montos mayores de 30000 ni montos negativos." +
                                " Por Favor Introduzca un monto menor de 30000 y mayores de 0","ERROR MONTO",MessageBoxButtons.OK,MessageBoxIcon.Information);

            }
			else
			{
			
			
			int pagos=0;
			
			foreach(Pago pg in ProcesosPagos.Pagos)
				if(_num==pg.Numero)
					pagos++;
			
			if(pagos==0)
			{
			
				DialogResult s = MessageBox.Show("Quieres actualizar los datos del prestamo actual?",
			          "Eliminar Cliente",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			
				
			if(s == DialogResult.Yes)
			{	
				pres = lista_prestamo.Buscar(_num);		
			pres.Meses_cantidad = Convert.ToInt32(MesesCantidad.Value);
			pres.Inicio_prestamo= Fecha_Inicio.Value;
			pres.Monto = Convert.ToSingle(Monto.Text);
			pres.Vencimiento_prestamo = calculo_vencimiento(pres.Inicio_prestamo, pres.Meses_cantidad);
			pres.Interes_simple = CalcularInteres(pres.Meses_cantidad,pres.Meses_cantidad);
			
			
				
			MessageBox.Show("Se han Actualizado los datos correctamente",
				                "Actualizacion completada",MessageBoxButtons.OK);
		
			
			
			reiniciar();
			
			
			btnReiniciar.Enabled = false;
			btnReiniciar.Visible = false;
			btnAgregar.Enabled = true;
			btnAgregar.Visible = true;
			
			}
				
				}
			else
					MessageBox.Show("No puede actualizar el prestamo si ya existe algun pago registrado.",
				                "Pago registrado",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				
			}	
		}		
	
		
		
		void btnAgregar_Click(object sender, EventArgs e)
		{
			
			if(NumeroPrestamo.Text == ""  || Monto.Text == "" || cmbxCedulaCliente.SelectedIndex<0)
			{
		MessageBox.Show("Ingresa los datos correspondientes en los espacios en blanco!",
				     "Llena los espacios en blanco",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			}
				else
			{
					
				
			if(cmbxCedulaCliente.SelectedIndex<0 || NombreCliente.Text=="")
		MessageBox.Show("El cliente no existe en el registro. Por favor elige un cliente valido"
				       ,"Llena los espacios",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);	
			else{
				
				
				int _num = Convert.ToInt32(NumeroPrestamo.Text);
				int _pos = Convert.ToInt32(cmbxCedulaCliente.SelectedIndex);			
			string ced = ProcesosClientes.Clientes[cmbxCedulaCliente.SelectedIndex].Cedula;
			string nom = ProcesosClientes.Clientes[cmbxCedulaCliente.SelectedIndex].Nombre;
			string ape = ProcesosClientes.Clientes[cmbxCedulaCliente.SelectedIndex].Apellido;
				
				DateTime _ini= Fecha_Inicio.Value;				
				int _meses = Convert.ToInt32(MesesCantidad.Value);
				float _monto = Convert.ToSingle(Monto.Text);
				DateTime _venci;  

    			
				
				bool PrestamoActivo = false;
				
				if(ProcesosPrestamos.Prestamos.Count>0)
				{
					
					foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
					{
						if(ced==pr.Cedula)
							if(pr.PrestamoActivo==true)
								PrestamoActivo=true;
						
					}
					
				}
				
				
				
				if(PrestamoActivo==false)
				{
				
	MesesCantidad.Text = Convert.ToString(_meses);
				
	_venci = calculo_vencimiento(_ini,_meses);
				if(Convert.ToSingle(Monto.Text) >= 30000 || Convert.ToSingle(Monto.Text) <= 0)
            {
                MessageBox.Show("No se permiten montos mayores de 30000 ni montos negativos." +
                                " Por Favor Introduzca un monto menor a 30000 y mayores a 0","ERROR MONTO",MessageBoxButtons.OK,MessageBoxIcon.Information);

            }
            else
            {		
	if(_monto<10)
	MessageBox.Show("El monto debe ser mayor a 10$","Advertencia",
		                MessageBoxButtons.OK,MessageBoxIcon.Error);
	
	else
	{
		float _interes = CalcularInteres(_monto,_meses);
					
					Interes_simple.Text= Convert.ToString(_interes);
					
				
		Prestamo p = new Prestamo(_num,ced,nom,ape,_ini,_meses,_monto,_venci,_interes);
		lista_prestamo.Agregar_Prestamo(p);
		InteresGan.Text="0";
		Saldodeudor.Text=Convert.ToString(_monto);
				MessageBox.Show("Se ha ingresado correctamente los datos",
		               "Correcto",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
		
		

		
		foreach(Cliente cl in ProcesosClientes.Clientes)		
		 if(ced==cl.Cedula)
		 	cl.PrestamoActivo=true;
		
		
		
			reiniciar();
			mostrar_numero_siguiente();	
						
    				
					}
                }
			}
				else				
					MessageBox.Show("El cliente debe pagar su prestamo anterior antes de solicitar uno nuevo.",
		               "Prestamo activo",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);					
			}
		}
	}

	
		
		
		 public void mostrar_numero_siguiente()
		{
			NumeroPrestamo.ReadOnly = true;
			
			int mayor=1;
			
			foreach(Prestamo pr in ProcesosPrestamos.Prestamos)					
			{	
				if(pr.Numero>=mayor)
					mayor=pr.Numero+1;
			}
			
			
			NumeroPrestamo.Text = Convert.ToString(mayor);
		}
	
		
		 
		
		public void reiniciar(){
			
			btnAgregar.Enabled = true;
			btnActualizar.Enabled=false;
			btnEliminar.Enabled=false;
		 	
		 	
		 	NumeroPrestamo.Text ="";
			cmbxCedulaCliente.SelectedIndex = -1;
			Fecha_Inicio.Value=DateTime.Now;
			Monto.Text="";
			MesesCantidad.Value=1;
			InteresGan.Text="";
			Saldodeudor.Text="";
			Fecha_Vencimiento.Value=DateTime.Now;
			Interes_simple.Text="";
			NombreCliente.Text= "";
			cmbxCedulaCliente.Enabled=true;
			cmbxCedulaCliente.Text = "";
			
			mostrar_numero_siguiente();
		}
		
		 
		

		 
		  	public DateTime calculo_vencimiento(DateTime inicio, int mesesito)
		{
			
			DateTime vencimiento = inicio.AddMonths(mesesito);
			
			Fecha_Vencimiento.Value = vencimiento;
			return vencimiento;
		
		}
		 

		  	
		
		 
		 
		  	
		  	
		 public void grabar_txt()
		{
			
			string archivo = "PRESTAMOS.txt"; 
		
			 if(File.Exists(archivo)==false)
			{
       	
       			 DialogResult s = MessageBox.Show("Archivo PRESTAMOS no existe. Desea crearlo?",
			          "CREACION PRESTAMOS TXT",MessageBoxButtons.YesNo,MessageBoxIcon.Question);	
				  	
				  	if(s == DialogResult.Yes) 
				  	{
				  	
				  	File.Create(archivo).Close();
				 MessageBox.Show("El archivo fue creado correctamente.",
				  "Creacion de PRESTAMOS TXT",MessageBoxButtons.OK,MessageBoxIcon.Information);
			 		}
			 	
			 }
			 else
			 	File.Delete(archivo);
			 

				  try{

				using (StreamWriter escribirPrestamo = new StreamWriter(archivo, append: true))
    		{
					
					foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
					{
					
					string num=Convert.ToString(pr.Numero);					
					string ced= Convert.ToString(pr.Cedula);
					string nom= pr.Nombre;
					string ape= pr.Apellido;
				  	string inic = Convert.ToString(pr.Inicio_prestamo);
				  	string mesescant = Convert.ToString(pr.Meses_cantidad);
				  	string monto= Convert.ToString(pr.Monto);
				  	string venc = Convert.ToString(pr.Vencimiento_prestamo);
				  	string interes= Convert.ToString(pr.Interes_simple);
			
				  	
				  	
				  	string t=",";
					
					
					
					
					string prestamo=num+t+ced+t+nom+t+ape+t+inic+t+mesescant+t+monto+t+venc+t+interes;
                   	
				
            	
					
					escribirPrestamo.WriteLine(prestamo);

			
					}
					
					escribirPrestamo.Close();
	   
        
		  }
				
			MessageBox.Show("PRESTAMOS GUARDADOS CORRECTAMENTE EN EL TXT",
				              "TXT GUARDADO",MessageBoxButtons.OK,MessageBoxIcon.Information);
        
    }   

			catch (Exception ex)
			{
	MessageBox.Show("Error al escribir en el archivo: PRESTAMOS "+ ex.Message,
				                " ERROR TXT ",MessageBoxButtons.OK,MessageBoxIcon.Error);
    
			}


			
    		
		}	  	
		  	
		  	
		
		
			public void leer_prestamos_txt()
		{
			string rutaArchivo = "PRESTAMOS.txt";

			if(File.Exists(rutaArchivo)==false)
			{
				 DialogResult s = MessageBox.Show("Archivo PRESTAMOS no existe. Desea crearlo?",
			          "CREACION PRESTAMOS TXT",MessageBoxButtons.YesNo,MessageBoxIcon.Question);	
				  	
				  	if(s == DialogResult.Yes) {
				  	
				  	
				 MessageBox.Show("El archivo fue creado correctamente.",
				  "Creacion de PRESTAMOS TXT",MessageBoxButtons.OK,MessageBoxIcon.Information);
        
				 File.Create(rutaArchivo).Close();
				 
				  	}
				
			}
			
       
            using (StreamReader lectorPrestamo = new StreamReader(rutaArchivo))
            {
                while (!lectorPrestamo.EndOfStream)
                {
                    string linea = lectorPrestamo.ReadLine();
                    
                    string[] valores = linea.Split(',');
                    
                    int num= Convert.ToInt32(valores[0]);                 
                    string ced = valores[1];
                    string nom = valores[2];
                    string ape = valores[3];
                    DateTime ini = Convert.ToDateTime(valores[4]);
                    int meses = Convert.ToInt32(valores[5]);
                    float monto = Convert.ToSingle(valores[6]);                  
                    DateTime venci = Convert.ToDateTime(valores[7]);
                    float interes = Convert.ToSingle(valores[8]);
                    
                    try{
                   
                   Prestamo pr = new Prestamo(num,ced,nom,ape,ini,meses,monto,venci,interes);
                    lista_prestamo.Agregar_Prestamo(pr);
                    
                     }
        catch (Exception ex)
        {
   MessageBox.Show("Error al leer el archivo: PRESTAMOS "+ ex.Message,
        	                " ERROR TXT",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
                }
            }
            
         /*    MessageBox.Show("ARCHIVOS DE TXTO LEIDOS Y GUARDADOS CORRECTAMENTE EN EL PROGRAMA",
				              "TXT HAN SIDO LEIDOS",MessageBoxButtons.OK,MessageBoxIcon.Information);
       
    */
		  	
		}
			
			public void ocultar_opciones_registro()
			{
			btnAgregar.Visible=false;
			btnEliminar.Visible=false;
			btnActualizar.Visible=false;
			
			}
	}
}