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
	
	public partial class Consulta_clientes : Form
	{
		List<string> cedulas = new List<string>();
		int clientes_cantidad=0;		
		public Consulta_clientes()
		{
		
			InitializeComponent();
			cmbxCedulas.SelectedIndexChanged += new EventHandler(cmbxCedulas_SelectedIndexChanged);
			
		}

		void cmbxCedulas_SelectedIndexChanged(object sender, EventArgs e)
		{
			
			Codigo.Text = ProcesosClientes.Clientes[cmbxCedulas.SelectedIndex].Codigo;
			
			Nombre.Text = ProcesosClientes.Clientes[cmbxCedulas.SelectedIndex].Nombre
				+ " " + ProcesosClientes.Clientes[cmbxCedulas.SelectedIndex].Apellido;
			
			MostrarPrestamosCliente();
			MostrarPagosCliente();
			
		}
			
		
		
public void MostrarPrestamosCliente()
{
    try
    {
        DataTable prCli = new DataTable("Prestamos del cliente");

        prCli.Columns.Add("Numero Prestamo", typeof(int));
        prCli.Columns.Add("Interes simple", typeof(int));
        prCli.Columns.Add("Inicio del Prestamo", typeof(DateTime));
        prCli.Columns.Add("Monto del Prestamo", typeof(float));
        prCli.Columns.Add("Meses del Prestamo", typeof(int));
        prCli.Columns.Add("Vencimiento Prestamo", typeof(DateTime));
        prCli.Columns.Add("Interes Ganado", typeof(float));
        prCli.Columns.Add("Saldo deudor", typeof(float));
        prCli.Columns.Add("Monto Pagado", typeof(float));

        int cont = 0;

        while (cont < ProcesosPrestamos.Prestamos.Count)
        {
            if (ProcesosPrestamos.Prestamos[cont].Cedula == cedulas[cmbxCedulas.SelectedIndex])
            {
                float pagosAcu = 0;

                foreach (Pago px in ProcesosPagos.Pagos)
                {
                    if (px.Numero == ProcesosPrestamos.Prestamos[cont].Numero)
                        pagosAcu += px.Monto_Pago;
                }

                prCli.Rows.Add(
                    ProcesosPrestamos.Prestamos[cont].Numero,
                    ProcesosPrestamos.Prestamos[cont].Interes_simple,
                    ProcesosPrestamos.Prestamos[cont].Inicio_prestamo,
                    ProcesosPrestamos.Prestamos[cont].Monto,
                    ProcesosPrestamos.Prestamos[cont].Meses_cantidad,
                    ProcesosPrestamos.Prestamos[cont].Vencimiento_prestamo,
                    ProcesosPrestamos.Prestamos[cont].Interes_Ganado,
                    ProcesosPrestamos.Prestamos[cont].Saldo_deudor,
                    pagosAcu);
            }

            cont++;
        }

       
        dvg2.DataSource = prCli;
    }
   catch (Exception ex)
    {
     
        Console.WriteLine("Error al mostrar los préstamos del cliente: " + ex.Message);
    }
}
		
		public void BtnReiniciarClick(object sender, EventArgs e)
		{
			
			DataTable miTabla = new DataTable();
			
			dvg2.DataSource = miTabla;
			dataGridView3.DataSource = miTabla;
			
			
		}
		
		public void MostrarPagosCliente()
		{
			DataTable pgCli = new DataTable("Pagos del cliente");
			
		
			    pgCli.Columns.Add("Numero de Prestamo", typeof(int)); // int			   
				pgCli.Columns.Add("Monto del pago", typeof(float)); // float
				pgCli.Columns.Add("Fecha del apgo", typeof(DateTime)); // DateTime
				pgCli.Columns.Add("Interes del pago", typeof(float)); // float
				pgCli.Columns.Add("Forma De Pago", typeof(string)); // int
				pgCli.Columns.Add("Referencia ", typeof(string)); // string
			  //pgCli.Columns.Add("Interes ganado",typeof(float)); // float
				pgCli.Columns.Add("Saldo deudor",typeof(float)); // float
				
				
		
				
				
				int cont=0;
					      
					while(cont<ProcesosPagos.Pagos.Count)
					{

		if(ProcesosPagos.Pagos[cont].Cedula==cedulas[cmbxCedulas.SelectedIndex])
		{
			

				string formaPago = tipoPagoString(ProcesosPagos.Pagos[cont].Tipo);
			
				
				
				
			
			
			  pgCli.Rows.Add(ProcesosPagos.Pagos[cont].Numero,
              ProcesosPagos.Pagos[cont].Monto_Pago,
              ProcesosPagos.Pagos[cont].Fecha,
              ProcesosPagos.Pagos[cont].Interes_Ganado,
              formaPago,ProcesosPagos.Pagos[cont].Referencia,
              ProcesosPagos.Pagos[cont].Saldo_deudor);
            
             
					}
		
		cont++;
			}
				
			
			dataGridView3.DataSource = pgCli;
		}
		
		
		
		 public void agregar_lista_clientes()
		 {
		 	cmbxCedulas.Items.Clear();
		 	 cedulas = new List<string>();
		
			
			string ced;
			
			foreach(Cliente cl in ProcesosClientes.Clientes)
			{
				
				ced = cl.Cedula;	
			
			cedulas.Add(ced);				
			cmbxCedulas.Items.Add(Convert.ToString(ced));
				
				
				clientes_cantidad++;
			}			

			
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