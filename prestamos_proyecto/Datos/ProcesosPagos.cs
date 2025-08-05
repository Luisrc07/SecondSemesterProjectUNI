using System;
using System.Collections.Generic;

namespace prestamos_proyecto
{

	public class ProcesosPagos
	{
		private static List<Pago> pagos;
		public  static List<Pago> Pagos { get {return pagos;} set {pagos=value;}}
		
		
		public ProcesosPagos()
		{
			Pagos = new List<Pago>();
		}
		
		public void Agregar_Pago(Pago paguito)
		{ 
			Pagos.Add(paguito);
		
		}
		
		
		public Pago buscar(int num,DateTime dia)
		{
			
			Pago paguito = new Pago();
			
			foreach(Pago pg in Pagos)			
			if(pg.Numero==num && pg.Fecha==dia)
					paguito=pg;
					
				
				
		
			
			
			return paguito;
		}
		
		
		public void Eliminar_Pago(int pos)
		{ 
			if(Pagos.Count>0 && pos>=0)
			Pagos.RemoveAt(pos);
		
		}
		
		
		
		
	}
}