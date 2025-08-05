using System;

namespace prestamos_proyecto
{
	
	public class Prestamo : Cliente
	{		
		
		
		
		private int numero;		
		private DateTime inicio_prestamo;			
		private float monto;		
		private int meses_cantidad;		
		private DateTime vencimiento_prestamo;				
		private float interes_simple;
		private float saldo_deudor;
		private float interes_ganado;
	
				
		public int Numero {get { return numero; }set { numero = value; }}					
		public DateTime Inicio_prestamo {get { return inicio_prestamo; }set { inicio_prestamo = value; }}		
		public int Meses_cantidad {	get { return meses_cantidad; } set { meses_cantidad = value; }}		
		public float Monto {get { return monto; } set { monto = value; }}		
		public DateTime Vencimiento_prestamo {get {return vencimiento_prestamo; }set { vencimiento_prestamo = value; }}		
		public float Interes_simple {	get {return interes_simple; } set {interes_simple = value; }}
		public float Saldo_deudor { get {return saldo_deudor; } set { saldo_deudor= value;}}
		public float Interes_Ganado{get{return interes_ganado;}set{interes_ganado = value;}}
		
		
		
		public Prestamo(int a,string c,string d,string e, DateTime f, int g, float h, DateTime i,float j)
		{					
		
			Numero=a;			
			Cedula=c;
			Nombre=d;
			Apellido=e;		
			Inicio_prestamo=f;
			Meses_cantidad=g;
			Monto=h;
			Vencimiento_prestamo=i;
			Interes_simple=j;
			Interes_Ganado = 0;
			Saldo_deudor=Monto;
			PrestamoActivo=true;		
		}
		
		
		public Prestamo(){}
		
		
	
			
		
		
	
	}
}