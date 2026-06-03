namespace Vista.Configuraciones
{
    partial class FormPagoPlanes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            panelHeader = new Panel();
            lblTitulo = new Label();
            btnSalir = new Button();
            groupBox1 = new GroupBox();
            panelDerecha = new Panel();
            groupBoxServicios = new GroupBox();
            flowLayoutServicios = new FlowLayoutPanel();
            TxtPrecio = new TextBox();
            label6 = new Label();
            txtdesc = new TextBox();
            label8 = new Label();
            TxtPrecioFinal = new TextBox();
            label7 = new Label();
            panelIzquierda = new Panel();
            chCobroDeServicios = new CheckBox();
            TxtCuotaNro = new TextBox();
            label3 = new Label();
            TxtFechaVencimiento = new TextBox();
            label4 = new Label();
            lbPatente = new Label();
            label9 = new Label();
            txtTipo = new TextBox();
            label10 = new Label();
            label11 = new Label();
            panelPago = new Panel();
            checkBox1 = new CheckBox();
            cbmMetodo = new ComboBox();
            label1 = new Label();
            btnPago = new Button();
            label2 = new Label();
            TimerHora = new System.Windows.Forms.Timer(components);
            ticketBindingSource = new BindingSource(components);
            txtTotServ = new TextBox();
            label5 = new Label();
            panel1.SuspendLayout();
            panelHeader.SuspendLayout();
            groupBox1.SuspendLayout();
            panelDerecha.SuspendLayout();
            groupBoxServicios.SuspendLayout();
            panelIzquierda.SuspendLayout();
            panelPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ticketBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 30, 30);
            panel1.Controls.Add(panelHeader);
            panel1.Controls.Add(btnSalir);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btnPago);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(20);
            panel1.Size = new Size(1099, 808);
            panel1.TabIndex = 36;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 122, 204);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(20, 20);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1059, 70);
            panelHeader.TabIndex = 55;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(443, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Pago cuota de Plan Mensual";
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.BackColor = Color.FromArgb(220, 53, 69);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(899, 738);
            btnSalir.Margin = new Padding(4, 3, 4, 3);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(180, 50);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "✖ Cancelar";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.FromArgb(37, 37, 38);
            groupBox1.Controls.Add(panelDerecha);
            groupBox1.Controls.Add(panelIzquierda);
            groupBox1.Controls.Add(panelPago);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.ForeColor = Color.FromArgb(0, 122, 204);
            groupBox1.Location = new Point(20, 110);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(20);
            groupBox1.Size = new Size(1059, 622);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalles del Plan";
            // 
            // panelDerecha
            // 
            panelDerecha.Controls.Add(label5);
            panelDerecha.Controls.Add(txtTotServ);
            panelDerecha.Controls.Add(groupBoxServicios);
            panelDerecha.Controls.Add(TxtPrecio);
            panelDerecha.Controls.Add(label6);
            panelDerecha.Controls.Add(txtdesc);
            panelDerecha.Controls.Add(label8);
            panelDerecha.Controls.Add(TxtPrecioFinal);
            panelDerecha.Controls.Add(label7);
            panelDerecha.Dock = DockStyle.Right;
            panelDerecha.Location = new Point(486, 47);
            panelDerecha.Name = "panelDerecha";
            panelDerecha.Size = new Size(553, 445);
            panelDerecha.TabIndex = 56;
            // 
            // groupBoxServicios
            // 
            groupBoxServicios.Controls.Add(flowLayoutServicios);
            groupBoxServicios.FlatStyle = FlatStyle.Flat;
            groupBoxServicios.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            groupBoxServicios.ForeColor = Color.FromArgb(0, 122, 204);
            groupBoxServicios.Location = new Point(20, 3);
            groupBoxServicios.Name = "groupBoxServicios";
            groupBoxServicios.Padding = new Padding(10, 5, 10, 10);
            groupBoxServicios.Size = new Size(530, 202);
            groupBoxServicios.TabIndex = 48;
            groupBoxServicios.TabStop = false;
            groupBoxServicios.Text = "🔧 Servicios a liquidar";
            // 
            // flowLayoutServicios
            // 
            flowLayoutServicios.AutoScroll = true;
            flowLayoutServicios.BackColor = Color.FromArgb(37, 37, 38);
            flowLayoutServicios.Dock = DockStyle.Fill;
            flowLayoutServicios.FlowDirection = FlowDirection.TopDown;
            flowLayoutServicios.Location = new Point(10, 29);
            flowLayoutServicios.Name = "flowLayoutServicios";
            flowLayoutServicios.Padding = new Padding(5);
            flowLayoutServicios.Size = new Size(510, 163);
            flowLayoutServicios.TabIndex = 0;
            flowLayoutServicios.WrapContents = false;
            // 
            // TxtPrecio
            // 
            TxtPrecio.BackColor = Color.FromArgb(45, 45, 48);
            TxtPrecio.BorderStyle = BorderStyle.FixedSingle;
            TxtPrecio.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            TxtPrecio.ForeColor = Color.White;
            TxtPrecio.Location = new Point(300, 220);
            TxtPrecio.Margin = new Padding(4, 3, 4, 3);
            TxtPrecio.Name = "TxtPrecio";
            TxtPrecio.ReadOnly = true;
            TxtPrecio.Size = new Size(240, 39);
            TxtPrecio.TabIndex = 42;
            TxtPrecio.TextAlign = HorizontalAlignment.Right;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.White;
            label6.Location = new Point(20, 225);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(122, 28);
            label6.TabIndex = 43;
            label6.Text = "💵 Subtotal";
            // 
            // txtdesc
            // 
            txtdesc.BackColor = Color.FromArgb(45, 45, 48);
            txtdesc.BorderStyle = BorderStyle.FixedSingle;
            txtdesc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtdesc.ForeColor = Color.FromArgb(40, 167, 69);
            txtdesc.Location = new Point(189, 329);
            txtdesc.Margin = new Padding(4, 3, 4, 3);
            txtdesc.Name = "txtdesc";
            txtdesc.ReadOnly = true;
            txtdesc.Size = new Size(240, 39);
            txtdesc.TabIndex = 47;
            txtdesc.TextAlign = HorizontalAlignment.Right;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label8.ForeColor = Color.White;
            label8.Location = new Point(29, 334);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(143, 28);
            label8.TabIndex = 46;
            label8.Text = "🏷️ Descuento";
            // 
            // TxtPrecioFinal
            // 
            TxtPrecioFinal.BackColor = Color.FromArgb(45, 45, 48);
            TxtPrecioFinal.BorderStyle = BorderStyle.FixedSingle;
            TxtPrecioFinal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            TxtPrecioFinal.ForeColor = Color.FromArgb(0, 204, 153);
            TxtPrecioFinal.Location = new Point(189, 379);
            TxtPrecioFinal.Margin = new Padding(4, 3, 4, 3);
            TxtPrecioFinal.Name = "TxtPrecioFinal";
            TxtPrecioFinal.ReadOnly = true;
            TxtPrecioFinal.Size = new Size(240, 45);
            TxtPrecioFinal.TabIndex = 44;
            TxtPrecioFinal.TextAlign = HorizontalAlignment.Right;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.FromArgb(0, 204, 153);
            label7.Location = new Point(29, 386);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(133, 32);
            label7.TabIndex = 45;
            label7.Text = "💰 TOTAL:";
            // 
            // panelIzquierda
            // 
            panelIzquierda.Controls.Add(chCobroDeServicios);
            panelIzquierda.Controls.Add(TxtCuotaNro);
            panelIzquierda.Controls.Add(label3);
            panelIzquierda.Controls.Add(TxtFechaVencimiento);
            panelIzquierda.Controls.Add(label4);
            panelIzquierda.Controls.Add(lbPatente);
            panelIzquierda.Controls.Add(label9);
            panelIzquierda.Controls.Add(txtTipo);
            panelIzquierda.Controls.Add(label10);
            panelIzquierda.Controls.Add(label11);
            panelIzquierda.Dock = DockStyle.Left;
            panelIzquierda.Location = new Point(20, 47);
            panelIzquierda.Name = "panelIzquierda";
            panelIzquierda.Size = new Size(460, 445);
            panelIzquierda.TabIndex = 55;
            // 
            // chCobroDeServicios
            // 
            chCobroDeServicios.AutoSize = true;
            chCobroDeServicios.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chCobroDeServicios.ForeColor = Color.White;
            chCobroDeServicios.Location = new Point(20, 329);
            chCobroDeServicios.Name = "chCobroDeServicios";
            chCobroDeServicios.Size = new Size(278, 32);
            chCobroDeServicios.TabIndex = 55;
            chCobroDeServicios.Text = "Cobrar servicios pendientes";
            chCobroDeServicios.UseVisualStyleBackColor = true;
            chCobroDeServicios.CheckedChanged += chCobroDeServicios_CheckedChanged;
            // 
            // TxtCuotaNro
            // 
            TxtCuotaNro.BackColor = Color.FromArgb(45, 45, 48);
            TxtCuotaNro.BorderStyle = BorderStyle.FixedSingle;
            TxtCuotaNro.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            TxtCuotaNro.ForeColor = Color.White;
            TxtCuotaNro.Location = new Point(20, 204);
            TxtCuotaNro.Margin = new Padding(4, 3, 4, 3);
            TxtCuotaNro.Name = "TxtCuotaNro";
            TxtCuotaNro.ReadOnly = true;
            TxtCuotaNro.Size = new Size(280, 37);
            TxtCuotaNro.TabIndex = 55;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 173);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(110, 28);
            label3.TabIndex = 57;
            label3.Text = "Cuota Nro:";
            // 
            // TxtFechaVencimiento
            // 
            TxtFechaVencimiento.BackColor = Color.FromArgb(45, 45, 48);
            TxtFechaVencimiento.BorderStyle = BorderStyle.FixedSingle;
            TxtFechaVencimiento.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            TxtFechaVencimiento.ForeColor = Color.White;
            TxtFechaVencimiento.Location = new Point(20, 275);
            TxtFechaVencimiento.Margin = new Padding(4, 3, 4, 3);
            TxtFechaVencimiento.Name = "TxtFechaVencimiento";
            TxtFechaVencimiento.ReadOnly = true;
            TxtFechaVencimiento.Size = new Size(280, 37);
            TxtFechaVencimiento.TabIndex = 56;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(20, 243);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(211, 28);
            label4.TabIndex = 58;
            label4.Text = "Fecha de vencimiento";
            // 
            // lbPatente
            // 
            lbPatente.AutoSize = true;
            lbPatente.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lbPatente.ForeColor = Color.FromArgb(0, 122, 204);
            lbPatente.Location = new Point(150, 10);
            lbPatente.Margin = new Padding(4, 0, 4, 0);
            lbPatente.Name = "lbPatente";
            lbPatente.Size = new Size(138, 45);
            lbPatente.TabIndex = 51;
            lbPatente.Text = "ABC123";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label9.ForeColor = Color.White;
            label9.Location = new Point(20, 22);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(115, 28);
            label9.TabIndex = 36;
            label9.Text = "📋 Patente";
            // 
            // txtTipo
            // 
            txtTipo.BackColor = Color.FromArgb(45, 45, 48);
            txtTipo.BorderStyle = BorderStyle.FixedSingle;
            txtTipo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtTipo.ForeColor = Color.White;
            txtTipo.Location = new Point(152, 70);
            txtTipo.Margin = new Padding(4, 3, 4, 3);
            txtTipo.Name = "txtTipo";
            txtTipo.ReadOnly = true;
            txtTipo.Size = new Size(280, 37);
            txtTipo.TabIndex = 52;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label10.ForeColor = Color.White;
            label10.Location = new Point(20, 79);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(124, 28);
            label10.TabIndex = 53;
            label10.Text = "🚗 Vehículo";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label11.ForeColor = Color.White;
            label11.Location = new Point(20, 132);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(174, 28);
            label11.TabIndex = 54;
            label11.Text = "📊 Cuota A Pagar";
            // 
            // panelPago
            // 
            panelPago.Controls.Add(checkBox1);
            panelPago.Controls.Add(cbmMetodo);
            panelPago.Controls.Add(label1);
            panelPago.Dock = DockStyle.Bottom;
            panelPago.Location = new Point(20, 492);
            panelPago.Name = "panelPago";
            panelPago.Padding = new Padding(0, 20, 0, 0);
            panelPago.Size = new Size(1019, 110);
            panelPago.TabIndex = 54;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            checkBox1.ForeColor = Color.White;
            checkBox1.Location = new Point(500, 50);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(272, 32);
            checkBox1.TabIndex = 54;
            checkBox1.Text = "🖨️ Imprimir Comprobante";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // cbmMetodo
            // 
            cbmMetodo.BackColor = Color.FromArgb(45, 45, 48);
            cbmMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmMetodo.FlatStyle = FlatStyle.Flat;
            cbmMetodo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cbmMetodo.ForeColor = Color.White;
            cbmMetodo.FormattingEnabled = true;
            cbmMetodo.Location = new Point(20, 45);
            cbmMetodo.Margin = new Padding(4, 3, 4, 3);
            cbmMetodo.Name = "cbmMetodo";
            cbmMetodo.Size = new Size(450, 38);
            cbmMetodo.TabIndex = 48;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 10);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(198, 28);
            label1.TabIndex = 49;
            label1.Text = "💳 Método de Pago";
            // 
            // btnPago
            // 
            btnPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPago.BackColor = Color.FromArgb(40, 167, 69);
            btnPago.FlatAppearance.BorderSize = 0;
            btnPago.FlatStyle = FlatStyle.Flat;
            btnPago.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnPago.ForeColor = Color.White;
            btnPago.Location = new Point(20, 738);
            btnPago.Margin = new Padding(4, 3, 4, 3);
            btnPago.Name = "btnPago";
            btnPago.Size = new Size(180, 50);
            btnPago.TabIndex = 9;
            btnPago.Text = "✓ Confirmar Pago";
            btnPago.UseVisualStyleBackColor = false;
            btnPago.Click += btnPago_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(593, 168);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 35;
            // 
            // TimerHora
            // 
            TimerHora.Enabled = true;
            // 
            // txtTotServ
            // 
            txtTotServ.BackColor = Color.FromArgb(45, 45, 48);
            txtTotServ.BorderStyle = BorderStyle.FixedSingle;
            txtTotServ.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtTotServ.ForeColor = Color.White;
            txtTotServ.Location = new Point(300, 273);
            txtTotServ.Margin = new Padding(4, 3, 4, 3);
            txtTotServ.Name = "txtTotServ";
            txtTotServ.ReadOnly = true;
            txtTotServ.Size = new Size(240, 39);
            txtTotServ.TabIndex = 49;
            txtTotServ.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(20, 278);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(206, 28);
            label5.TabIndex = 50;
            label5.Text = "💵 Subtotal servicios";
            // 
            // FormPagoPlanes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1099, 808);
            ControlBox = false;
            Controls.Add(panel1);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormPagoPlanes";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            panel1.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            groupBox1.ResumeLayout(false);
            panelDerecha.ResumeLayout(false);
            panelDerecha.PerformLayout();
            groupBoxServicios.ResumeLayout(false);
            panelIzquierda.ResumeLayout(false);
            panelIzquierda.PerformLayout();
            panelPago.ResumeLayout(false);
            panelPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ticketBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnSalir;
        private GroupBox groupBox1;
        private Button btnPago;
        private Label label2;
        private BindingSource ticketBindingSource;
        private Label label9;
        private System.Windows.Forms.Timer TimerHora;
        private Label label7;
        private TextBox TxtPrecioFinal;
        private Label label6;
        private TextBox TxtPrecio;
        private Label label8;
        private TextBox txtdesc;
        private Label label1;
        private ComboBox cbmMetodo;
        private Label lbPatente;
        private Label label10;
        private TextBox txtTipo;
        private CheckBox checkBox1;
        private Panel panelHeader;
        private Label lblTitulo;
        private Panel panelIzquierda;
        private Panel panelDerecha;
        private Panel panelPago;
        private GroupBox groupBoxServicios;
        private FlowLayoutPanel flowLayoutServicios;
        private Label label11;
        private TextBox TxtCuotaNro;
        private Label label3;
        private TextBox TxtFechaVencimiento;
        private Label label4;
        private CheckBox chCobroDeServicios;
        private Label label5;
        private TextBox txtTotServ;
    }
}