/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/2/2024
 * Time: 7:09 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace prestamos_proyecto
{
	partial class Opciones_usuario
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Opciones_usuario));
			this.btnGestionClientes = new System.Windows.Forms.Button();
			this.btnConsultaClientes = new System.Windows.Forms.Button();
			this.btnConsultaPrestamosyPagos = new System.Windows.Forms.Button();
			this.btnGestionPrestamos = new System.Windows.Forms.Button();
			this.btnRegistroPagos = new System.Windows.Forms.Button();
			this.Grabar_TXT = new System.Windows.Forms.Button();
			this.Foto = new System.Windows.Forms.Panel();
			this.nirvana = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.panelsito = new System.Windows.Forms.Panel();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnOpcion_cliente = new System.Windows.Forms.Button();
			this.btnOpciones_prestamo = new System.Windows.Forms.Button();
			this.panel_cliente = new System.Windows.Forms.Panel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.Foto.SuspendLayout();
			this.panelsito.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panel_cliente.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnGestionClientes
			// 
			this.btnGestionClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnGestionClientes.Cursor = System.Windows.Forms.Cursors.Arrow;
			this.btnGestionClientes.FlatAppearance.BorderSize = 0;
			this.btnGestionClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnGestionClientes.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGestionClientes.ForeColor = System.Drawing.Color.White;
			this.btnGestionClientes.Location = new System.Drawing.Point(2, 44);
			this.btnGestionClientes.Name = "btnGestionClientes";
			this.btnGestionClientes.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.btnGestionClientes.Size = new System.Drawing.Size(255, 40);
			this.btnGestionClientes.TabIndex = 6;
			this.btnGestionClientes.Text = "GESTION";
			this.btnGestionClientes.UseVisualStyleBackColor = false;
			this.btnGestionClientes.Click += new System.EventHandler(this.BtnGestionClientesClick);
			// 
			// btnConsultaClientes
			// 
			this.btnConsultaClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnConsultaClientes.FlatAppearance.BorderSize = 0;
			this.btnConsultaClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnConsultaClientes.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnConsultaClientes.ForeColor = System.Drawing.Color.White;
			this.btnConsultaClientes.Location = new System.Drawing.Point(2, 0);
			this.btnConsultaClientes.Name = "btnConsultaClientes";
			this.btnConsultaClientes.Size = new System.Drawing.Size(255, 36);
			this.btnConsultaClientes.TabIndex = 7;
			this.btnConsultaClientes.Text = "CONSULTA";
			this.btnConsultaClientes.UseVisualStyleBackColor = false;
			// 
			// btnConsultaPrestamosyPagos
			// 
			this.btnConsultaPrestamosyPagos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnConsultaPrestamosyPagos.FlatAppearance.BorderSize = 0;
			this.btnConsultaPrestamosyPagos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnConsultaPrestamosyPagos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnConsultaPrestamosyPagos.ForeColor = System.Drawing.Color.White;
			this.btnConsultaPrestamosyPagos.Location = new System.Drawing.Point(0, 348);
			this.btnConsultaPrestamosyPagos.Name = "btnConsultaPrestamosyPagos";
			this.btnConsultaPrestamosyPagos.Size = new System.Drawing.Size(280, 33);
			this.btnConsultaPrestamosyPagos.TabIndex = 10;
			this.btnConsultaPrestamosyPagos.Text = "CONSULTA DE PRÉSTAMOS Y PAGOS";
			this.btnConsultaPrestamosyPagos.UseVisualStyleBackColor = false;
			this.btnConsultaPrestamosyPagos.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnConsultaPrestamosyPagos.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// btnGestionPrestamos
			// 
			this.btnGestionPrestamos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnGestionPrestamos.FlatAppearance.BorderSize = 0;
			this.btnGestionPrestamos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnGestionPrestamos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGestionPrestamos.ForeColor = System.Drawing.Color.White;
			this.btnGestionPrestamos.Location = new System.Drawing.Point(276, 243);
			this.btnGestionPrestamos.Name = "btnGestionPrestamos";
			this.btnGestionPrestamos.Size = new System.Drawing.Size(257, 34);
			this.btnGestionPrestamos.TabIndex = 11;
			this.btnGestionPrestamos.Text = "REGISTRO Y CONSULTA";
			this.btnGestionPrestamos.UseVisualStyleBackColor = false;
			this.btnGestionPrestamos.Visible = false;
			// 
			// btnRegistroPagos
			// 
			this.btnRegistroPagos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnRegistroPagos.FlatAppearance.BorderSize = 0;
			this.btnRegistroPagos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRegistroPagos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRegistroPagos.ForeColor = System.Drawing.Color.White;
			this.btnRegistroPagos.Image = ((System.Drawing.Image)(resources.GetObject("btnRegistroPagos.Image")));
			this.btnRegistroPagos.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnRegistroPagos.Location = new System.Drawing.Point(0, 297);
			this.btnRegistroPagos.Name = "btnRegistroPagos";
			this.btnRegistroPagos.Size = new System.Drawing.Size(270, 33);
			this.btnRegistroPagos.TabIndex = 15;
			this.btnRegistroPagos.Text = "REGISTRAR PAGO";
			this.btnRegistroPagos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnRegistroPagos.UseVisualStyleBackColor = false;
			this.btnRegistroPagos.Click += new System.EventHandler(this.BtnRegistroPagosClick);
			this.btnRegistroPagos.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnRegistroPagos.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// Grabar_TXT
			// 
			this.Grabar_TXT.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Grabar_TXT.BackgroundImage")));
			this.Grabar_TXT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.Grabar_TXT.FlatAppearance.BorderSize = 0;
			this.Grabar_TXT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Grabar_TXT.ForeColor = System.Drawing.Color.Transparent;
			this.Grabar_TXT.Location = new System.Drawing.Point(168, 113);
			this.Grabar_TXT.Name = "Grabar_TXT";
			this.Grabar_TXT.Size = new System.Drawing.Size(22, 22);
			this.Grabar_TXT.TabIndex = 17;
			this.Grabar_TXT.UseVisualStyleBackColor = true;
			// 
			// Foto
			// 
			this.Foto.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Foto.BackgroundImage")));
			this.Foto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.Foto.Controls.Add(this.nirvana);
			this.Foto.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.Foto.Location = new System.Drawing.Point(6, 3);
			this.Foto.Name = "Foto";
			this.Foto.Size = new System.Drawing.Size(162, 159);
			this.Foto.TabIndex = 18;
			// 
			// nirvana
			// 
			this.nirvana.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.nirvana.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("nirvana.BackgroundImage")));
			this.nirvana.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.nirvana.Location = new System.Drawing.Point(8, 5);
			this.nirvana.Name = "nirvana";
			this.nirvana.Size = new System.Drawing.Size(145, 140);
			this.nirvana.TabIndex = 0;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(168, 80);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 20);
			this.label1.TabIndex = 19;
			this.label1.Text = "ADMIN";
			// 
			// panelsito
			// 
			this.panelsito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panelsito.Controls.Add(this.label3);
			this.panelsito.Controls.Add(this.label2);
			this.panelsito.Controls.Add(this.Grabar_TXT);
			this.panelsito.Controls.Add(this.label1);
			this.panelsito.Controls.Add(this.pictureBox1);
			this.panelsito.Controls.Add(this.btnOpcion_cliente);
			this.panelsito.Controls.Add(this.btnOpciones_prestamo);
			this.panelsito.Controls.Add(this.Foto);
			this.panelsito.Controls.Add(this.btnRegistroPagos);
			this.panelsito.Controls.Add(this.btnConsultaPrestamosyPagos);
			this.panelsito.Location = new System.Drawing.Point(-2, 1);
			this.panelsito.Name = "panelsito";
			this.panelsito.Size = new System.Drawing.Size(272, 483);
			this.panelsito.TabIndex = 20;
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.ForeColor = System.Drawing.Color.DimGray;
			this.label3.Location = new System.Drawing.Point(30, 151);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(230, 21);
			this.label3.TabIndex = 24;
			this.label3.Text = "____________________________________";
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(168, 50);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(92, 20);
			this.label2.TabIndex = 23;
			this.label2.Text = "USUARIO";
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(41, 387);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(164, 66);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 25;
			this.pictureBox1.TabStop = false;
			// 
			// btnOpcion_cliente
			// 
			this.btnOpcion_cliente.AutoEllipsis = true;
			this.btnOpcion_cliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnOpcion_cliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnOpcion_cliente.FlatAppearance.BorderSize = 0;
			this.btnOpcion_cliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnOpcion_cliente.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOpcion_cliente.ForeColor = System.Drawing.Color.White;
			this.btnOpcion_cliente.Image = ((System.Drawing.Image)(resources.GetObject("btnOpcion_cliente.Image")));
			this.btnOpcion_cliente.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnOpcion_cliente.Location = new System.Drawing.Point(2, 190);
			this.btnOpcion_cliente.Name = "btnOpcion_cliente";
			this.btnOpcion_cliente.Size = new System.Drawing.Size(270, 33);
			this.btnOpcion_cliente.TabIndex = 21;
			this.btnOpcion_cliente.Text = "OPCIONES CLIENTES";
			this.btnOpcion_cliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnOpcion_cliente.UseVisualStyleBackColor = false;
			this.btnOpcion_cliente.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnOpcion_cliente.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// btnOpciones_prestamo
			// 
			this.btnOpciones_prestamo.AutoEllipsis = true;
			this.btnOpciones_prestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnOpciones_prestamo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnOpciones_prestamo.FlatAppearance.BorderSize = 0;
			this.btnOpciones_prestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnOpciones_prestamo.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOpciones_prestamo.ForeColor = System.Drawing.Color.White;
			this.btnOpciones_prestamo.Image = ((System.Drawing.Image)(resources.GetObject("btnOpciones_prestamo.Image")));
			this.btnOpciones_prestamo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnOpciones_prestamo.Location = new System.Drawing.Point(0, 243);
			this.btnOpciones_prestamo.Name = "btnOpciones_prestamo";
			this.btnOpciones_prestamo.Size = new System.Drawing.Size(270, 33);
			this.btnOpciones_prestamo.TabIndex = 22;
			this.btnOpciones_prestamo.Text = "OPCIONES PRESTAMO";
			this.btnOpciones_prestamo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnOpciones_prestamo.UseVisualStyleBackColor = false;
			this.btnOpciones_prestamo.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnOpciones_prestamo.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// panel_cliente
			// 
			this.panel_cliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel_cliente.Controls.Add(this.btnConsultaClientes);
			this.panel_cliente.Controls.Add(this.btnGestionClientes);
			this.panel_cliente.Location = new System.Drawing.Point(276, 162);
			this.panel_cliente.Name = "panel_cliente";
			this.panel_cliente.Size = new System.Drawing.Size(257, 87);
			this.panel_cliente.TabIndex = 21;
			this.panel_cliente.Visible = false;
			// 
			// panel1
			// 
			this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
			this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.panel1.Location = new System.Drawing.Point(1, -41);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(974, 540);
			this.panel1.TabIndex = 22;
			// 
			// Opciones_usuario
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.Black;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(689, 452);
			this.Controls.Add(this.panel_cliente);
			this.Controls.Add(this.btnGestionPrestamos);
			this.Controls.Add(this.panelsito);
			this.Controls.Add(this.panel1);
			this.ForeColor = System.Drawing.SystemColors.ControlText;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "Opciones_usuario";
			this.Text = "Menu";
			this.Load += new System.EventHandler(this.Opciones_usuarioLoad);
			this.Foto.ResumeLayout(false);
			this.panelsito.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panel_cliente.ResumeLayout(false);
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Panel nirvana;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Panel panel_cliente;
		private System.Windows.Forms.Button btnOpcion_cliente;
		private System.Windows.Forms.Button btnOpciones_prestamo;
		private System.Windows.Forms.Panel panelsito;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel Foto;
		private System.Windows.Forms.Button Grabar_TXT;
		private System.Windows.Forms.Button btnRegistroPagos;
		private System.Windows.Forms.Button btnGestionPrestamos;
		private System.Windows.Forms.Button btnConsultaPrestamosyPagos;
		private System.Windows.Forms.Button btnConsultaClientes;
		private System.Windows.Forms.Button btnGestionClientes;
		
		
		
	
		
		
	}
}
