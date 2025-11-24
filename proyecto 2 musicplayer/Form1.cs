using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;   // NECESARIO para Path.GetFileName
using WMPLib;    // NECESARIO para axWindowsMediaPlayer1_PlayStateChange (si no se añade automáticamente)

namespace proyecto_2_musicplayer
{
    public partial class Form1 : Form
    {
        private List<string> archivosMusica = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos de audio|*.mp3;*.wav;*.m4a;*.wma|Todos los archivos|*.*";
            openFileDialog1.Multiselect = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                archivosMusica.Clear();
                lstCanciones.Items.Clear();

                foreach (string archivo in openFileDialog1.FileNames)
                {
                    archivosMusica.Add(archivo);
                    string nombreArchivo = Path.GetFileName(archivo);
                    lstCanciones.Items.Add(nombreArchivo);
                }

                if (lstCanciones.Items.Count > 0)
                {
                    lstCanciones.SelectedIndex = 0;
                }
            }
        }

        private void lstCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indiceSeleccionado = lstCanciones.SelectedIndex;

            if (indiceSeleccionado >= 0 && indiceSeleccionado < archivosMusica.Count)
            {
                string rutaArchivo = archivosMusica[indiceSeleccionado];
                axWindowsMediaPlayer1.URL = rutaArchivo;
            }
        }

        private void axWindowsMediaPlayer1_PlayStateChange(object sender, AxWMPLib.AxWindowsMediaPlayerEvent e)
        {
            // Solo actuar si la canción actual terminó
            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                int indiceActual = lstCanciones.SelectedIndex;

                // Si no es la última canción
                if (indiceActual < lstCanciones.Items.Count - 1)
                {
                    lstCanciones.SelectedIndex = indiceActual + 1;
                }
                else
                {
                    // Se detiene al finalizar la lista
                    axWindowsMediaPlayer1.Ctlcontrols.stop();
                }
            }
        }
    }
}
