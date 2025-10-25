using Analisis_VistaCliente;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Analisis_VistaCliente
{
    public partial class Form1 : Form
    {
        private TextBox txtPlaca;
        private Button btnBuscar;
        private Panel panelLogo;
        private Panel panelDatos;
        private Label lblEstadoLuz;
        Vehiculo vehiculo;
        DAO DAO = new DAO();

        public Form1()
        {
            InitializeComponent();
 
        }

        private void InitializeComponent()
        {
            this.Text = "Consulta de Vehículos - Taller Mecánico";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.Font = new Font("Segoe UI", 9F);

            // Panel superior - Búsqueda
            Panel panelBusqueda = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(820, 60),
                BackColor = Color.White
            };

            Label lblTitulo = new Label
            {
                Text = "Ingrese la placa del vehículo:",
                Location = new Point(15, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtPlaca = new TextBox
            {
                Location = new Point(15, 32),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11F),
                CharacterCasing = CharacterCasing.Upper
            };
            txtPlaca.KeyPress += TxtPlaca_KeyPress;

            btnBuscar = new Button
            {
                Text = "Buscar",
                Location = new Point(230, 30),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += BtnBuscar_Click;

            panelBusqueda.Controls.AddRange(new Control[] { lblTitulo, txtPlaca, btnBuscar });

            // Panel de resultados (inicialmente oculto)
            panelDatos = new Panel
            {
                Location = new Point(30, 100),
                Size = new Size(820, 550),
                BackColor = Color.White,
                Visible = false,
                AutoScroll = true
            };

            this.Controls.Add(panelBusqueda);
            this.Controls.Add(panelDatos);
        }

        private void TxtPlaca_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnBuscar_Click(sender, e);
                e.Handled = true;
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string placaBusqueda = txtPlaca.Text.Replace(" ", "").Replace("-", "").ToUpper();
           
            vehiculo = DAO.BuscarVehiculo(placaBusqueda);
            if (vehiculo != null)
            {
                MostrarVehiculo(vehiculo);
            }
            else
            {
                panelDatos.Visible = false;
                MessageBox.Show($"No se encontró ningún vehículo con la placa \"{txtPlaca.Text}\"",
                    "Vehículo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void MostrarVehiculo(Vehiculo vehiculo)
        {
            panelDatos.Controls.Clear();
            panelDatos.Visible = true;

            int y = 10;

            // Panel Header con logo y datos principales
            Panel panelHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(800, 160),
                BackColor = Color.FromArgb(37, 99, 235)
            };

            // Logo del carro
            panelLogo = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(120, 120),
                BackColor = Color.White
            };
            panelLogo.Paint += PanelLogo_Paint;

            // Placa y estado
            Label lblPlaca = new Label
            {
                Text = vehiculo.Placa,
                Location = new Point(160, 20),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White
            };

            // Luz de estado
            lblEstadoLuz = new Label
            {
                Location = new Point(370, 28),
                Size = new Size(24, 24),
                BackColor = GetColorEstado(vehiculo.Estado),
                Text = ""
            };

            Label lblEstadoTexto = new Label
            {
                Text = FormatearEstado(vehiculo.Estado),
                Location = new Point(400, 25),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White
            };

            // Datos del vehículo
            int xDatos = 160;
            int yDatos = 70;
            Label lblMarcaTitulo = CrearLabel("Marca", xDatos, yDatos, 150, 18,
                Color.FromArgb(200, 220, 255), FontStyle.Regular, 9F);
            Label lblMarca = CrearLabel(vehiculo.Marca, xDatos, yDatos + 20, 150, 25,
                Color.White, FontStyle.Bold, 12F);

            Label lblModeloTitulo = CrearLabel("Modelo", xDatos + 170, yDatos, 150, 18,
                Color.FromArgb(200, 220, 255), FontStyle.Regular, 9F);
            Label lblModelo = CrearLabel(vehiculo.Modelo, xDatos + 170, yDatos + 20, 150, 25,
                Color.White, FontStyle.Bold, 12F);

            Label lblAñoTitulo = CrearLabel("Año", xDatos + 340, yDatos, 100, 18,
                Color.FromArgb(200, 220, 255), FontStyle.Regular, 9F);
            Label lblAño = CrearLabel(vehiculo.Año.Year.ToString(), xDatos + 340, yDatos + 20, 100, 25,
                Color.White, FontStyle.Bold, 12F);

            panelHeader.Controls.AddRange(new Control[] {
                panelLogo, lblPlaca, lblEstadoLuz, lblEstadoTexto,
                lblMarcaTitulo, lblMarca, lblModeloTitulo, lblModelo, lblAñoTitulo, lblAño
            });

            panelDatos.Controls.Add(panelHeader);
            y += 180;

            // Fechas del vehículo
            Panel panelFechas = CrearPanelSeccion("FECHAS DEL VEHÍCULO", y, Color.FromArgb(249, 250, 251));

            CrearCampoInfo(panelFechas, "Ingreso al Taller",
                vehiculo.Vehiculo_Ingreso.ToString("dd/MM/yyyy"), 20, 40);
            CrearCampoInfo(panelFechas, "Salida del Taller",
                vehiculo.Vehiculo_Salida?.ToString("dd/MM/yyyy") ?? "Pendiente", 420, 40);

            panelDatos.Controls.Add(panelFechas);
            y += 120;

            // Información del servicio
            Panel panelServicio = CrearPanelSeccion("INFORMACIÓN DEL SERVICIO", y, Color.FromArgb(239, 246, 255));

            CrearCampoInfo(panelServicio, "Tipo de Servicio", vehiculo.Servicio, 20, 40);
            CrearCampoInfo(panelServicio, "Inicio",
                vehiculo.Servicio_Inicio.ToString("dd/MM/yyyy"), 290, 40);
            CrearCampoInfo(panelServicio, "Finalización",
                vehiculo.Servicio_Fin?.ToString("dd/MM/yyyy") ?? "Pendiente", 550, 40);

            panelDatos.Controls.Add(panelServicio);
            y += 120;

            // Información del repuesto
            Panel panelRepuesto = CrearPanelSeccion("REPUESTO UTILIZADO", y, Color.FromArgb(240, 253, 244));

            CrearCampoInfo(panelRepuesto, "Nombre", vehiculo.Repuesto, 20, 40);
            CrearCampoInfo(panelRepuesto, "Tipo", vehiculo.RepuestoTipo, 290, 40);
            CrearCampoInfo(panelRepuesto, "Precio",
                $"Q {vehiculo.Repuesto_Precio:N2}", 550, 40);

            panelDatos.Controls.Add(panelRepuesto);
        }

        private Panel CrearPanelSeccion(string titulo, int y, Color backgroundColor)
        {
            Panel panel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(760, 100),
                BackColor = backgroundColor
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Location = new Point(15, 10),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

            panel.Controls.Add(lblTitulo);
            return panel;
        }

        private void CrearCampoInfo(Panel panel, string titulo, string valor, int x, int y)
        {
            Label lblTitulo = new Label
            {
                Text = titulo,
                Location = new Point(x, y),
                Size = new Size(240, 18),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(107, 114, 128)
            };

            Label lblValor = new Label
            {
                Text = valor,
                Location = new Point(x, y + 20),
                Size = new Size(240, 25),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55)
            };

            panel.Controls.AddRange(new Control[] { lblTitulo, lblValor });
        }

        private Label CrearLabel(string texto, int x, int y, int width, int height,
            Color color, FontStyle style, float fontSize)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", fontSize, style),
                ForeColor = color
            };
        }

        private void PanelLogo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Dibujar carro simple
            Pen pen = new Pen(Color.FromArgb(37, 99, 235), 3);

            // Cuerpo del carro
            Rectangle body = new Rectangle(20, 40, 80, 35);
            g.DrawRectangle(pen, body);

            // Techo
            Point[] roof = new Point[] {
                new Point(35, 40),
                new Point(45, 25),
                new Point(75, 25),
                new Point(85, 40)
            };
            g.DrawPolygon(pen, roof);

            // Ruedas
            g.FillEllipse(new SolidBrush(Color.FromArgb(37, 99, 235)), 25, 70, 20, 20);
            g.FillEllipse(new SolidBrush(Color.FromArgb(37, 99, 235)), 75, 70, 20, 20);

            pen.Dispose();
        }

        private Color GetColorEstado(string estado)
        {
            switch (estado)
            {
                case "Finalizado":
                    return Color.FromArgb(34, 197, 94); // Verde
                case "EnCurso":
                case "Pendiente":
                    return Color.FromArgb(250, 204, 21); // Amarillo
                case "Cancelado":
                    return Color.FromArgb(239, 68, 68); // Rojo
                default:
                    return Color.Gray;
            }
        }

        private string FormatearEstado(string estado)
        {
            return estado == "EnCurso" ? "En Curso" : estado;
        }
    }
}