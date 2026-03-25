namespace Radiobotones
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rbtsin = new System.Windows.Forms.RadioButton();
            this.rbt10 = new System.Windows.Forms.RadioButton();
            this.rbt20 = new System.Windows.Forms.RadioButton();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtmonto = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre del cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Monto de compra";
            // 
            // rbtsin
            // 
            this.rbtsin.AutoSize = true;
            this.rbtsin.Location = new System.Drawing.Point(6, 22);
            this.rbtsin.Name = "rbtsin";
            this.rbtsin.Size = new System.Drawing.Size(121, 20);
            this.rbtsin.TabIndex = 2;
            this.rbtsin.TabStop = true;
            this.rbtsin.Text = "(Sin descuento)";
            this.rbtsin.UseVisualStyleBackColor = true;
            // 
            // rbt10
            // 
            this.rbt10.AutoSize = true;
            this.rbt10.Location = new System.Drawing.Point(6, 62);
            this.rbt10.Name = "rbt10";
            this.rbt10.Size = new System.Drawing.Size(147, 20);
            this.rbt10.TabIndex = 3;
            this.rbt10.TabStop = true;
            this.rbt10.Text = "(10% de descuento)";
            this.rbt10.UseVisualStyleBackColor = true;
            // 
            // rbt20
            // 
            this.rbt20.AutoSize = true;
            this.rbt20.Location = new System.Drawing.Point(6, 102);
            this.rbt20.Name = "rbt20";
            this.rbt20.Size = new System.Drawing.Size(147, 20);
            this.rbt20.TabIndex = 4;
            this.rbt20.TabStop = true;
            this.rbt20.Text = "(20% de descuento)";
            this.rbt20.UseVisualStyleBackColor = true;
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(243, 62);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(192, 22);
            this.txtnombre.TabIndex = 5;
            // 
            // txtmonto
            // 
            this.txtmonto.Location = new System.Drawing.Point(243, 111);
            this.txtmonto.Name = "txtmonto";
            this.txtmonto.Size = new System.Drawing.Size(192, 22);
            this.txtmonto.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbt10);
            this.groupBox1.Controls.Add(this.rbtsin);
            this.groupBox1.Controls.Add(this.rbt20);
            this.groupBox1.Location = new System.Drawing.Point(100, 181);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 132);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo de cliente";
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(100, 360);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(123, 34);
            this.btncalcular.TabIndex = 8;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.Location = new System.Drawing.Point(277, 360);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(123, 34);
            this.btnlimpiar.TabIndex = 9;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.UseVisualStyleBackColor = true;
            this.btnlimpiar.Click += new System.EventHandler(this.btnlimpiar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(547, 450);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtmonto);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Cálculo de descuento en tienda";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbtsin;
        private System.Windows.Forms.RadioButton rbt10;
        private System.Windows.Forms.RadioButton rbt20;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtmonto;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnlimpiar;
    }
}

