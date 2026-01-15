using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Integrador
{
    public partial class MenuF4 : Form
    {
        public MenuF4()
        {
            InitializeComponent();
            RedondearPaneles(panel1, 40);
            RedondearPaneles(panel2, 40);
            RedondearPaneles(panel3, 40);
            CargarMensajes();
            MostrarMensajes();
            RedondearBotones(btnAnciedad, 50);
            RedondearBotones(btnDeprecion, 50);
            RedondearBotones(btnEstres, 50);
            RedondearBotones(btnTDAH, 50);
        }

        public class Testimonio
        {
            // Clase interna para los datos
            public string Mensaje { get; set; }
        }

        List<Testimonio> listaComentarios1 = new List<Testimonio>();
        int indiceActual1 = 0;

        List<Testimonio> listaComentarios2 = new List<Testimonio>();
        int indiceActual2 = 0;

        List<Testimonio> listaComentarios3 = new List<Testimonio>();
        int indiceActual3 = 0;

        private void CargarMensajes()
        {
            // Agregar mensaje de para mostrar
            listaComentarios1.Add(new Testimonio
            {
                Mensaje = "Realiza ejercicios para reducir\nla tensión en tu cuerpo.",
            });

            listaComentarios1.Add(new Testimonio
            {
                Mensaje = "Realiza una caminata acompañada\nde un amigo o mascota.",
            });

            listaComentarios1.Add(new Testimonio
            {
                Mensaje = "Hoy es un nuevo día con\nmuchas actividades por hacer.",
            });

            listaComentarios2.Add(new Testimonio
            {
                Mensaje = "Habla con 3 amigos sobre\nalgún tema de tu agrado.",
            });

            listaComentarios2.Add(new Testimonio
            {
                Mensaje = "Planea un viaje a algún lugar\ncercano de donde vives.",
            });

            listaComentarios2.Add(new Testimonio
            {
                Mensaje = "Piensa en 5 cosas buenas que\nte pasaran en el día de hoy.",
            });

            listaComentarios3.Add(new Testimonio
            {
                Mensaje = "Busca una actividad como pintar\no escuchar música para relajarte.",
            });

            listaComentarios3.Add(new Testimonio
            {
                Mensaje = "Proponte una meta semanal y\ncumple la meta. ej.(Aprender a\npreparar algún tipo de comida).",
            });

            listaComentarios3.Add(new Testimonio
            {
                Mensaje = "Haz cumplidos personales para\nti por las mañanas y por las noches.",
            });

        }

        private void MostrarMensajes()
        {
            // Refrescar o actualiza los mensajes
            if (listaComentarios1.Count > 0)
            {
                Testimonio t = listaComentarios1[indiceActual1];
                lblConsejo1.Text = t.Mensaje;
            }

            if (listaComentarios2.Count > 0)
            {
                Testimonio t = listaComentarios2[indiceActual2];
                lblConsejo2.Text = t.Mensaje;
            }

            if (listaComentarios3.Count > 0)
            {
                Testimonio t = listaComentarios3[indiceActual3];
                lblConsejo3.Text = t.Mensaje;
            }
        }

        private void RedondearPaneles(Panel panel, int radio)
        {
            // Metodo para redondear paneles
            System.Drawing.Drawing2D.GraphicsPath pasos = new System.Drawing.Drawing2D.GraphicsPath();
            pasos.AddArc(0, 0, radio, radio, 180, 90);
            pasos.AddArc(panel.Width - radio, 0, radio, radio, 270, 90);
            pasos.AddArc(panel.Width - radio, panel.Height - radio, radio, radio, 0, 90);
            pasos.AddArc(0, panel.Height - radio, radio, radio, 90, 90);
            pasos.CloseFigure();
            panel.Region = new Region(pasos);
        }

        private void RedondearBotones(Button btn, int radio)
        {
            // Metodo para redondear botones
            System.Drawing.Drawing2D.GraphicsPath pasos = new System.Drawing.Drawing2D.GraphicsPath();
            pasos.AddArc(0, 0, radio, radio, 180, 90);
            pasos.AddArc(btn.Width - radio, 0, radio, radio, 270, 90);
            pasos.AddArc(btn.Width - radio, btn.Height - radio, radio, radio, 0, 90);
            pasos.AddArc(0, btn.Height - radio, radio, radio, 90, 90);
            pasos.CloseFigure();
            btn.Region = new Region(pasos);
        }

        private void btmcerrar_Click(object sender, EventArgs e)
        {
            // Cierra la aplicación
            Application.Exit();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            // Muestra el siguiente mensaje
            indiceActual1++;
            if (indiceActual1 >= listaComentarios1.Count) indiceActual1 = 0;
            MostrarMensajes();

            indiceActual2++;
            if (indiceActual2 >= listaComentarios2.Count) indiceActual2 = 0;
            MostrarMensajes();

            indiceActual3++;
            if (indiceActual3 >= listaComentarios3.Count) indiceActual3 = 0;
            MostrarMensajes();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            // Muestra el mensaje anterior
            indiceActual1--;
            if (indiceActual1 < 0) indiceActual1 = listaComentarios1.Count - 1;
            MostrarMensajes();

            indiceActual2--;
            if (indiceActual2 < 0) indiceActual2 = listaComentarios2.Count - 1;
            MostrarMensajes();

            indiceActual3--;
            if (indiceActual3 < 0) indiceActual3 = listaComentarios3.Count - 1;
            MostrarMensajes();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Regresa al menú principal
            Menu_principal menuPrincipal = new Menu_principal();
            menuPrincipal.Show();
            this.Close();
        }

        private void MenuF4_Load(object sender, EventArgs e)
        {

        }

        private void lblConsejo1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
