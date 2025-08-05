/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/7/2024
 * Time: 10:16 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace prestamos_proyecto
{
	partial class Registro_Pago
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro_Pago));
			this.Capital = new System.Windows.Forms.TextBox();
			this.lblcapital = new System.Windows.Forms.Label();
			this.lblfechapago = new System.Windows.Forms.Label();
			this.lblMontoPago = new System.Windows.Forms.Label();
			this.MontoPago = new System.Windows.Forms.TextBox();
			this.lblTipoPago = new System.Windows.Forms.Label();
			this.CmbxTipoPago = new System.Windows.Forms.ComboBox();
			this.lblReferencia = new System.Windows.Forms.Label();
			this.Referencia = new System.Windows.Forms.TextBox();
			this.lblNombreCliente = new System.Windows.Forms.Label();
			this.lblcedulacliente = new System.Windows.Forms.Label();
			this.NombreCliente = new System.Windows.Forms.TextBox();
			this.MontoPrestamo = new System.Windows.Forms.TextBox();
			this.cmbxNumero = new System.Windows.Forms.ComboBox();
			this.lblnumeroprestamo = new System.Windows.Forms.Label();
			this.lblMontoPrestamo = new System.Windows.Forms.Label();
			this.Fecha_Pago = new System.Windows.Forms.DateTimePicker();
			this.CedulaCliente = new System.Windows.Forms.TextBox();
			this.Registrar = new System.Windows.Forms.Button();
			this.Calcularbtn = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.Interes = new System.Windows.Forms.TextBox();
			this.Reiniciar = new System.Windows.Forms.Button();
			this.pago_siguiente = new System.Windows.Forms.Button();
			this.pago_anterior = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// Capital
			// 
			this.Capital.Location = new System.Drawing.Point(401, 151);
			this.Capital.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Capital.Name = "Capital";
			this.Capital.ReadOnly = true;
			this.Capital.Size = new System.Drawing.Size(116, 21);
			this.Capital.TabIndex = 0;
			
			// 
			// lblcapital
			// 
			this.lblcapital.BackColor = System.Drawing.Color.Transparent;
			this.lblcapital.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblcapital.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblcapital.Location = new System.Drawing.Point(289, 151);
			this.lblcapital.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblcapital.Name = "lblcapital";
			this.lblcapital.Size = new System.Drawing.Size(74, 23);
			this.lblcapital.TabIndex = 1;
			this.lblcapital.Text = "CAPITAL:";
			
			// 
			// lblfechapago
			// 
			this.lblfechapago.BackColor = System.Drawing.Color.Transparent;
			this.lblfechapago.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblfechapago.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblfechapago.Location = new System.Drawing.Point(6, 260);
			this.lblfechapago.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblfechapago.Name = "lblfechapago";
			this.lblfechapago.Size = new System.Drawing.Size(127, 23);
			this.lblfechapago.TabIndex = 3;
			this.lblfechapago.Text = "FECHA DEL PAGO:";
			
			// 
			// lblMontoPago
			// 
			this.lblMontoPago.BackColor = System.Drawing.Color.Transparent;
			this.lblMontoPago.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMontoPago.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblMontoPago.Location = new System.Drawing.Point(6, 206);
			this.lblMontoPago.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblMontoPago.Name = "lblMontoPago";
			this.lblMontoPago.Size = new System.Drawing.Size(127, 23);
			this.lblMontoPago.TabIndex = 5;
			this.lblMontoPago.Text = "MONTO DEL PAGO:";
			
			// 
			// MontoPago
			// 
			this.MontoPago.Location = new System.Drawing.Point(140, 205);
			this.MontoPago.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.MontoPago.MaxLength = 5;
			this.MontoPago.Name = "MontoPago";
			this.MontoPago.Size = new System.Drawing.Size(116, 21);
			this.MontoPago.TabIndex = 4;
			// 
			// lblTipoPago
			// 
			this.lblTipoPago.BackColor = System.Drawing.Color.Transparent;
			this.lblTipoPago.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTipoPago.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblTipoPago.Location = new System.Drawing.Point(289, 254);
			this.lblTipoPago.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblTipoPago.Name = "lblTipoPago";
			this.lblTipoPago.Size = new System.Drawing.Size(115, 23);
			this.lblTipoPago.TabIndex = 7;
			this.lblTipoPago.Text = "TIPO DE PAGO:";
			
			// 
			// CmbxTipoPago
			// 
			this.CmbxTipoPago.FormattingEnabled = true;
			this.CmbxTipoPago.Location = new System.Drawing.Point(401, 251);
			this.CmbxTipoPago.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.CmbxTipoPago.Name = "CmbxTipoPago";
			this.CmbxTipoPago.Size = new System.Drawing.Size(140, 21);
			this.CmbxTipoPago.TabIndex = 8;
			// 
			// lblReferencia
			// 
			this.lblReferencia.BackColor = System.Drawing.Color.Transparent;
			this.lblReferencia.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblReferencia.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblReferencia.Location = new System.Drawing.Point(26, 322);
			this.lblReferencia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblReferencia.Name = "lblReferencia";
			this.lblReferencia.Size = new System.Drawing.Size(99, 17);
			this.lblReferencia.TabIndex = 9;
			this.lblReferencia.Text = "REFERENCIA:";
			
			// 
			// Referencia
			// 
			this.Referencia.Location = new System.Drawing.Point(212, 319);
			this.Referencia.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Referencia.Name = "Referencia";
			this.Referencia.Size = new System.Drawing.Size(215, 21);
			this.Referencia.TabIndex = 10;
			// 
			// lblNombreCliente
			// 
			this.lblNombreCliente.BackColor = System.Drawing.Color.Transparent;
			this.lblNombreCliente.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombreCliente.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblNombreCliente.Location = new System.Drawing.Point(38, 70);
			this.lblNombreCliente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblNombreCliente.Name = "lblNombreCliente";
			this.lblNombreCliente.Size = new System.Drawing.Size(161, 21);
			this.lblNombreCliente.TabIndex = 11;
			this.lblNombreCliente.Text = "NOMBRE DEL CLIENTE:";
			
			// 
			// lblcedulacliente
			// 
			this.lblcedulacliente.BackColor = System.Drawing.Color.Transparent;
			this.lblcedulacliente.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblcedulacliente.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblcedulacliente.Location = new System.Drawing.Point(323, 27);
			this.lblcedulacliente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblcedulacliente.Name = "lblcedulacliente";
			this.lblcedulacliente.Size = new System.Drawing.Size(40, 21);
			this.lblcedulacliente.TabIndex = 13;
			this.lblcedulacliente.Text = "CI:";
			
			// 
			// NombreCliente
			// 
			this.NombreCliente.Location = new System.Drawing.Point(195, 67);
			this.NombreCliente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.NombreCliente.Name = "NombreCliente";
			this.NombreCliente.ReadOnly = true;
			this.NombreCliente.Size = new System.Drawing.Size(241, 21);
			this.NombreCliente.TabIndex = 15;
			// 
			// MontoPrestamo
			// 
			this.MontoPrestamo.Location = new System.Drawing.Point(167, 145);
			this.MontoPrestamo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.MontoPrestamo.Name = "MontoPrestamo";
			this.MontoPrestamo.ReadOnly = true;
			this.MontoPrestamo.Size = new System.Drawing.Size(89, 21);
			this.MontoPrestamo.TabIndex = 19;
			// 
			// cmbxNumero
			// 
			this.cmbxNumero.FormattingEnabled = true;
			this.cmbxNumero.Location = new System.Drawing.Point(113, 23);
			this.cmbxNumero.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.cmbxNumero.Name = "cmbxNumero";
			this.cmbxNumero.Size = new System.Drawing.Size(140, 21);
			this.cmbxNumero.TabIndex = 18;
			// 
			// lblnumeroprestamo
			// 
			this.lblnumeroprestamo.BackColor = System.Drawing.Color.Transparent;
			this.lblnumeroprestamo.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblnumeroprestamo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblnumeroprestamo.Location = new System.Drawing.Point(39, 27);
			this.lblnumeroprestamo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblnumeroprestamo.Name = "lblnumeroprestamo";
			this.lblnumeroprestamo.Size = new System.Drawing.Size(63, 23);
			this.lblnumeroprestamo.TabIndex = 17;
			this.lblnumeroprestamo.Text = "NUMERO:";
			
			// 
			// lblMontoPrestamo
			// 
			this.lblMontoPrestamo.BackColor = System.Drawing.Color.Transparent;
			this.lblMontoPrestamo.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMontoPrestamo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.lblMontoPrestamo.Location = new System.Drawing.Point(6, 148);
			this.lblMontoPrestamo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblMontoPrestamo.Name = "lblMontoPrestamo";
			this.lblMontoPrestamo.Size = new System.Drawing.Size(162, 23);
			this.lblMontoPrestamo.TabIndex = 16;
			this.lblMontoPrestamo.Text = "MONTO DEL PRESTAMO:";
			
			// 
			// Fecha_Pago
			// 
			this.Fecha_Pago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.Fecha_Pago.Location = new System.Drawing.Point(139, 254);
			this.Fecha_Pago.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Fecha_Pago.Name = "Fecha_Pago";
			this.Fecha_Pago.Size = new System.Drawing.Size(116, 21);
			this.Fecha_Pago.TabIndex = 20;
			// 
			// CedulaCliente
			// 
			this.CedulaCliente.Location = new System.Drawing.Point(360, 23);
			this.CedulaCliente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.CedulaCliente.Name = "CedulaCliente";
			this.CedulaCliente.ReadOnly = true;
			this.CedulaCliente.Size = new System.Drawing.Size(106, 21);
			this.CedulaCliente.TabIndex = 21;
			// 
			// Registrar
			// 
			this.Registrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.Registrar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.Registrar.Enabled = false;
			this.Registrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Registrar.FlatAppearance.BorderSize = 2;
			this.Registrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Registrar.Location = new System.Drawing.Point(38, 389);
			this.Registrar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Registrar.Name = "Registrar";
			this.Registrar.Size = new System.Drawing.Size(95, 30);
			this.Registrar.TabIndex = 22;
			this.Registrar.Text = "REGISTRAR";
			this.Registrar.UseVisualStyleBackColor = true;
			// 
			// Calcularbtn
			// 
			this.Calcularbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.Calcularbtn.Cursor = System.Windows.Forms.Cursors.Hand;
			this.Calcularbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Calcularbtn.FlatAppearance.BorderSize = 2;
			this.Calcularbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Calcularbtn.Location = new System.Drawing.Point(226, 389);
			this.Calcularbtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Calcularbtn.Name = "Calcularbtn";
			this.Calcularbtn.Size = new System.Drawing.Size(95, 30);
			this.Calcularbtn.TabIndex = 24;
			this.Calcularbtn.Text = "CALCULAR";
			this.Calcularbtn.UseVisualStyleBackColor = true;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("MS Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label1.Location = new System.Drawing.Point(289, 206);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(74, 23);
			this.label1.TabIndex = 27;
			this.label1.Text = "INTERES:";
			
			// 
			// Interes
			// 
			this.Interes.BackColor = System.Drawing.Color.White;
			this.Interes.Location = new System.Drawing.Point(401, 203);
			this.Interes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Interes.Name = "Interes";
			this.Interes.ReadOnly = true;
			this.Interes.Size = new System.Drawing.Size(116, 21);
			this.Interes.TabIndex = 26;
			// 
			// Reiniciar
			// 
			this.Reiniciar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.Reiniciar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.Reiniciar.Enabled = false;
			this.Reiniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Reiniciar.FlatAppearance.BorderSize = 2;
			this.Reiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Reiniciar.Location = new System.Drawing.Point(416, 389);
			this.Reiniciar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Reiniciar.Name = "Reiniciar";
			this.Reiniciar.Size = new System.Drawing.Size(88, 30);
			this.Reiniciar.TabIndex = 28;
			this.Reiniciar.Text = "REINICIAR";
			this.Reiniciar.UseVisualStyleBackColor = true;
			// 
			// pago_siguiente
			// 
			this.pago_siguiente.BackColor = System.Drawing.Color.Transparent;
			this.pago_siguiente.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pago_siguiente.BackgroundImage")));
			this.pago_siguiente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pago_siguiente.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pago_siguiente.FlatAppearance.BorderSize = 0;
			this.pago_siguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.pago_siguiente.Location = new System.Drawing.Point(435, 311);
			this.pago_siguiente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.pago_siguiente.Name = "pago_siguiente";
			this.pago_siguiente.Size = new System.Drawing.Size(43, 34);
			this.pago_siguiente.TabIndex = 29;
			this.pago_siguiente.Text = ">";
			this.pago_siguiente.UseVisualStyleBackColor = false;
			
			// 
			// pago_anterior
			// 
			this.pago_anterior.BackColor = System.Drawing.Color.Transparent;
			this.pago_anterior.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pago_anterior.BackgroundImage")));
			this.pago_anterior.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pago_anterior.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pago_anterior.FlatAppearance.BorderSize = 0;
			this.pago_anterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.pago_anterior.Location = new System.Drawing.Point(161, 311);
			this.pago_anterior.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.pago_anterior.Name = "pago_anterior";
			this.pago_anterior.Size = new System.Drawing.Size(43, 34);
			this.pago_anterior.TabIndex = 30;
			this.pago_anterior.Text = "<";
			this.pago_anterior.UseVisualStyleBackColor = false;
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.ForeColor = System.Drawing.Color.Gray;
			this.label4.Location = new System.Drawing.Point(27, 93);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(499, 23);
			this.label4.TabIndex = 61;
			this.label4.Text = "_____________________________________________________________________________";
			// 
			// Registro_Pago
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(554, 470);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.pago_anterior);
			this.Controls.Add(this.pago_siguiente);
			this.Controls.Add(this.Reiniciar);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.Interes);
			this.Controls.Add(this.Calcularbtn);
			this.Controls.Add(this.Registrar);
			this.Controls.Add(this.CedulaCliente);
			this.Controls.Add(this.Fecha_Pago);
			this.Controls.Add(this.MontoPrestamo);
			this.Controls.Add(this.cmbxNumero);
			this.Controls.Add(this.lblnumeroprestamo);
			this.Controls.Add(this.lblMontoPrestamo);
			this.Controls.Add(this.NombreCliente);
			this.Controls.Add(this.lblcedulacliente);
			this.Controls.Add(this.lblNombreCliente);
			this.Controls.Add(this.Referencia);
			this.Controls.Add(this.lblReferencia);
			this.Controls.Add(this.CmbxTipoPago);
			this.Controls.Add(this.lblTipoPago);
			this.Controls.Add(this.lblMontoPago);
			this.Controls.Add(this.MontoPago);
			this.Controls.Add(this.lblfechapago);
			this.Controls.Add(this.lblcapital);
			this.Controls.Add(this.Capital);
			this.Font = new System.Drawing.Font("MS Gothic", 10F);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.Name = "Registro_Pago";
			this.Text = "Registro_Pago";
		
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button pago_anterior;
		private System.Windows.Forms.Button pago_siguiente;
		private System.Windows.Forms.Button Reiniciar;
		private System.Windows.Forms.TextBox Interes;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button Calcularbtn;
		private System.Windows.Forms.Button Registrar;
		private System.Windows.Forms.TextBox CedulaCliente;
		private System.Windows.Forms.DateTimePicker Fecha_Pago;
		private System.Windows.Forms.Label lblMontoPrestamo;
		private System.Windows.Forms.Label lblnumeroprestamo;
		private System.Windows.Forms.ComboBox cmbxNumero;
		private System.Windows.Forms.TextBox MontoPrestamo;
		private System.Windows.Forms.Label lblcedulacliente;
		private System.Windows.Forms.TextBox NombreCliente;
		private System.Windows.Forms.Label lblNombreCliente;
		private System.Windows.Forms.TextBox Referencia;
		private System.Windows.Forms.Label lblReferencia;
		private System.Windows.Forms.ComboBox CmbxTipoPago;
		private System.Windows.Forms.Label lblTipoPago;
		private System.Windows.Forms.TextBox MontoPago;
		private System.Windows.Forms.Label lblMontoPago;
		private System.Windows.Forms.Label lblfechapago;
		private System.Windows.Forms.Label lblcapital;
		private System.Windows.Forms.TextBox Capital;
	}
}
