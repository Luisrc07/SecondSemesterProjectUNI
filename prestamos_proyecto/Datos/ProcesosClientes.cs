using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace prestamos_proyecto
{

	public class ProcesosClientes
	{
		private	static List<Cliente> clientes;
		public static List<Cliente> Clientes {get{return clientes;}set{clientes = value;}}
		
		public ProcesosClientes()
		{
			Clientes = new List<Cliente>();
		}
		
		
		
		public bool Validacion_correo(string x)
		{
			try{
				
            string patron = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            
            return Regex.IsMatch(x, patron);
        }catch (Exception){
            return false;
        				  }
		
			
		}
		
		public bool validacion_cedula(string x)
		{
		 
        string Nacional = @"^V[1-3]\d{6,7}$";

       
        string Extranjero = @"^E[8-9]\d{7}$";

        if (Regex.IsMatch(x,Nacional) || Regex.IsMatch(x,Extranjero))
        {
            return true;
        }

        return false;
    }
		
		
			public bool codigo_registrado(string cod)
			{
			
			bool existencia=false;
			
			foreach(Cliente cl in Clientes){
				
				if(cl.Codigo==cod)
					existencia=true;
			}
			
			return existencia;
			}
		
		
		
		public bool cedula_registrada(string ced)
		{
			
			bool existencia=false;
			
			foreach(Cliente cl in Clientes){
				
				if(cl.Cedula==ced)
					existencia=true;
			}
			
			return existencia;
		}
		
		
		
		
		
		public void Agregar_Cliente(Cliente x)
		{
			Clientes.Add(x);
		}
		
		
		
		
		
	
		
		
		
		
		public Cliente Buscar(string x)
			{
				int contador = -1;
				Cliente v = new Cliente();
		
				foreach (Cliente z in Clientes) 
			{	
				contador ++;
				
				if(x == z.Codigo)			
				v = Clientes [contador]; 
			
		    }
		
			return v;
			}
		
		
		
		public Prestamo bucar_cedulas_prestamo(string ced)
			{
			Prestamo prestamito = new Prestamo();
			int contador = -1;
				
				foreach (Prestamo pr in ProcesosPrestamos.Prestamos) 
				{
					contador ++;
					if(ced == pr.Cedula)
					{
						prestamito = ProcesosPrestamos.Prestamos[contador];
					}
				
				}
				return prestamito;
			}
		}
	}
