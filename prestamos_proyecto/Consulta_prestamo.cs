using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace prestamos_proyecto
{

	public partial class Consulta_prestamos_Y_Pagos : Form
	{
		public Consulta_prestamos_Y_Pagos()
		{

			InitializeComponent();
			
			
			
			
		}
		
		
		public void Mostrar_Prestamos()
		{
			DataTable table = new DataTable();
			
			table.Columns.Add ("Código del Cliente", typeof(string)); // string
            table.Columns.Add ("Cédula del Cliente", typeof(string)); // int
            table.Columns.Add ("Nombre del Cliente", typeof(string)); // string
            table.Columns.Add ("Apellido del Cliente", typeof(string)); // string
            table.Columns.Add ("Número del Préstamo", typeof(int)); // int
            table.Columns.Add ("Monto del Pago", typeof(float)); // float
             table.Columns.Add ("Tipo de Pago", typeof(string)); // string
            table.Columns.Add ("Referencia", typeof(string)); // string            
            table.Columns.Add ("Interés del Pago)", typeof(float)); // float
            table.Columns.Add ("Fecha del Pago", typeof(DateTime)); // DateTime             
            table.Columns.Add ("Saldo Deudor", typeof(float)); // float            
            table.Columns.Add ("Monto del Préstamo", typeof(float)); // float
            table.Columns.Add ("Interés del Préstamo", typeof(float)); // float
            
            
            
            
            
                   int i=0;
            
          while(i<ProcesosPagos.Pagos.Count)
          {
        	if(ProcesosPagos.Pagos.Count>0){
          		
          		
          		int pos=0;
          		foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
          		{
          			if(pr.Numero==ProcesosPagos.Pagos[i].Numero)
          			break;
          			pos++;
          		}
          		
          		
				string tipo = tipoPagoString(ProcesosPagos.Pagos[i].Tipo);
            	
          table.Rows.Add(ProcesosPagos.Pagos[i].Codigo,
                                ProcesosPagos.Pagos[i].Cedula,ProcesosPagos.Pagos[i].Nombre,
                                ProcesosPagos.Pagos[i].Apellido,ProcesosPagos.Pagos[i].Numero,
                                ProcesosPagos.Pagos[i].Monto_Pago,tipo,
                                ProcesosPagos.Pagos[i].Referencia,
                                ProcesosPagos.Pagos[i].Interes_Pago,ProcesosPagos.Pagos[i].Fecha,
                                ProcesosPagos.Pagos[i].Saldo_deudor,                               
                                ProcesosPrestamos.Prestamos[pos].Monto,
                                ProcesosPrestamos.Prestamos[pos].Interes_simple);
				
			
            	i++;
           }
            
            
            
          }
            
            dataGridView.DataSource = table;
            
	}


		
		
		public void actualizarTabla()
		{
			DataTable miTabla = new DataTable();

			dataGridView.DataSource = miTabla;
			
		}
		
		
		
		string tipoPagoString(int tipo)
		{
			
			if(tipo==0)
		return "EFECTIVO";
			else if(tipo==1)
				return "ZELLE";
					else if(tipo==2)
				return "PAGOMOVIL";
					else if(tipo==3)
				return "BINANCE";		
						else
				return "PAYPAL";
		}
		
		
		
	
		
	

	}
	
}