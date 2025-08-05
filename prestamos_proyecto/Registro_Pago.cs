using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;


namespace prestamos_proyecto
{

	
	public partial class Registro_Pago : Form
	{
		List<string> metodos = new List<string>();
		List<string> cedulas = new List<string>();
		List<int> numeros;
		ProcesosPrestamos pr = new ProcesosPrestamos();
		ProcesosPagos lista_pagos = new ProcesosPagos();
		Pago pago = new Pago();
		
			string codigoCliente="";
			string cedulaCliente="";
			string nombreCliente="";
			string apellidoCliente="";
			int numeroPago;
			float interesPrestamo;
			
		float interesPago;
		float capitalPago;
		DateTime fechaMinima;
		DateTime ultimoPago;
		DateTime fechaMaxima;		
		int pago_contador=-1;		
		
		public Registro_Pago()
		{
			
			InitializeComponent();
			CmbxTipoPago.SelectedIndexChanged += new EventHandler(TipoPago_SelectedIndexChanged);
			cmbxNumero.SelectedIndexChanged+= new EventHandler(cmbxNumero_SelectedIndexChanged);
			Registrar.Click += new EventHandler(Registrar_Click);			
			Calcularbtn.Click += new EventHandler(Calcularbtn_Click);
			Reiniciar.Click += new EventHandler(Reiniciar_Click);
			pago_anterior.Click += new EventHandler(pago_anterior_Click);
			pago_siguiente.Click += new EventHandler(pago_siguiente_Click);
			Fecha_Pago.ValueChanged+=new EventHandler(Fecha_Pago_ValueChanged);
			agregar_metodos_pago();
			
		
		}

		void Fecha_Pago_ValueChanged(object sender, EventArgs e)
		{
			
			if(pago_contador==-1 || ProcesosPagos.Pagos.Count==0)
			{
			
			
				
				int pos;
			
				
		
		pos = cmbxNumero.SelectedIndex;
			
			if(pos>=0){ 	
			
			
			DateTime inicioMes = ProcesosPrestamos.Prestamos[pos].Inicio_prestamo;
			int contadorMeses=0;
			
			while(inicioMes<ultimoPago)
			{				
				inicioMes = inicioMes.AddMonths(1);
				contadorMeses++;
			}
			
			
			DateTime terminoMes = ProcesosPrestamos.Prestamos[pos].Inicio_prestamo;
			
			
			terminoMes = terminoMes.AddMonths(contadorMeses+1);
			
			
			if(Fecha_Pago.Value>=inicioMes  && Fecha_Pago.Value<terminoMes){		
			
				 	
				Interes.Text=Convert.ToString(ProcesosPrestamos.Prestamos[pos].Saldo_deudor*(ProcesosPrestamos.Prestamos[pos].Interes_simple/100));
				Capital.Text=Convert.ToString(ProcesosPrestamos.Prestamos[pos].Saldo_deudor + Convert.ToSingle(Interes.Text));	
				 	}
				 	else
				 	{
				 	Interes.Text=Convert.ToString(0);
				 	Capital.Text=Convert.ToString(ProcesosPrestamos.Prestamos[pos].Saldo_deudor);
				
				 		
				 	}
		
				}
		
			}	

		
		
		}
		
		
		

		void pago_siguiente_Click(object sender, EventArgs e)
		{
				pago_contador++;		
			
			
			if(pago_contador>=ProcesosPagos.Pagos.Count)
			pago_contador=0;
			
			
			
			if(ProcesosPagos.Pagos.Count>0)
				mostrar_pago(pago_contador);
	
		}
		
		
		

