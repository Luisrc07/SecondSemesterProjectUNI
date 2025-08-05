using System;

namespace prestamos_proyecto
{
	
	public class Pago : Prestamo
	{
		
		private DateTime fecha;
		private float monto_pago;
		private float interes_pago;
		private int tipo;
		private string referencia;		
		private int numero_seleccionado;
		
		
		public DateTime Fecha  { get {return fecha;} set { fecha=value;} }
		public float Monto_Pago { get {return monto_pago;} set { monto_pago=value;} }
		public int Tipo { get {return tipo;} set { tipo=value;} }
		public string Referencia  { get {return referencia;} set { referencia=value;} }
		public float Interes_Pago  { get {return interes_pago;} set {interes_pago=value;} }
		public int Numero_seleccionado  { get {return numero_seleccionado;} set {numero_seleccionado=value;} }
		
		public Pago()
		{
			
		}
		
		
		
		public Pago(string _cod,string nom, string ape, int _num,int _pos, float deuda, float pagado,float ganancia, float interes, DateTime _fecha, int _tipo, string _referencia)
		{
			
			Codigo=_cod;
			
			foreach(Cliente cl in ProcesosClientes.Clientes)
				if(Codigo==cl.Codigo)
					Cedula=cl.Cedula;
			
			Nombre=nom;
			Apellido=ape;			
			Numero=_num;
			Numero_seleccionado=_pos;
			Saldo_deudor=deuda;
			Interes_Pago=ganancia;
			Interes_simple=interes;
			foreach(Prestamo pr in ProcesosPrestamos.Prestamos)
				if(_num==pr.Numero)			
					Monto=pr.Monto;
					
			Fecha = _fecha;
			Tipo = _tipo;
			Monto_Pago = pagado;
			Interes_Pago = ganancia;
			
			
				if(Tipo==0)
			Referencia="";
				else
			Referencia=_referencia;
				
	
		}
		
	}
}