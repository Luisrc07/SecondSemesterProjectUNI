/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/7/2024
 * Time: 12:40 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace prestamos_proyecto
{
	/// <summary>
	/// Description of Cuentax.
	/// </summary>
	public class Cuenta
	{
		private string usuario;
		private string contrasena;
		private string tipo_cuenta;
		
		
		private List<Cuenta> cuentas = new List<Cuenta>();
		
		public string Usuario {get{return usuario;}set{usuario = value;}}
		public string Contrasena {get{return contrasena;}set{contrasena = value;}}
		public string Tipo_Cuenta { get{return tipo_cuenta;} set {tipo_cuenta= value;}}
		
		
		public List<Cuenta> Cuentas {get{return cuentas;}set{cuentas = value;}}
		
		
		public Cuenta(){}
		
		
		
		public Cuenta(string a, string b,string c)
		{			
			Usuario = a;
			Contrasena = b;			
			Tipo_Cuenta = c;
			
		}
		
		
	
		public void definir_cuentas(){
			
			Cuenta admin = new Cuenta("Admin","Admin","Administrador");
			Cuenta gerente = new Cuenta("Gerente", "1234","Gerente");
			
			Cuentas.Add(admin);
			Cuentas.Add(gerente);
		}
	
		
		
		public bool Verificar_usuario(string user, string password)
		{
			
		foreach (Cuenta x in Cuentas) 
		{
			if(user == x.Usuario && password == x.Contrasena)
			{
				
			return true;
			}
		}
		return false;
	}
		
		
	
	
		
	
		public Cuenta ObtenerDatos(string usuario)
	{
			Cuenta u = new Cuenta();
			foreach(Cuenta x in Cuentas){
				if(x.Usuario == usuario)
					u=x;
			}
			
			return u;
	}
	
		
	
		
		
	}
}