		void pago_anterior_Click(object sender, EventArgs e)
		{
			
			if(pago_contador<=0)
			
			pago_contador=ProcesosPagos.Pagos.Count-1;			
			
			else
			--pago_contador;
			
			
			if(ProcesosPagos.Pagos.Count>0)
			mostrar_pago(pago_contador);
	
			
		}

		
		
		
		
		
			int posicion_cliente(string ced)
		{
			int contador=0;
			int posicion=-1;
			
			foreach(Cliente cl in ProcesosClientes.Clientes)
			{
				if(cl.Cedula==ced)
				posicion=contador;				
							
				contador++;
			}
			return posicion;
			
		}
			
			
		

		
			void cmbxNumero_SelectedIndexChanged(object sender, EventArgs e)
		{
			
				
				int pos;
			
				
		
		pos = cmbxNumero.SelectedIndex;
			
			if(pos>=0){
				
			int posCliente = posicion_cliente(ProcesosPrestamos.Prestamos[pos].Cedula);
				
				
			if(ProcesosPrestamos.Prestamos[pos].Saldo_deudor==0)
				Calcularbtn.Enabled=false;
				
				 if(posCliente>=0)
				 {
				 	
				Reiniciar.Enabled=true;
				
				CedulaCliente.Text=Convert.ToString(ProcesosClientes.Clientes[posCliente].Cedula);
				
				NombreCliente.Text=ProcesosClientes.Clientes[posCliente].Nombre+" "+
				ProcesosClientes.Clientes[posCliente].Apellido;	
				
				MontoPrestamo.Text=Convert.ToString(ProcesosPrestamos.Prestamos[pos].Monto);
				
				if(ProcesosPrestamos.Prestamos[pos].Saldo_deudor==0)
					Calcularbtn.Enabled=false;
				
				 }
				 
				 if(pago_contador==-1 || ProcesosPagos.Pagos.Count==0)
				 {
				 
				 	Fecha_Minima_Calculo(pos);
				 	Interes.Text=Convert.ToString(0);
				 	Capital.Text=Convert.ToString(ProcesosPrestamos.Prestamos[pos].Saldo_deudor);
				 
				}
				 
				 
			}	
				//else
				 /*{
				
				 Calcularbtn.Enabled = false;
				 MontoPago.Enabled = false;
				 Fecha_Pago.Enabled = false;
				 CmbxTipoPago.Enabled = false;
				 Referencia.Enabled = false;
				 }	*/	
		}
			
			
			
		
		void mostrar_pago(int pos)
		{
			 	 cmbxNumero.Enabled = false;
				 Calcularbtn.Enabled = false;
				 
				 
				 MontoPago.ReadOnly = true;
				 Fecha_Pago.Enabled = false;
				 CmbxTipoPago.Enabled = false;
				 Referencia.ReadOnly = true;
				 
				 
			cmbxNumero.SelectedIndex=ProcesosPagos.Pagos[pos].Numero_seleccionado;
			Interes.Text=Convert.ToString(ProcesosPagos.Pagos[pos].Interes_Pago);
			MontoPago.Text=Convert.ToString(ProcesosPagos.Pagos[pos].Monto_Pago);
			Capital.Text=Convert.ToString(ProcesosPagos.Pagos[pos].Saldo_deudor);
			Fecha_Pago.Value=ProcesosPagos.Pagos[pos].Fecha;
			CmbxTipoPago.SelectedIndex=ProcesosPagos.Pagos[pos].Tipo;
			Referencia.Text=ProcesosPagos.Pagos[pos].Referencia;
			
		
		}
			
			
			
		
		
