
using System;
using System.Collections.Generic;

namespace prestamos_proyecto
{
	
	public class ProcesosPrestamos
	{
		private	static List<Prestamo> prestamos;
	 	public static  List<Prestamo> Prestamos {get{return prestamos;}set{prestamos = value;}}
		
		
		
		public ProcesosPrestamos()
		{
			Prestamos = new List<Prestamo>();
		}
			
		
		
		
		public void Agregar_Prestamo(Prestamo x)
		{
			Prestamo pr = new Prestamo();
			
		
			Prestamos.Add(x);
		}
		
		
		
		public int Cantidad()
			{
			
			return Prestamos.Count+1;
		}
		
		
		
		public Prestamo Buscar(int num)
			{
			
			Prestamo p = new Prestamo();
			
				int contador = -1;
				
		
				foreach (Prestamo prestamo in Prestamos) 
				{	
				contador ++;
				if(num == prestamo.Numero)			
				p = Prestamos [contador]; 
			
				}
		
			return p;
			}
		
		public void eliminar_prestamo(int pos)			
		  { 
            if(prestamos.Count>0 && pos>=0)
            prestamos.RemoveAt(pos);

        }
	}
}

