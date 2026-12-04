using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Paneles_de_agrupamiento_y_controles
{
    public partial class Form1 : Form
    {
        
        // precios, porcentajes y límites de edad
        
        private const double PRECIO_BASICO = 1200;
        private const double PRECIO_ESTANDAR = 1800;
        private const double PRECIO_PREMIUM = 2500;
        private const double PRECIO_ENTRENADOR = 1000;
        private const double PRECIO_CASILLERO = 300;
        private const double PRECIO_SPINNING = 500;
        private const double DESCUENTO_EFECTIVO = 0.05;   // 5 % de descuento
        private const double RECARGO_TARJETA = 0.03;      // 3 % de recargo
        private const int EDAD_MIN = 14;
        private const int EDAD_MAX = 80;
        private const int EDAD_INICIAL = 18;
        private const string MONEDA = "RD$ ";

        
        private Color colorOscuro = ColorTranslator.FromHtml("#831843");
        private Color colorPrincipal = ColorTranslator.FromHtml("#DB2777");
        private Color colorClaro = ColorTranslator.FromHtml("#FCE7F3");
        private Color colorBoton = ColorTranslator.FromHtml("#FBCFE8");
        private Color colorBarra = ColorTranslator.FromHtml("#F5DCE8");
        private Color colorFondo = ColorTranslator.FromHtml("#FDF2F8");
        private Color colorTexto = ColorTranslator.FromHtml("#333333");

        
        private Font fuenteNormal = new Font("Segoe UI", 9.5F);
        private Font fuenteGrupo = new Font("Segoe UI", 10F, FontStyle.Bold);

        
        private Panel pnlEncabezado = new Panel();
        private GroupBox grpCliente = new GroupBox();
        private GroupBox grpPlan = new GroupBox();
        private GroupBox grpServicios = new GroupBox();
        private GroupBox grpPago = new GroupBox();
        private Panel pnlResumen = new Panel();
        private Panel pnlBotones = new Panel();

        private TextBox txtNombre = new TextBox();
        private TextBox txtTelefono = new TextBox();
        private NumericUpDown nudEdad = new NumericUpDown();

        private RadioButton rbBasico;
        private RadioButton rbEstandar;
        private RadioButton rbPremium;

        private CheckBox chkEntrenador;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;

        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private RadioButton rbTransferencia;

        private Label lblSubtotal = new Label();
        private Label lblDescuento = new Label();
        private Label lblRecargo = new Label();
        private Label lblTotal = new Label();

        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        
        public Form1()
        {
            InitializeComponent();   // lo trae el Designer (vacío)
            ConstruirInterfaz();     // crea toda la interfaz por código
            LimpiarFormulario();     // deja el formulario en su estado inicial
        }

        
        private Label CrearLabel(string texto, int x, int y, int ancho, int alto)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(ancho, alto);
            lbl.Font = fuenteNormal;
            lbl.ForeColor = colorTexto;
            return lbl;
        }

        private GroupBox ConfigurarGrupo(GroupBox grp, string nombre, string titulo, int x, int y, int ancho, int alto)
        {
            grp.Name = nombre;
            grp.Text = titulo;
            grp.Location = new Point(x, y);
            grp.Size = new Size(ancho, alto);
            grp.Font = fuenteGrupo;
            grp.ForeColor = colorOscuro;
            return grp;
        }

        private RadioButton CrearRadio(string nombre, string texto, int y)
        {
            RadioButton rb = new RadioButton();
            rb.Name = nombre;
            rb.Text = texto;
            rb.Location = new Point(15, y);
            rb.Size = new Size(175, 24);
            rb.Font = fuenteNormal;
            rb.ForeColor = colorTexto;
            return rb;
        }

        private CheckBox CrearCheck(string nombre, string texto, int y)
        {
            CheckBox chk = new CheckBox();
            chk.Name = nombre;
            chk.Text = texto;
            chk.Location = new Point(15, y);
            chk.Size = new Size(175, 24);
            chk.Font = fuenteNormal;
            chk.ForeColor = colorTexto;
            return chk;
        }

        private Button CrearBoton(string nombre, string texto, int x)
        {
            Button btn = new Button();
            btn.Name = nombre;
            btn.Text = texto;
            btn.Location = new Point(x, 13);
            btn.Size = new Size(150, 34);
            btn.Font = fuenteNormal;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = colorPrincipal;
            btn.BackColor = colorBoton;
            btn.ForeColor = colorOscuro;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        
        private void ConstruirInterfaz()
        {
            // Formulario
            this.Text = "FitZona - Inscripción";
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(660, 556);
            this.BackColor = colorFondo;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

             
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Size = new Size(636, 70);

            Label lblTitulo = new Label();
            lblTitulo.Text = "GIMNASIO FITZONA";
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Location = new Point(0, 6);
            lblTitulo.Size = new Size(636, 36);

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitulo.Location = new Point(0, 42);
            lblSubtitulo.Size = new Size(636, 22);

            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Paint += pnlEncabezado_Paint;   

            //  grpCliente 
            ConfigurarGrupo(grpCliente, "grpCliente", "Datos del cliente", 12, 92, 636, 100);

            txtNombre.Name = "txtNombre";
            txtNombre.Font = fuenteNormal;
            txtNombre.ForeColor = colorTexto;
            txtNombre.Location = new Point(140, 27);
            txtNombre.Size = new Size(470, 25);

            txtTelefono.Name = "txtTelefono";
            txtTelefono.Font = fuenteNormal;
            txtTelefono.ForeColor = colorTexto;
            txtTelefono.Location = new Point(140, 60);
            txtTelefono.Size = new Size(190, 25);

            nudEdad.Name = "nudEdad";
            nudEdad.Font = fuenteNormal;
            nudEdad.ForeColor = colorTexto;
            nudEdad.Location = new Point(440, 60);
            nudEdad.Size = new Size(80, 25);
            nudEdad.Minimum = EDAD_MIN;     // edad mínima 14
            nudEdad.Maximum = EDAD_MAX;     // edad máxima 80

            grpCliente.Controls.Add(CrearLabel("Nombre completo:", 15, 30, 122, 20));
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(CrearLabel("Teléfono:", 15, 63, 80, 20));
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(CrearLabel("Edad:", 385, 63, 50, 20));
            grpCliente.Controls.Add(nudEdad);

            // solo radios de plan
            ConfigurarGrupo(grpPlan, "grpPlan", "Plan", 12, 202, 204, 130);
            rbBasico = CrearRadio("rbBasico", "Básico", 30);
            rbEstandar = CrearRadio("rbEstandar", "Estándar", 60);
            rbPremium = CrearRadio("rbPremium", "Premium", 90);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbPremium);

            //  grpServicios 
            ConfigurarGrupo(grpServicios, "grpServicios", "Servicios", 228, 202, 204, 130);
            chkEntrenador = CrearCheck("chkEntrenador", "Entrenador personal", 30);
            chkCasillero = CrearCheck("chkCasillero", "Casillero", 60);
            chkSpinning = CrearCheck("chkSpinning", "Clases de spinning", 90);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkSpinning);

            //  grpPago solo radios de forma de pago
            ConfigurarGrupo(grpPago, "grpPago", "Forma de pago", 444, 202, 204, 130);
            rbEfectivo = CrearRadio("rbEfectivo", "Efectivo", 30);
            rbTarjeta = CrearRadio("rbTarjeta", "Tarjeta", 60);
            rbTransferencia = CrearRadio("rbTransferencia", "Transferencia", 90);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbTransferencia);

            //  pnlResumen 
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Location = new Point(12, 342);
            pnlResumen.Size = new Size(636, 130);
            pnlResumen.BackColor = colorClaro;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;

            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Font = new Font("Segoe UI", 10F);
            lblSubtotal.ForeColor = colorTexto;
            lblSubtotal.Location = new Point(130, 14);
            lblSubtotal.Size = new Size(250, 22);

            lblDescuento.Name = "lblDescuento";
            lblDescuento.Font = new Font("Segoe UI", 10F);
            lblDescuento.ForeColor = colorTexto;
            lblDescuento.Location = new Point(130, 39);
            lblDescuento.Size = new Size(250, 22);

            lblRecargo.Name = "lblRecargo";
            lblRecargo.Font = new Font("Segoe UI", 10F);
            lblRecargo.ForeColor = colorTexto;
            lblRecargo.Location = new Point(130, 64);
            lblRecargo.Size = new Size(250, 22);

            lblTotal.Name = "lblTotal";
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = colorOscuro;
            lblTotal.Location = new Point(18, 92);
            lblTotal.Size = new Size(600, 30);

            Label lblTxtSubtotal = CrearLabel("Subtotal:", 20, 14, 100, 22);
            Label lblTxtDescuento = CrearLabel("Descuento:", 20, 39, 100, 22);
            Label lblTxtRecargo = CrearLabel("Recargo:", 20, 64, 100, 22);
            lblTxtSubtotal.BackColor = Color.Transparent;
            lblTxtDescuento.BackColor = Color.Transparent;
            lblTxtRecargo.BackColor = Color.Transparent;

            pnlResumen.Controls.Add(lblTxtSubtotal);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTxtDescuento);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblTxtRecargo);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);

            //  pnlBotones 
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Location = new Point(12, 482);
            pnlBotones.Size = new Size(636, 60);
            pnlBotones.BackColor = colorBarra;

            btnCalcular = CrearBoton("btnCalcular", "Calcular", 55);
            btnLimpiar = CrearBoton("btnLimpiar", "Limpiar", 243);
            btnSalir = CrearBoton("btnSalir", "Salir", 431);

            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);

            
            this.Controls.Add(pnlEncabezado);
            this.Controls.Add(grpCliente);
            this.Controls.Add(grpPlan);
            this.Controls.Add(grpServicios);
            this.Controls.Add(grpPago);
            this.Controls.Add(pnlResumen);
            this.Controls.Add(pnlBotones);

            // Conectar los eventos 
            rbBasico.CheckedChanged += rbPlan_CheckedChanged;
            rbEstandar.CheckedChanged += rbPlan_CheckedChanged;
            rbPremium.CheckedChanged += rbPlan_CheckedChanged;
            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        
        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush pincel = new LinearGradientBrush(
                pnlEncabezado.ClientRectangle, colorOscuro, colorPrincipal, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(pincel, pnlEncabezado.ClientRectangle);
            }
        }

        
        //  grpServicios en cuanto se elige un plan
        
        private void rbPlan_CheckedChanged(object sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        
        // MÉTODO: devuelve el formulario a su estado inicial
        
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = EDAD_INICIAL;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;   // deshabilitado hasta elegir un plan
            pnlResumen.Visible = false;     // oculto hasta hacer un cálculo válido

            txtNombre.Focus();
        }

        
        // valida los datos, calcula subtotal, descuento, recargo y total
        
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validación nombre y teléfono no vacíos 
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el nombre del cliente.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el teléfono del cliente.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            //  plan seleccionado 
            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Debe seleccionar un plan.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //   forma de pago seleccionada 
            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Subtotal = plan + servicios adicionales 
            double subtotal = 0;

            if (rbBasico.Checked)
            {
                subtotal = PRECIO_BASICO;
            }
            else if (rbEstandar.Checked)
            {
                subtotal = PRECIO_ESTANDAR;
            }
            else
            {
                subtotal = PRECIO_PREMIUM;
            }

            if (chkEntrenador.Checked)
            {
                subtotal += PRECIO_ENTRENADOR;
            }
            if (chkCasillero.Checked)
            {
                subtotal += PRECIO_CASILLERO;
            }
            if (chkSpinning.Checked)
            {
                subtotal += PRECIO_SPINNING;
            }

            // Descuento o recargo según la forma de pago 
            double descuento = 0;
            double recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * DESCUENTO_EFECTIVO;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * RECARGO_TARJETA;
            }
            // Transferencia  sin cambio

            
            double total = subtotal - descuento + recargo;

            // Mostrar resultados con dos decimales 
            lblSubtotal.Text = MONEDA + subtotal.ToString("N2");
            lblDescuento.Text = MONEDA + descuento.ToString("N2");
            lblRecargo.Text = MONEDA + recargo.ToString("N2");
            lblTotal.Text = "TOTAL A PAGAR: " + MONEDA + total.ToString("N2");

            pnlResumen.Visible = true;   // se muestra solo tras un cálculo válido
        }

        
        // borra los datos y deja el formulario como al iniciar
        
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        
        // pide confirmación antes de cerrar la aplicación
        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?",
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}