		void Reiniciar_Click(object sender, EventArgs e)
		{
			Calcularbtn.Enabled = true;
			MontoPago.Enabled = true;
			Fecha_Pago.Enabled = true;
			CmbxTipoPago.Enabled = true;
			Referencia.Enabled = true;
			cmbxNumero.Enabled = true;
			MontoPago.ReadOnly = false;
			MontoPago.Enabled = true;
			reiniciar();
		}

		
		
		
		void Calcularbtn_Click(object sender, EventArgs e)
	{
			
				if(MontoPago.Text == "" || CmbxTipoPago.SelectedIndex <0)
			{
			MessageBox.Show("Asegurate de haber asignado un monto de pago y escogido un tipo de pago.",
					     "Llena los espacios",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			
			}
			
			else{
			
					if(Convert.ToSingle(MontoPago.Text) < Convert.ToSingle(Interes.Text) || Convert.ToSingle(MontoPago.Text) > Convert.ToSingle(Capital.Text) )
		{
		MessageBox.Show("Asegurate de ingresar un monto menor o igual que el capital y " +
				                "un monto mayor o igual que el interes","CORREGIR MONTO DE PAGO",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);		
		
		MontoPago.Text ="";	
		}
			else{
			
				interesPago = Convert.ToSingle(Interes.Text);
				 capitalPago = Convert.ToSingle(Capital.Text);
			
			Registrar.Enabled=true;
			
			
			float monto = Convert.ToSingle(MontoPago.Text);
			float interes = Convert.ToSingle(Interes.Text);			
			float capitalito = Convert.ToSingle(Capital.Text);
			capitalPago=capitalito;
			
			if(monto >= interes)
			{
			interes= interes - monto;
			if(interes < 0)
			interes = 0;
			
			monto = monto - interes;
			capitalito = capitalito - monto;
			if(capitalito>=0){
			MontoPago.Text = Convert.ToString(monto);
			Interes.Text = Convert.ToString(interes);
			Capital.Text = Convert.ToString(capitalito);
			}
			}
			
			Calcularbtn.Enabled=false;
			}
	
				
				}
	}

		
		
		
		void Eliminar_Click(object sender, EventArgs e)
		{
			int pos = Convert.ToInt32(cmbxNumero.SelectedIndex);
			
			int num= ProcesosPrestamos.Prestamos[pos].Numero;
			
			DateTime fechita = Fecha_Pago.Value;
			
			
			
			
			DialogResult s = MessageBox.Show("Esta seguro que desea eliminar el pago actual?",
			           "Eliminar Cliente",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			
			if(s == DialogResult.Yes)
			{	
			pago = lista_pagos.buscar(num,fechita);
			
			ProcesosPagos.Pagos.Remove(pago);
			
			reiniciar();
	
			}
			
		}
		
		
		
		
		void Fecha_Minima_Calculo(int numIndex)
		{
			
			
			DateTime fechaInicio = ProcesosPrestamos.Prestamos[numIndex].Inicio_prestamo;	
			
			fechaMinima = fechaInicio;
			
			fechaMaxima = ProcesosPrestamos.Prestamos[numIndex].Vencimiento_prestamo;
			
			ultimoPago = fechaInicio;
			
		
				
			foreach(Pago pg in ProcesosPagos.Pagos)
			{
				if(pg.Numero_seleccionado==numIndex)								
					if(pg.Fecha<fechaMaxima)
				{
					ultimoPago=pg.Fecha;				
					fechaMinima=ultimoPago;			
					
				}	
				
				
			}
			
			
		

		}
		
		
		
		
		void Registrar_Click(object sender, EventArgs e)
		{
			
			
			if(CedulaCliente.Text=="" || NombreCliente.Text=="" || Capital.Text=="" )
			{
	MessageBox.Show("El cliente no existe en el registro. Por favor elige un prestamo valido"
				       ,"Llena los espacios",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			
			}
			
			else{
						
					int posi= cmbxNumero.SelectedIndex;

				
					if(CmbxTipoPago.SelectedIndex!=0 && Referencia.Text!="" || CmbxTipoPago.SelectedIndex==0 && Referencia.Text=="")
					{
					
			
						
					if(Fecha_Pago.Value>fechaMinima && Fecha_Pago.Value<fechaMaxima )
					{
		
						
						
			DateTime fechapago = Fecha_Pago.Value;
			float montopago = Convert.ToSingle(MontoPago.Text);
			int tipopago = CmbxTipoPago.SelectedIndex;
			string referencia = Referencia.Text;
			float interess = interesPago;
			float capi = capitalPago;
			posi = cmbxNumero.SelectedIndex;
			
			identificarDatosCliente(posi,capitalPago,montopago,interess);
			
			Pago pago = new Pago(codigoCliente,nombreCliente,apellidoCliente,
			 numeroPago,posi,capitalPago,montopago,interesPago,interesPrestamo,fechapago,tipopago,referencia);
			                     lista_pagos.Agregar_Pago(pago);
			
			MessageBox.Show("Se ha registrado el pago correctamente","Transaccion Completada",MessageBoxButtons.OK,MessageBoxIcon.Information);
			
			Calcularbtn.Enabled=true;
			Registrar.Enabled=false;
			
	
			reiniciar();
			
						
				
					}					
					else
					{
					MessageBox.Show("Asegurate de que la fecha de pago sea la correspondiente."
		+ " Mayor a la fecha marcada (ultimo pago o inicio del prestamo)","CORREGIR FECHA DE PAGO",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					Fecha_Pago.Value=fechaMinima;	
					}
					
					}
					else
						     MessageBox.Show("Asegurate de que el cambo de referencia"
+" se encuentre vacío si va a pagar con efectivo. En caso contrario, llenelo con el dato correspondiente."
    ,"VERIFICA REFERENCIA",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                        
			
			
				
		}
	}
		
		
		
		
			
		void identificarDatosCliente(int pos,float saldo,float pago,float ganado)
		{
			int contador=0;
			
			
			foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
			{
				if(contador==pos)
			{
							cedulaCliente=pr.Cedula;
							numeroPago=pr.Numero;
							interesPrestamo=pr.Interes_simple;
							pr.Saldo_deudor = saldo-pago;
							if(pr.Saldo_deudor==0)
							pr.PrestamoActivo=false;								
							pr.Interes_Ganado += ganado;
							
				}
				contador++;
			}
			
			foreach(Cliente cl in ProcesosClientes.Clientes)
				if(cedulaCliente==cl.Cedula)
			{
				codigoCliente=cl.Codigo;
				nombreCliente=cl.Nombre;
				apellidoCliente=cl.Apellido;
			}		

			
			
		}
	

		
	
		void reiniciar()
		{
			Calcularbtn.Enabled=true;
			cmbxNumero.SelectedIndex=-1;
			MontoPrestamo.Text="";
			Capital.Text="";
			Interes.Text="";
			MontoPago.Text="";
			CedulaCliente.Text="";
			NombreCliente.Text="";
			Fecha_Pago.Value=DateTime.Now;
			CmbxTipoPago.SelectedIndex=-1;
			Referencia.Text="";
			pago_contador=-1;
			MontoPago.ReadOnly = false;
			MontoPago.Enabled = true;
			Referencia.ReadOnly=false;
		}
		
		void TipoPago_SelectedIndexChanged(object sender, EventArgs e)
		{
			if(CmbxTipoPago.SelectedIndex==0)
			{
				Referencia.Text="";
				Referencia.Enabled=false;
				
			}
			else
				Referencia.Enabled=true;
		}
	
		
		void agregar_metodos_pago(){
			
			metodos.Add("EFECTIVO $");
			metodos.Add("ZELLE");
			metodos.Add("PAGOMOVIL");
			metodos.Add("BINANCE");
			metodos.Add("PAYPAL");
			
			foreach(string m in metodos)				
				CmbxTipoPago.Items.Add(m);		
			
		}
		
		
		
		
		public void agregar_prestamos()
		{
			numeros = new List<int>();
			cmbxNumero.Items.Clear();
			foreach(Prestamo pres in ProcesosPrestamos.Prestamos)
			{
				numeros.Add(pres.Numero);
				cmbxNumero.Items.Add(Convert.ToString(pres.Numero));
				
			}
		}	
		
		public void Grabar_txt()
			{
				string archivito = "PAGOS.txt";
				
				if(File.Exists(archivito)==false)
				{
					DialogResult x = MessageBox.Show("El archivo de PAGOS no se encuentra" +
					                                 "creado. Desea crear uno nuevo?","Archivo pago no creado"
					                                 ,MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
												
					if(x == DialogResult.Yes)
					{
						File.Create(archivito).Close();
						MessageBox.Show("El archivo ha sido creado correctamente!",
						                "Archivo TXT Creado",MessageBoxButtons.OK,MessageBoxIcon.Information);
						
					}
					
				}
				else
			 		File.Delete(archivito);
				
				try{
					using (StreamWriter escribirPago = new StreamWriter(archivito))
					{
						foreach (Pago pa in ProcesosPagos.Pagos) 
						{
							
							
							string cod = pa.Codigo; 													
							string ced = pa.Cedula; 
							string nom = pa.Nombre;    
							string ape = pa.Apellido;  
							string num = Convert.ToString(pa.Numero);
							string pos = Convert.ToString(pa.Numero_seleccionado);																			
							string cap = Convert.ToString(pa.Saldo_deudor);
							string inteGan = Convert.ToString(pa.Interes_Pago);							
							string montoPa = Convert.ToString(pa.Monto_Pago);
							string fecha = Convert.ToString(pa.Fecha);
							string TipPago = Convert.ToString(pa.Tipo);
							string Ref = pa.Referencia;
							string montoPres = Convert.ToString(pa.Monto);
							string inteSimp = Convert.ToString(pa.Interes_simple);
							
							
							string p = "|";
							
	string paguito = cod+p+ced+p+nom+p+ape+p+num+p+pos+p+cap+p+inteGan+p+montoPa+p+fecha+p+TipPago+p+
		Ref+p+montoPres+p+inteSimp;
						
								escribirPago.WriteLine(paguito);
						
						}
					
						escribirPago.Close();
					}
					MessageBox.Show("Se han ingresado los datos correctamente al archivo PAGOS.TXT","Ingreso de datos",MessageBoxButtons.OK,MessageBoxIcon.Information);
					
					
				}	catch(Exception ex)
					{
					MessageBox.Show("Error al ingresar los datos al archivo PAGOS.TXT"+ ex.Message,"Error de escritura",MessageBoxButtons.OK,MessageBoxIcon.Error);
					}
				

			}
		
		
				public void Leer_txt()
				{
				string lectura = "PAGOS.txt";
					if(File.Exists(lectura)==false)
						{
					DialogResult s = MessageBox.Show("No se ha encontrado el archivo PAGO.txt. " +
						                                 "desea crearlo?","PAGO.TXT NO ENCONTRADO",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
						
						if(s == DialogResult.Yes)
							{
							MessageBox.Show("Archivo de PAGO.TXT ha sido creado correctamente","Creacion PAGO.TXT",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
								
							File.Create(lectura).Close();
							}
						}
					
					
					using (StreamReader lectorPago = new StreamReader(lectura))
					{
						while (!lectorPago.EndOfStream)
						{
							string linea = lectorPago.ReadLine();
							
							string[] valores = linea.Split('|');
							
							
							codigoCliente= valores[0];
							cedulaCliente= valores[1];
							nombreCliente= valores[2];
							apellidoCliente=valores[3];
							numeroPago= Convert.ToInt32(valores[4]);
							int pos=  Convert.ToInt32(valores[5]);
							float sal_deu = Convert.ToSingle(valores [6]);
							interesPago= Convert.ToSingle(valores[7]);
							float montopago = Convert.ToSingle(valores[8]);
							DateTime fechapago = Convert.ToDateTime(valores[9]);
							int tipo = Convert.ToInt32(valores[10]);
							string refe = valores[11];
							float montopres = Convert.ToSingle(valores[12]);
							interesPrestamo = Convert.ToSingle(valores[13]);
				
							try {
			identificarDatosCliente(pos,sal_deu,montopago,interesPago);
									
			Pago pago = new Pago(codigoCliente,nombreCliente,apellidoCliente,
			 numeroPago,pos,sal_deu,montopago,interesPago,interesPrestamo,fechapago,tipo,refe);
			                     lista_pagos.Agregar_Pago(pago);
							
							} 
							
							catch (Exception ex)
							{
								MessageBox.Show("Error al leer el archivo: PAGOS"+ ex.Message,
								                " ERROR TXT",MessageBoxButtons.OK,MessageBoxIcon.Error );
							}
							
						}
					}
					
					/*MessageBox.Show("ARCHIVOS DE TXTO LEIDOS Y GUARDADOS CORRECTAMENTE EN EL PROGRAMA",
				              "TXT HAN SIDO LEIDOS",MessageBoxButtons.OK,MessageBoxIcon.Information);
				              */
				}
		
		
		
		
	
	

		
		
	}
}