/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/2/2024
 * Time: 6:40 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace prestamos_proyecto
{
	partial class Gestion_prestamo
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gestion_prestamo));
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnActualizar = new System.Windows.Forms.Button();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.Fecha_Inicio = new System.Windows.Forms.DateTimePicker();
			this.lblCodigo = new System.Windows.Forms.Label();
			this.lblInicio = new System.Windows.Forms.Label();
			this.lblNombreCliente = new System.Windows.Forms.Label();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.NumeroPrestamo = new System.Windows.Forms.TextBox();
			this.cmbxCedulaCliente = new System.Windows.Forms.ComboBox();
			this.Fecha_Vencimiento = new System.Windows.Forms.DateTimePicker();
			this.lblVencimiento = new System.Windows.Forms.Label();
			this.Monto = new System.Windows.Forms.TextBox();
			this.lblMonto = new System.Windows.Forms.Label();
			this.lblMeses = new System.Windows.Forms.Label();
			this.MesesCantidad = new System.Windows.Forms.NumericUpDown();
			this.label3 = new System.Windows.Forms.Label();
			this.Interes_simple = new System.Windows.Forms.TextBox();
			this.btnReiniciar = new System.Windows.Forms.Button();
			this.lblcedula = new System.Windows.Forms.Label();
			this.NombreCliente = new System.Windows.Forms.TextBox();
			this.numero_anterior = new System.Windows.Forms.Button();
			this.numero_siguiente = new System.Windows.Forms.Button();
			this.Saldodeudor = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.InteresGan = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.MesesCantidad)).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnEliminar.Enabled = false;
			this.btnEliminar.FlatAppearance.BorderSize = 2;
			this.btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEliminar.Font = new System.Drawing.Font("MS Gothic", 12F);
			this.btnEliminar.ForeColor = System.Drawing.Color.Black;
			this.btnEliminar.Location = new System.Drawing.Point(402, 485);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(108, 34);
			this.btnEliminar.TabIndex = 41;
			this.btnEliminar.Text = "ELIMINAR";
			this.btnEliminar.UseVisualStyleBackColor = false;
			
		
			// 
			// btnActualizar
			// 
			this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnActualizar.Enabled = false;
			this.btnActualizar.FlatAppearance.BorderSize = 2;
			this.btnActualizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnActualizar.Font = new System.Drawing.Font("MS Gothic", 12F);
			this.btnActualizar.ForeColor = System.Drawing.Color.Black;
			this.btnActualizar.Location = new System.Drawing.Point(235, 485);
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.Size = new System.Drawing.Size(108, 34);
			this.btnActualizar.TabIndex = 40;
			this.btnActualizar.Text = "ACTUALIZAR";
			this.btnActualizar.UseVisualStyleBackColor = false;
		
		
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnAgregar.FlatAppearance.BorderSize = 2;
			this.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAgregar.Font = new System.Drawing.Font("MS Gothic", 12F);
			this.btnAgregar.ForeColor = System.Drawing.Color.Black;
			this.btnAgregar.Location = new System.Drawing.Point(69, 485);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(108, 34);
			this.btnAgregar.TabIndex = 39;
			this.btnAgregar.Text = "AGREGAR";
			this.btnAgregar.UseCompatibleTextRendering = true;
			this.btnAgregar.UseVisualStyleBackColor = false;

			// 
			// Fecha_Inicio
			// 
			this.Fecha_Inicio.Location = new System.Drawing.Point(317, 289);
			this.Fecha_Inicio.Name = "Fecha_Inicio";
			this.Fecha_Inicio.Size = new System.Drawing.Size(181, 20);
			this.Fecha_Inicio.TabIndex = 36;
			// 
			// lblCodigo
			// 
			this.lblCodigo.BackColor = System.Drawing.Color.Transparent;
			this.lblCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCodigo.ForeColor = System.Drawing.Color.White;
			this.lblCodigo.Location = new System.Drawing.Point(91, 33);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(65, 21);
			this.lblCodigo.TabIndex = 29;
			this.lblCodigo.Text = "NÚMERO:";
			// 
			// lblInicio
			// 
			this.lblInicio.BackColor = System.Drawing.Color.Transparent;
			this.lblInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblInicio.ForeColor = System.Drawing.Color.White;
			this.lblInicio.Location = new System.Drawing.Point(63, 293);
			this.lblInicio.Name = "lblInicio";
			this.lblInicio.Size = new System.Drawing.Size(185, 23);
			this.lblInicio.TabIndex = 28;
			this.lblInicio.Text = "INICIO DEL PRÉSTAMO:";
			// 
			// lblNombreCliente
			// 
			this.lblNombreCliente.BackColor = System.Drawing.Color.Transparent;
			this.lblNombreCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombreCliente.ForeColor = System.Drawing.Color.White;
			this.lblNombreCliente.Location = new System.Drawing.Point(317, 123);
			this.lblNombreCliente.Name = "lblNombreCliente";
			this.lblNombreCliente.Size = new System.Drawing.Size(202, 15);
			this.lblNombreCliente.TabIndex = 24;
			this.lblNombreCliente.Text = "NOMBRE DEL CLIENTE:";
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.Transparent;
			this.btnBuscar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBuscar.BackgroundImage")));
			this.btnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnBuscar.FlatAppearance.BorderSize = 0;
			this.btnBuscar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
			this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBuscar.Location = new System.Drawing.Point(214, 54);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(36, 28);
			this.btnBuscar.TabIndex = 23;
			this.btnBuscar.UseVisualStyleBackColor = false;
			// 
			// NumeroPrestamo
			// 
			this.NumeroPrestamo.Location = new System.Drawing.Point(91, 57);
			this.NumeroPrestamo.Name = "NumeroPrestamo";
			this.NumeroPrestamo.Size = new System.Drawing.Size(86, 20);
			this.NumeroPrestamo.TabIndex = 22;
			// 
			// cmbxCedulaCliente
			// 
			this.cmbxCedulaCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbxCedulaCliente.FormattingEnabled = true;
			this.cmbxCedulaCliente.Location = new System.Drawing.Point(91, 140);
			this.cmbxCedulaCliente.Name = "cmbxCedulaCliente";
			this.cmbxCedulaCliente.Size = new System.Drawing.Size(91, 21);
			this.cmbxCedulaCliente.TabIndex = 42;
			// 
			// Fecha_Vencimiento
			// 
			this.Fecha_Vencimiento.Enabled = false;
			this.Fecha_Vencimiento.Location = new System.Drawing.Point(316, 342);
			this.Fecha_Vencimiento.Name = "Fecha_Vencimiento";
			this.Fecha_Vencimiento.Size = new System.Drawing.Size(181, 20);
			this.Fecha_Vencimiento.TabIndex = 44;
			// 
			// lblVencimiento
			// 
			this.lblVencimiento.BackColor = System.Drawing.Color.Transparent;
			this.lblVencimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblVencimiento.ForeColor = System.Drawing.Color.White;
			this.lblVencimiento.Location = new System.Drawing.Point(62, 342);
			this.lblVencimiento.Name = "lblVencimiento";
			this.lblVencimiento.Size = new System.Drawing.Size(211, 22);
			this.lblVencimiento.TabIndex = 43;
			this.lblVencimiento.Text = "VENCIMIENTO DEL PRÉSTAMO:";
			// 
			// Monto
			// 
			this.Monto.Location = new System.Drawing.Point(317, 183);
			this.Monto.Name = "Monto";
			this.Monto.Size = new System.Drawing.Size(112, 20);
			this.Monto.TabIndex = 46;
			// 
			// lblMonto
			// 
			this.lblMonto.BackColor = System.Drawing.Color.Transparent;
			this.lblMonto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMonto.ForeColor = System.Drawing.Color.White;
			this.lblMonto.Location = new System.Drawing.Point(91, 183);
			this.lblMonto.Name = "lblMonto";
			this.lblMonto.Size = new System.Drawing.Size(60, 21);
			this.lblMonto.TabIndex = 45;
			this.lblMonto.Text = "MONTO:";
			// 
			// lblMeses
			// 
			this.lblMeses.BackColor = System.Drawing.Color.Transparent;
			this.lblMeses.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMeses.ForeColor = System.Drawing.Color.White;
			this.lblMeses.Location = new System.Drawing.Point(63, 247);
			this.lblMeses.Name = "lblMeses";
			this.lblMeses.Size = new System.Drawing.Size(158, 24);
			this.lblMeses.TabIndex = 47;
			this.lblMeses.Text = "CANTIDAD DE MESES:";
			// 
			// MesesCantidad
			// 
			this.MesesCantidad.Location = new System.Drawing.Point(316, 247);
			this.MesesCantidad.Maximum = new decimal(new int[] {
									12,
									0,
									0,
									0});
			this.MesesCantidad.Minimum = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.MesesCantidad.Name = "MesesCantidad";
			this.MesesCantidad.ReadOnly = true;
			this.MesesCantidad.Size = new System.Drawing.Size(37, 20);
			this.MesesCantidad.TabIndex = 48;
			this.MesesCantidad.Value = new decimal(new int[] {
									1,
									0,
									0,
									0});
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(59, 402);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(152, 23);
			this.label3.TabIndex = 49;
			this.label3.Text = "(%) INTERÉS SIMPLE ";
			// 
			// Interes_simple
			// 
			this.Interes_simple.Location = new System.Drawing.Point(63, 428);
			this.Interes_simple.Name = "Interes_simple";
			this.Interes_simple.ReadOnly = true;
			this.Interes_simple.Size = new System.Drawing.Size(100, 20);
			this.Interes_simple.TabIndex = 50;
			// 
			// btnReiniciar
			// 
			this.btnReiniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnReiniciar.FlatAppearance.BorderSize = 2;
			this.btnReiniciar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
			this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnReiniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnReiniciar.ForeColor = System.Drawing.Color.Black;
			this.btnReiniciar.Location = new System.Drawing.Point(345, 48);
			this.btnReiniciar.Name = "btnReiniciar";
			this.btnReiniciar.Size = new System.Drawing.Size(108, 34);
			this.btnReiniciar.TabIndex = 51;
			this.btnReiniciar.Text = "REINICIAR";
			this.btnReiniciar.UseVisualStyleBackColor = false;
	
			// 
			// lblcedula
			// 
			this.lblcedula.BackColor = System.Drawing.Color.Transparent;
			this.lblcedula.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblcedula.ForeColor = System.Drawing.Color.White;
			this.lblcedula.Location = new System.Drawing.Point(91, 120);
			this.lblcedula.Name = "lblcedula";
			this.lblcedula.Size = new System.Drawing.Size(65, 17);
			this.lblcedula.TabIndex = 52;
			this.lblcedula.Text = "CEDULA";
			// 
			// NombreCliente
			// 
			this.NombreCliente.Location = new System.Drawing.Point(317, 141);
			this.NombreCliente.Name = "NombreCliente";
			this.NombreCliente.ReadOnly = true;
			this.NombreCliente.Size = new System.Drawing.Size(221, 20);
			this.NombreCliente.TabIndex = 53;
			// 
			// numero_anterior
			// 
			this.numero_anterior.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("numero_anterior.BackgroundImage")));
			this.numero_anterior.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.numero_anterior.FlatAppearance.BorderSize = 0;
			this.numero_anterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.numero_anterior.Location = new System.Drawing.Point(59, 55);
			this.numero_anterior.Name = "numero_anterior";
			this.numero_anterior.Size = new System.Drawing.Size(26, 27);
			this.numero_anterior.TabIndex = 54;
			this.numero_anterior.UseVisualStyleBackColor = true;
			// 
			// numero_siguiente
			// 
			this.numero_siguiente.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("numero_siguiente.BackgroundImage")));
			this.numero_siguiente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.numero_siguiente.FlatAppearance.BorderSize = 0;
			this.numero_siguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.numero_siguiente.Location = new System.Drawing.Point(173, 53);
			this.numero_siguiente.Name = "numero_siguiente";
			this.numero_siguiente.Size = new System.Drawing.Size(38, 27);
			this.numero_siguiente.TabIndex = 55;
			this.numero_siguiente.UseVisualStyleBackColor = true;
			// 
			// Saldodeudor
			// 
			this.Saldodeudor.Location = new System.Drawing.Point(235, 428);
			this.Saldodeudor.Name = "Saldodeudor";
			this.Saldodeudor.ReadOnly = true;
			this.Saldodeudor.Size = new System.Drawing.Size(100, 20);
			this.Saldodeudor.TabIndex = 57;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(235, 402);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(112, 23);
			this.label1.TabIndex = 56;
			this.label1.Text = "SALDO DEUDOR";
			// 
			// InteresGan
			// 
			this.InteresGan.Location = new System.Drawing.Point(405, 428);
			this.InteresGan.Name = "InteresGan";
			this.InteresGan.ReadOnly = true;
			this.InteresGan.Size = new System.Drawing.Size(100, 20);
			this.InteresGan.TabIndex = 59;
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(405, 402);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(138, 23);
			this.label2.TabIndex = 58;
			this.label2.Text = "INTERES GANADO";
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.ForeColor = System.Drawing.Color.Gray;
			this.label4.Location = new System.Drawing.Point(39, 204);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(480, 23);
			this.label4.TabIndex = 60;
			this.label4.Text = "_____________________________________________________________________________";
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.Transparent;
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.btnEliminar);
			this.panel1.Controls.Add(this.btnActualizar);
			this.panel1.Controls.Add(this.InteresGan);
			this.panel1.Controls.Add(this.btnAgregar);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.Saldodeudor);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.numero_siguiente);
			this.panel1.Controls.Add(this.numero_anterior);
			this.panel1.Controls.Add(this.NombreCliente);
			this.panel1.Controls.Add(this.lblcedula);
			this.panel1.Controls.Add(this.btnReiniciar);
			this.panel1.Controls.Add(this.Interes_simple);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.MesesCantidad);
			this.panel1.Controls.Add(this.lblMeses);
			this.panel1.Controls.Add(this.Monto);
			this.panel1.Controls.Add(this.lblMonto);
			this.panel1.Controls.Add(this.Fecha_Vencimiento);
			this.panel1.Controls.Add(this.lblVencimiento);
			this.panel1.Controls.Add(this.cmbxCedulaCliente);
			this.panel1.Controls.Add(this.Fecha_Inicio);
			this.panel1.Controls.Add(this.lblCodigo);
			this.panel1.Controls.Add(this.lblInicio);
			this.panel1.Controls.Add(this.lblNombreCliente);
			this.panel1.Controls.Add(this.btnBuscar);
			this.panel1.Controls.Add(this.NumeroPrestamo);
			this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.panel1.Location = new System.Drawing.Point(2, 2);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(576, 560);
			this.panel1.TabIndex = 61;
			// 
			// Gestion_prestamo
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(579, 563);
			this.Controls.Add(this.panel1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "Gestion_prestamo";
			this.Text = "Gestion_prestamo";
		
			((System.ComponentModel.ISupportInitialize)(this.MesesCantidad)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox InteresGan;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox Saldodeudor;
		private System.Windows.Forms.Button numero_siguiente;
		private System.Windows.Forms.Button numero_anterior;
		private System.Windows.Forms.TextBox NombreCliente;
		private System.Windows.Forms.Label lblcedula;
		private System.Windows.Forms.Button btnReiniciar;
		private System.Windows.Forms.TextBox Interes_simple;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.NumericUpDown MesesCantidad;
		private System.Windows.Forms.Label lblMeses;
		private System.Windows.Forms.Label lblVencimiento;
		private System.Windows.Forms.DateTimePicker Fecha_Vencimiento;
		private System.Windows.Forms.ComboBox cmbxCedulaCliente;
		private System.Windows.Forms.TextBox NumeroPrestamo;
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.Label lblNombreCliente;
		private System.Windows.Forms.Label lblInicio;
		private System.Windows.Forms.Label lblCodigo;
		private System.Windows.Forms.DateTimePicker Fecha_Inicio;
		private System.Windows.Forms.Label lblMonto;
		private System.Windows.Forms.TextBox Monto;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.Button btnActualizar;
		private System.Windows.Forms.Button btnEliminar;
		
	
	
	}
}
