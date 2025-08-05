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
	partial class Gestion_cliente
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gestion_cliente));
			this.lbl_cedula = new System.Windows.Forms.Label();
			this.Codigo = new System.Windows.Forms.TextBox();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.lblNombre = new System.Windows.Forms.Label();
			this.lblApellidos = new System.Windows.Forms.Label();
			this.lblDireccion = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.lblCodigo = new System.Windows.Forms.Label();
			this.Nombres = new System.Windows.Forms.TextBox();
			this.Apellidos = new System.Windows.Forms.TextBox();
			this.Direccion = new System.Windows.Forms.TextBox();
			this.Masculino = new System.Windows.Forms.RadioButton();
			this.Femenino = new System.Windows.Forms.RadioButton();
			this.fecha_nac = new System.Windows.Forms.DateTimePicker();
			this.lblCorreoE = new System.Windows.Forms.Label();
			this.Correo = new System.Windows.Forms.TextBox();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnActualizar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.fecha_registro = new System.Windows.Forms.DateTimePicker();
			this.label1 = new System.Windows.Forms.Label();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.Avatarlbl = new System.Windows.Forms.Label();
			this.Cedula = new System.Windows.Forms.TextBox();
			this.imgCambio = new System.Windows.Forms.Button();
			this.btnReiniciar = new System.Windows.Forms.Button();
			this.codigo_siguiente = new System.Windows.Forms.Button();
			this.codigo_anterior = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// lbl_cedula
			// 
			this.lbl_cedula.BackColor = System.Drawing.Color.Transparent;
			this.lbl_cedula.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbl_cedula.ForeColor = System.Drawing.Color.White;
			this.lbl_cedula.Location = new System.Drawing.Point(43, 104);
			this.lbl_cedula.Name = "lbl_cedula";
			this.lbl_cedula.Size = new System.Drawing.Size(72, 17);
			this.lbl_cedula.TabIndex = 0;
			this.lbl_cedula.Text = "CÉDULA:";
			// 
			// Codigo
			// 
			this.Codigo.Location = new System.Drawing.Point(156, 31);
			this.Codigo.Name = "Codigo";
			this.Codigo.Size = new System.Drawing.Size(100, 20);
			this.Codigo.TabIndex = 1;
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.Transparent;
			this.btnBuscar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBuscar.BackgroundImage")));
			this.btnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnBuscar.FlatAppearance.BorderSize = 0;
			this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBuscar.Font = new System.Drawing.Font("MS Gothic", 11.25F);
			this.btnBuscar.Location = new System.Drawing.Point(272, 27);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(26, 33);
			this.btnBuscar.TabIndex = 2;
			this.btnBuscar.UseVisualStyleBackColor = false;
			// 
			// lblNombre
			// 
			this.lblNombre.BackColor = System.Drawing.Color.Transparent;
			this.lblNombre.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.ForeColor = System.Drawing.Color.White;
			this.lblNombre.Location = new System.Drawing.Point(43, 153);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(72, 19);
			this.lblNombre.TabIndex = 3;
			this.lblNombre.Text = "NOMBRES:";
			// 
			// lblApellidos
			// 
			this.lblApellidos.BackColor = System.Drawing.Color.Transparent;
			this.lblApellidos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblApellidos.ForeColor = System.Drawing.Color.White;
			this.lblApellidos.Location = new System.Drawing.Point(213, 153);
			this.lblApellidos.Name = "lblApellidos";
			this.lblApellidos.Size = new System.Drawing.Size(103, 19);
			this.lblApellidos.TabIndex = 4;
			this.lblApellidos.Text = "APELLIDOS:";
			// 
			// lblDireccion
			// 
			this.lblDireccion.BackColor = System.Drawing.Color.Transparent;
			this.lblDireccion.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDireccion.ForeColor = System.Drawing.Color.White;
			this.lblDireccion.Location = new System.Drawing.Point(26, 341);
			this.lblDireccion.Name = "lblDireccion";
			this.lblDireccion.Size = new System.Drawing.Size(102, 20);
			this.lblDireccion.TabIndex = 5;
			this.lblDireccion.Text = "DIRECCIÓN:";
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(427, 247);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(56, 18);
			this.label4.TabIndex = 6;
			this.label4.Text = "SEXO:";
			// 
			// label5
			// 
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(26, 249);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(191, 16);
			this.label5.TabIndex = 7;
			this.label5.Text = "FECHA DE NACIMIENTO:";
			// 
			// lblCodigo
			// 
			this.lblCodigo.BackColor = System.Drawing.Color.Transparent;
			this.lblCodigo.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCodigo.ForeColor = System.Drawing.Color.White;
			this.lblCodigo.Location = new System.Drawing.Point(44, 29);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(73, 17);
			this.lblCodigo.TabIndex = 8;
			this.lblCodigo.Text = "CÓDIGO:";
			// 
			// Nombres
			// 
			this.Nombres.Location = new System.Drawing.Point(43, 175);
			this.Nombres.Name = "Nombres";
			this.Nombres.Size = new System.Drawing.Size(125, 20);
			this.Nombres.TabIndex = 10;
			// 
			// Apellidos
			// 
			this.Apellidos.Location = new System.Drawing.Point(213, 175);
			this.Apellidos.Name = "Apellidos";
			this.Apellidos.Size = new System.Drawing.Size(133, 20);
			this.Apellidos.TabIndex = 11;
			// 
			// Direccion
			// 
			this.Direccion.Location = new System.Drawing.Point(213, 339);
			this.Direccion.Name = "Direccion";
			this.Direccion.Size = new System.Drawing.Size(183, 20);
			this.Direccion.TabIndex = 12;
			// 
			// Masculino
			// 
			this.Masculino.BackColor = System.Drawing.Color.Transparent;
			this.Masculino.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Masculino.ForeColor = System.Drawing.Color.White;
			this.Masculino.Location = new System.Drawing.Point(427, 269);
			this.Masculino.Name = "Masculino";
			this.Masculino.Size = new System.Drawing.Size(116, 21);
			this.Masculino.TabIndex = 13;
			this.Masculino.TabStop = true;
			this.Masculino.Text = "Masculino";
			this.Masculino.UseVisualStyleBackColor = false;
			// 
			// Femenino
			// 
			this.Femenino.BackColor = System.Drawing.Color.Transparent;
			this.Femenino.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Femenino.ForeColor = System.Drawing.Color.White;
			this.Femenino.Location = new System.Drawing.Point(427, 291);
			this.Femenino.Name = "Femenino";
			this.Femenino.Size = new System.Drawing.Size(103, 20);
			this.Femenino.TabIndex = 14;
			this.Femenino.TabStop = true;
			this.Femenino.Text = "Femenino";
			this.Femenino.UseVisualStyleBackColor = false;
			// 
			// fecha_nac
			// 
			this.fecha_nac.Font = new System.Drawing.Font("MS Gothic", 11.25F);
			this.fecha_nac.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.fecha_nac.Location = new System.Drawing.Point(213, 246);
			this.fecha_nac.Name = "fecha_nac";
			this.fecha_nac.Size = new System.Drawing.Size(103, 22);
			this.fecha_nac.TabIndex = 15;
			// 
			// lblCorreoE
			// 
			this.lblCorreoE.BackColor = System.Drawing.Color.Transparent;
			this.lblCorreoE.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCorreoE.ForeColor = System.Drawing.Color.White;
			this.lblCorreoE.Location = new System.Drawing.Point(26, 378);
			this.lblCorreoE.Name = "lblCorreoE";
			this.lblCorreoE.Size = new System.Drawing.Size(182, 23);
			this.lblCorreoE.TabIndex = 16;
			this.lblCorreoE.Text = "CORREO ELECTRÓNICO:";
			// 
			// Correo
			// 
			this.Correo.Location = new System.Drawing.Point(212, 376);
			this.Correo.Name = "Correo";
			this.Correo.Size = new System.Drawing.Size(184, 20);
			this.Correo.TabIndex = 17;
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnAgregar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
			this.btnAgregar.FlatAppearance.BorderSize = 2;
			this.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
			this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAgregar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAgregar.ForeColor = System.Drawing.Color.Black;
			this.btnAgregar.Location = new System.Drawing.Point(62, 440);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(108, 34);
			this.btnAgregar.TabIndex = 18;
			this.btnAgregar.Text = "AGREGAR";
			this.btnAgregar.UseVisualStyleBackColor = false;
			this.btnAgregar.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnAgregar.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// btnActualizar
			// 
			this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnActualizar.Enabled = false;
			this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
			this.btnActualizar.FlatAppearance.BorderSize = 2;
			this.btnActualizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
			this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnActualizar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnActualizar.ForeColor = System.Drawing.Color.Black;
			this.btnActualizar.Location = new System.Drawing.Point(224, 440);
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.Size = new System.Drawing.Size(114, 34);
			this.btnActualizar.TabIndex = 19;
			this.btnActualizar.Text = "ACTUALIZAR";
			this.btnActualizar.UseVisualStyleBackColor = false;
			this.btnActualizar.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnActualizar.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.btnEliminar.Enabled = false;
			this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
			this.btnEliminar.FlatAppearance.BorderSize = 2;
			this.btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
			this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEliminar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEliminar.ForeColor = System.Drawing.Color.Black;
			this.btnEliminar.Location = new System.Drawing.Point(387, 438);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(108, 34);
			this.btnEliminar.TabIndex = 20;
			this.btnEliminar.Text = "ELIMINAR";
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnEliminar.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// fecha_registro
			// 
			this.fecha_registro.Font = new System.Drawing.Font("MS Gothic", 11.25F);
			this.fecha_registro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.fecha_registro.Location = new System.Drawing.Point(213, 283);
			this.fecha_registro.Name = "fecha_registro";
			this.fecha_registro.Size = new System.Drawing.Size(103, 22);
			this.fecha_registro.TabIndex = 22;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(26, 291);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(182, 16);
			this.label1.TabIndex = 21;
			this.label1.Text = "FECHA DE REGISTRO:";
			// 
			// imageList1
			// 
			this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "_AM__(Arctic_Monkeys).jpg");
			this.imageList1.Images.SetKeyName(1, "16215957639759.jpg");
			this.imageList1.Images.SetKeyName(2, "descarga.jpeg");
			this.imageList1.Images.SetKeyName(3, "images.jpeg");
			this.imageList1.Images.SetKeyName(4, "In_the_Court_of_the_Crimson_King_-_40th_Anniversary_Box_Set_-_Front_cover.jpeg");
			this.imageList1.Images.SetKeyName(5, "Led_Zeppelin_-_Physical_Graffiti.jpg");
			this.imageList1.Images.SetKeyName(6, "NirvanaNevermindalbumcover.jpg");
			this.imageList1.Images.SetKeyName(7, "Pink_Floyd,_Wish_You_Were_Here_(1975).png");
			this.imageList1.Images.SetKeyName(8, "The_Strokes_-_Ist_Tis_It_US_cover.png");
			// 
			// Avatarlbl
			// 
			this.Avatarlbl.ImageIndex = 0;
			this.Avatarlbl.ImageList = this.imageList1;
			this.Avatarlbl.Location = new System.Drawing.Point(413, 29);
			this.Avatarlbl.Name = "Avatarlbl";
			this.Avatarlbl.Size = new System.Drawing.Size(108, 107);
			this.Avatarlbl.TabIndex = 23;
			// 
			// Cedula
			// 
			this.Cedula.Location = new System.Drawing.Point(156, 101);
			this.Cedula.MaxLength = 9;
			this.Cedula.Name = "Cedula";
			this.Cedula.Size = new System.Drawing.Size(100, 20);
			this.Cedula.TabIndex = 24;
			// 
			// imgCambio
			// 
			this.imgCambio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.imgCambio.FlatAppearance.BorderSize = 2;
			this.imgCambio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
			this.imgCambio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.imgCambio.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.imgCambio.ForeColor = System.Drawing.Color.Black;
			this.imgCambio.Location = new System.Drawing.Point(413, 140);
			this.imgCambio.Name = "imgCambio";
			this.imgCambio.Size = new System.Drawing.Size(108, 34);
			this.imgCambio.TabIndex = 25;
			this.imgCambio.Text = "CAMBIAR";
			this.imgCambio.UseVisualStyleBackColor = false;
			this.imgCambio.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.imgCambio.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// btnReiniciar
			// 
			this.btnReiniciar.BackColor = System.Drawing.Color.Transparent;
			this.btnReiniciar.FlatAppearance.BorderSize = 0;
			this.btnReiniciar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
			this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnReiniciar.Font = new System.Drawing.Font("MS Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnReiniciar.ForeColor = System.Drawing.Color.White;
			this.btnReiniciar.Location = new System.Drawing.Point(62, 440);
			this.btnReiniciar.Name = "btnReiniciar";
			this.btnReiniciar.Size = new System.Drawing.Size(108, 34);
			this.btnReiniciar.TabIndex = 26;
			this.btnReiniciar.Text = "REINICIAR";
			this.btnReiniciar.UseVisualStyleBackColor = false;
			this.btnReiniciar.MouseEnter += new System.EventHandler(this.mouseEnter);
			this.btnReiniciar.MouseLeave += new System.EventHandler(this.mouseLeave);
			// 
			// codigo_siguiente
			// 
			this.codigo_siguiente.BackColor = System.Drawing.Color.Transparent;
			this.codigo_siguiente.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("codigo_siguiente.BackgroundImage")));
			this.codigo_siguiente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.codigo_siguiente.FlatAppearance.BorderSize = 0;
			this.codigo_siguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.codigo_siguiente.Location = new System.Drawing.Point(87, 53);
			this.codigo_siguiente.Name = "codigo_siguiente";
			this.codigo_siguiente.Size = new System.Drawing.Size(41, 32);
			this.codigo_siguiente.TabIndex = 27;
			this.codigo_siguiente.Text = ">";
			this.codigo_siguiente.UseVisualStyleBackColor = false;
			// 
			// codigo_anterior
			// 
			this.codigo_anterior.BackColor = System.Drawing.Color.Transparent;
			this.codigo_anterior.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("codigo_anterior.BackgroundImage")));
			this.codigo_anterior.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.codigo_anterior.FlatAppearance.BorderSize = 0;
			this.codigo_anterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.codigo_anterior.Location = new System.Drawing.Point(24, 51);
			this.codigo_anterior.Name = "codigo_anterior";
			this.codigo_anterior.Size = new System.Drawing.Size(39, 32);
			this.codigo_anterior.TabIndex = 28;
			this.codigo_anterior.Text = "<";
			this.codigo_anterior.UseVisualStyleBackColor = false;
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.ForeColor = System.Drawing.Color.Gray;
			this.label2.Location = new System.Drawing.Point(24, 216);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(495, 25);
			this.label2.TabIndex = 29;
			this.label2.Text = "_______________________________________________________________________________";
			// 
			// panel1
			// 
			this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panel1.BackColor = System.Drawing.Color.Transparent;
			this.panel1.Controls.Add(this.pictureBox1);
			this.panel1.Controls.Add(this.btnActualizar);
			this.panel1.Controls.Add(this.codigo_siguiente);
			this.panel1.Controls.Add(this.imgCambio);
			this.panel1.Controls.Add(this.Avatarlbl);
			this.panel1.Controls.Add(this.btnAgregar);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.btnReiniciar);
			this.panel1.Controls.Add(this.lblCorreoE);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.lblDireccion);
			this.panel1.Controls.Add(this.lblCodigo);
			this.panel1.Location = new System.Drawing.Point(-2, -2);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(559, 518);
			this.panel1.TabIndex = 30;
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
			this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pictureBox1.Location = new System.Drawing.Point(324, 285);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(83, 85);
			this.pictureBox1.TabIndex = 27;
			this.pictureBox1.TabStop = false;
			// 
			// Gestion_cliente
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(555, 511);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.codigo_anterior);
			this.Controls.Add(this.Cedula);
			this.Controls.Add(this.fecha_registro);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.Correo);
			this.Controls.Add(this.fecha_nac);
			this.Controls.Add(this.Femenino);
			this.Controls.Add(this.Masculino);
			this.Controls.Add(this.Direccion);
			this.Controls.Add(this.Apellidos);
			this.Controls.Add(this.Nombres);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.lblApellidos);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.Codigo);
			this.Controls.Add(this.lbl_cedula);
			this.Controls.Add(this.panel1);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "Gestion_cliente";
			this.Text = "Gestion_cliente";
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button codigo_anterior;
		private System.Windows.Forms.Button codigo_siguiente;
		private System.Windows.Forms.Button btnReiniciar;
		private System.Windows.Forms.Button imgCambio;
		private System.Windows.Forms.Label Avatarlbl;
		private System.Windows.Forms.ImageList imageList1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DateTimePicker fecha_registro;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnActualizar;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.TextBox Correo;
		private System.Windows.Forms.Label lblCorreoE;
		private System.Windows.Forms.DateTimePicker fecha_nac;
		private System.Windows.Forms.RadioButton Femenino;
		private System.Windows.Forms.RadioButton Masculino;
		private System.Windows.Forms.TextBox Direccion;
		private System.Windows.Forms.TextBox Apellidos;
		private System.Windows.Forms.TextBox Nombres;
		private System.Windows.Forms.TextBox Cedula;
		private System.Windows.Forms.Label lblCodigo;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lblDireccion;
		private System.Windows.Forms.Label lblApellidos;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.TextBox Codigo;
		private System.Windows.Forms.Label lbl_cedula;
	}
}
