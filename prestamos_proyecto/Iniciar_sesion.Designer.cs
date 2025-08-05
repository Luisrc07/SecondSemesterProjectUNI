/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/2/2024
 * Time: 6:41 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace prestamos_proyecto
{
	partial class Iniciar_Sesion
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Iniciar_Sesion));
			this.Usuariotxt = new System.Windows.Forms.TextBox();
			this.ContrasenaTxt = new System.Windows.Forms.TextBox();
			this.usuario_etiqueta = new System.Windows.Forms.Label();
			this.contraseña_etiqueta = new System.Windows.Forms.Label();
			this.Ingresar = new System.Windows.Forms.Button();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.opciones_stripMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ayudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.másInformaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// Usuariotxt
			// 
			this.Usuariotxt.Location = new System.Drawing.Point(91, 265);
			this.Usuariotxt.Name = "Usuariotxt";
			this.Usuariotxt.Size = new System.Drawing.Size(126, 20);
			this.Usuariotxt.TabIndex = 0;
			this.Usuariotxt.TextChanged += new System.EventHandler(this.UsuarioTextChanged);
			// 
			// ContrasenaTxt
			// 
			this.ContrasenaTxt.Location = new System.Drawing.Point(91, 323);
			this.ContrasenaTxt.Name = "ContrasenaTxt";
			this.ContrasenaTxt.PasswordChar = '*';
			this.ContrasenaTxt.Size = new System.Drawing.Size(126, 20);
			this.ContrasenaTxt.TabIndex = 1;
			// 
			// usuario_etiqueta
			// 
			this.usuario_etiqueta.BackColor = System.Drawing.Color.Transparent;
			this.usuario_etiqueta.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.usuario_etiqueta.ForeColor = System.Drawing.Color.White;
			this.usuario_etiqueta.Location = new System.Drawing.Point(91, 247);
			this.usuario_etiqueta.Name = "usuario_etiqueta";
			this.usuario_etiqueta.Size = new System.Drawing.Size(91, 15);
			this.usuario_etiqueta.TabIndex = 2;
			this.usuario_etiqueta.Text = "USUARIO";
			// 
			// contraseña_etiqueta
			// 
			this.contraseña_etiqueta.BackColor = System.Drawing.Color.Transparent;
			this.contraseña_etiqueta.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.contraseña_etiqueta.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.contraseña_etiqueta.Location = new System.Drawing.Point(91, 305);
			this.contraseña_etiqueta.Name = "contraseña_etiqueta";
			this.contraseña_etiqueta.Size = new System.Drawing.Size(126, 15);
			this.contraseña_etiqueta.TabIndex = 3;
			this.contraseña_etiqueta.Text = "CONTRASEÑA";
			// 
			// Ingresar
			// 
			this.Ingresar.BackColor = System.Drawing.Color.Transparent;
			this.Ingresar.FlatAppearance.BorderColor = System.Drawing.Color.Goldenrod;
			this.Ingresar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
			this.Ingresar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
			this.Ingresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Ingresar.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Ingresar.ForeColor = System.Drawing.Color.White;
			this.Ingresar.Location = new System.Drawing.Point(102, 363);
			this.Ingresar.Name = "Ingresar";
			this.Ingresar.Size = new System.Drawing.Size(106, 31);
			this.Ingresar.TabIndex = 5;
			this.Ingresar.Text = "INGRESAR";
			this.Ingresar.UseVisualStyleBackColor = false;
			this.Ingresar.Click += new System.EventHandler(this.IngresarClick);
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.opciones_stripMenu,
									this.ayudaToolStripMenuItem,
									this.másInformaciónToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(320, 24);
			this.menuStrip1.TabIndex = 6;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// opciones_stripMenu
			// 
			this.opciones_stripMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.salirToolStripMenuItem});
			this.opciones_stripMenu.Name = "opciones_stripMenu";
			this.opciones_stripMenu.Size = new System.Drawing.Size(69, 20);
			this.opciones_stripMenu.Text = "Opciones";
			// 
			// salirToolStripMenuItem
			// 
			this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
			this.salirToolStripMenuItem.Size = new System.Drawing.Size(96, 22);
			this.salirToolStripMenuItem.Text = "Salir";
			this.salirToolStripMenuItem.Click += new System.EventHandler(this.SalirToolStripMenuItemClick);
			// 
			// ayudaToolStripMenuItem
			// 
			this.ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
			this.ayudaToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
			this.ayudaToolStripMenuItem.Text = "Ayuda";
			// 
			// másInformaciónToolStripMenuItem
			// 
			this.másInformaciónToolStripMenuItem.Name = "másInformaciónToolStripMenuItem";
			this.másInformaciónToolStripMenuItem.Size = new System.Drawing.Size(109, 20);
			this.másInformaciónToolStripMenuItem.Text = "Más información";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.Red;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(320, 420);
			this.ControlBox = false;
			this.Controls.Add(this.Ingresar);
			this.Controls.Add(this.contraseña_etiqueta);
			this.Controls.Add(this.usuario_etiqueta);
			this.Controls.Add(this.ContrasenaTxt);
			this.Controls.Add(this.Usuariotxt);
			this.Controls.Add(this.menuStrip1);
			this.ForeColor = System.Drawing.SystemColors.ControlText;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "MainForm";
			this.Text = "Inicio de Sesion";
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ayudaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem másInformaciónToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem opciones_stripMenu;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.Button Ingresar;
		private System.Windows.Forms.Label contraseña_etiqueta;
		private System.Windows.Forms.Label usuario_etiqueta;
		private System.Windows.Forms.TextBox ContrasenaTxt;
		private System.Windows.Forms.TextBox Usuariotxt;
	}
}
