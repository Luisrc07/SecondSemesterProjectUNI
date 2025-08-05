using System;

namespace prestamos_proyecto
{

	public class Cliente
	{
		private string codigo;
		private string nombre;
		private string apellido;
		private string cedula;
		private string direccion;		
		private DateTime nacimiento;
		private DateTime registro;
		private int avatar;
		private bool sex;
		private string correo;
		private bool prestamoActivo;
		
		
		
		public string Codigo {get{return codigo;}set{codigo = value;}}
		public string Nombre {get{return nombre;}set{nombre = value;}}
		public string Apellido {get{return apellido;}set{apellido = value;}}
		public string Cedula {get{return cedula;}set{cedula = value;}}
		public string Direccion {get{return direccion;}set{direccion = value;}}
		public DateTime Nacimiento {get{return nacimiento;}set{nacimiento = value;}}
		public DateTime Registro {get{return registro;}set{registro = value;}}
		public int Avatar {get{return avatar;}set{avatar = value;}}
		public bool Sex {get{return sex;}set{sex = value;}}
		public string Correo {get{return correo;}set{correo = value;}}
		public bool PrestamoActivo { get {return prestamoActivo;} set {prestamoActivo= value;}}
		
		public Cliente()
		{
			/*
		Codigo = 0;
		Nombre = "";
		Apellido = "";
		Cedula = 0;
		Direccion = "";
		Nacimiento = DateTime.Now;
		Registro = DateTime.Now;
		Avatar = 0;
		Sex = false;
		Correo = "";*/
		}
		
		public Cliente(string cod,string nom,string ape,string ced,string dir,DateTime nac,DateTime reg,int ava,bool se, string co )
		{
			Codigo = cod;
			Nombre = nom;
			Apellido = ape;
			Cedula = ced;
			Direccion = dir;
			Nacimiento = nac;
			Registro = reg;
			Avatar = ava;
			Sex = se;
			Correo = co;
			PrestamoActivo=false;
		}
	}
}
