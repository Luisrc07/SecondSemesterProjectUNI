/*
 * Created by SharpDevelop.
 * User: raulq
 * Date: 3/2/2024
 * Time: 6:38 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace prestamos_proyecto
{
	partial class Consulta_clientes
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			this.label1 = new System.Windows.Forms.Label();
			this.dvg2 = new System.Windows.Forms.DataGridView();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.btnReiniciar = new System.Windows.Forms.Button();
			this.dataGridView3 = new System.Windows.Forms.DataGridView();
			this.Codigo = new System.Windows.Forms.TextBox();
			this.Nombre = new System.Windows.Forms.TextBox();
			this.cmbxCedulas = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.dvg2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(44, 7);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(56, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "código";
			// 
			// dvg2
			// 
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.dvg2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.dvg2.BackgroundColor = System.Drawing.Color.Gray;
			this.dvg2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dvg2.DefaultCellStyle = dataGridViewCellStyle2;
			this.dvg2.Location = new System.Drawing.Point(33, 110);
			this.dvg2.Name = "dvg2";
			this.dvg2.ReadOnly = true;
			this.dvg2.Size = new System.Drawing.Size(494, 210);
			this.dvg2.TabIndex = 2;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(44, 31);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 23);
			this.label2.TabIndex = 3;
			this.label2.Text = "cedula";
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(43, 52);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(67, 23);
			this.label3.TabIndex = 4;
			this.label3.Text = "nombre";
			// 
			// btnReiniciar
			// 
			this.btnReiniciar.Location = new System.Drawing.Point(279, 45);
			this.btnReiniciar.Margin = new System.Windows.Forms.Padding(2);
			this.btnReiniciar.Name = "btnReiniciar";
			this.btnReiniciar.Size = new System.Drawing.Size(73, 35);
			this.btnReiniciar.TabIndex = 7;
			this.btnReiniciar.Text = "Reiniciar";
			this.btnReiniciar.UseVisualStyleBackColor = true;
			this.btnReiniciar.Click += new System.EventHandler(this.BtnReiniciarClick);
			// 
			// dataGridView3
			// 
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView3.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dataGridView3.BackgroundColor = System.Drawing.Color.Gray;
			this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dataGridView3.DefaultCellStyle = dataGridViewCellStyle4;
			this.dataGridView3.Location = new System.Drawing.Point(33, 338);
			this.dataGridView3.Name = "dataGridView3";
			this.dataGridView3.ReadOnly = true;
			this.dataGridView3.Size = new System.Drawing.Size(512, 152);
			this.dataGridView3.TabIndex = 9;
			// 
			// Codigo
			// 
			this.Codigo.Location = new System.Drawing.Point(115, 7);
			this.Codigo.Margin = new System.Windows.Forms.Padding(2);
			this.Codigo.Name = "Codigo";
			this.Codigo.Size = new System.Drawing.Size(134, 20);
			this.Codigo.TabIndex = 10;
			// 
			// Nombre
			// 
			this.Nombre.Location = new System.Drawing.Point(115, 55);
			this.Nombre.Margin = new System.Windows.Forms.Padding(2);
			this.Nombre.Name = "Nombre";
			this.Nombre.Size = new System.Drawing.Size(134, 20);
			this.Nombre.TabIndex = 12;
			// 
			// cmbxCedulas
			// 
			this.cmbxCedulas.FormattingEnabled = true;
			this.cmbxCedulas.Location = new System.Drawing.Point(115, 31);
			this.cmbxCedulas.Name = "cmbxCedulas";
			this.cmbxCedulas.Size = new System.Drawing.Size(134, 21);
			this.cmbxCedulas.TabIndex = 13;
			// 
			// Consulta_clientes
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(616, 522);
			this.Controls.Add(this.cmbxCedulas);
			this.Controls.Add(this.Nombre);
			this.Controls.Add(this.Codigo);
			this.Controls.Add(this.dataGridView3);
			this.Controls.Add(this.btnReiniciar);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.dvg2);
			this.Controls.Add(this.label1);
			this.Name = "Consulta_clientes";
			this.Text = "Consulta_clientes";
			((System.ComponentModel.ISupportInitialize)(this.dvg2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ComboBox cmbxCedulas;
		private System.Windows.Forms.DataGridView dataGridView3;
		private System.Windows.Forms.TextBox Codigo;
		private System.Windows.Forms.Button btnReiniciar;
		private System.Windows.Forms.TextBox Nombre;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.DataGridView dvg2;
		private System.Windows.Forms.Label label1;
	}
}
