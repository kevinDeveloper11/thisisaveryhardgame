using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;
using Microsoft.VisualBasic;
using System.Xml.Linq;

namespace win96
{
    public partial class Form1 : Form
    {
        private int pts = 0;
        private bool colisionProcesada = false;
        private int tiempoRestante = 10;
        private string nombreJugador = "Jugador";
        private PrivateFontCollection minecraftFont = new PrivateFontCollection();
        private bool juegoPausado = false;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; // ¡Esto es clave
            timerJuego.Tick += timerJuego_Tick;
         //   btnPausa.Click += btnPausa_Click;
            //this.ActiveControl = null; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Pedir nombre al iniciar
            nombreJugador = PromptNombre();
            lblNombre.Text = nombreJugador;
            

            // Cargar fuente Minecraft (asegúrate de tener Minecraft.ttf en la carpeta del proyecto)
            try
            {
                minecraftFont.AddFontFile("minecraft.ttf");
                lblNombre.Font = new Font(minecraftFont.Families[0], 12, FontStyle.Regular);
            }
            catch
            {
                // Si no se encuentra la fuente, usa la predeterminada
                lblNombre.Font = new Font("Minecraft", 8, FontStyle.Bold);
            }

            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;

            GenerarPtAleatorio();
            IniciarJuego();
            int nombreX = pl.Location.X + (pl.Width / 2) - (lblNombre.Width / 2);
            int nombreY = pl.Location.Y - lblNombre.Height;
            lblNombre.Location = new Point(nombreX, nombreY);
        }
       
        private void IniciarJuego()
        {
            pts = 0;
            tiempoRestante = 10;
            ActualizarPuntaje();
            ActualizarTiempo();
            timerJuego.Start();
        }
        private void ActualizarTiempo()
        {
            lblTiempo.Text = $"Tiempo: {tiempoRestante}";
        }

        private void timerJuego_Tick(object sender, EventArgs e)
        {
            tiempoRestante--;
            ActualizarTiempo();

            if (tiempoRestante <= 0)
            {
                timerJuego.Stop();
                pts = 0;
                ActualizarPuntaje();
                ActualizarTiempo();
                MessageBox.Show("¡Tiempo terminado!", "Perdiste", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reiniciar posición de pl y pt
                pl.Location = new Point(382, 193);
                GenerarPtAleatorio();

                IniciarJuego(); // Reinicia el juego automáticamente
            }
        }


        private void GenerarPtAleatorio()
        {
            Random rnd = new Random();
            int maxX = this.ClientSize.Width - pt.Width;
            int maxY = this.ClientSize.Height - pt.Height;
            int x = rnd.Next(0, maxX);
            int y = rnd.Next(0, maxY);
            pt.Location = new Point(x, y);
        }
        private void ActualizarPuntaje()
        {
            lblPuntaje.Text = $"Puntaje: {pts}";
        }
        private void VerificarColision()
        {
            if (pl.Bounds.IntersectsWith(pt.Bounds) && !colisionProcesada)
            {
                colisionProcesada = true;
                pts++;
                tiempoRestante += 5; // Sumar 5 segundos por cada punto
                ActualizarPuntaje();
                ActualizarTiempo();
                pt.Visible = false;
                Task.Delay(300).ContinueWith(_ =>
                {
                    this.Invoke((Action)(() =>
                    {
                        GenerarPtAleatorio();
                        pt.Visible = true;
                        colisionProcesada = false; // Permitir nueva colisión
                    }));
                });
            }
        }
        // Función para pedir el nombre
        private string PromptNombre()
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "¿Cómo te llamas?", "Nombre de jugador", "Jugador");
            if (string.IsNullOrWhiteSpace(input))
                input = "Jugador";
            return input;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Abrir el form win con Shift + W y pausar el juego
            if (e.Shift && e.KeyCode == Keys.W)
            {
                timerJuego.Stop(); // Pausa el juego
                win winForm = new win();
                winForm.FormClosed += (s, args) => timerJuego.Start(); // Reanuda al cerrar
                winForm.Show();
                return;
            }
                // Asegúrate de que 'pl' es tu Label
            if (e.KeyCode == Keys.Up)
            {
                pl.Location = new Point(pl.Location.X, pl.Location.Y - 5);
            }
            if (e.KeyCode == Keys.Right)
            {
                pl.Location = new Point(pl.Location.X + 5, pl.Location.Y);
            }
            if (e.KeyCode == Keys.Left)
            {
                pl.Location = new Point(pl.Location.X - 5, pl.Location.Y);
            }
            if (e.KeyCode == Keys.Down)
            {
                pl.Location = new Point(pl.Location.X, pl.Location.Y + 5);
            }
            VerificarColision();
            int nombreX = pl.Location.X + (pl.Width / 2) - (lblNombre.Width / 2);
            int nombreY = pl.Location.Y - lblNombre.Height;
            lblNombre.Location = new Point(nombreX, nombreY);
        }
    }
}
