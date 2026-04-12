using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




/*
#############################################################################
#                                                                           #
#   WallANSI v0.01                                                          #
#   (CC) 2026 by Pablo Gener                                                #
#                                                                           #
#   Esta herramienta permite colocar una secuencia de caracteres ASCII      #
#   repetidos en toda la pantalla, con un formato de 80x25                  #
#                                                                           #
#   La idea es que el 'grafico' generado con esta app vaya de fondo         #
#   junto con texto y graficos ASCII con fANSIn                             #
#                                                                           #
#   sitio: polmalvinas.neocities.org                                        #
#   mastodon:@pol_malvinas                                                  #
#   mail: pablogener@hotmail.com                                            #
#                                                                           #
#   Este programa es software libre, puedes redistribuirlo y/o modificarlo  #
#   bajo los términos de Creative Commons Attribution-ShareAlike 4.0        #
#   International License.                                                  #
#                                                                           #
#############################################################################
 
 */

namespace WallANSI
{
    public partial class frmMain : Form
    {

        string strBuffer;
        
        public frmMain()
        {
            InitializeComponent();

            rtfFondo.Font = new Font("Lucida Console", 10, FontStyle.Regular, GraphicsUnit.Point);
            rtfBoveda.Font = new Font("Lucida Console", 10, FontStyle.Regular, GraphicsUnit.Point);

            rtfBoveda.LoadFile("boveda.rtf");

        }

        private void cmdHacer_Click(object sender, EventArgs e)
        {

            gbColores.Visible = false;
            hacerRender();

        }

        private void rtfFondo_MouseUp(object sender, MouseEventArgs e)
        {
            if (rtfFondo.SelectionLength == 0) { return; }

            txtSecuencia.Text += rtfFondo.SelectedText;
        }
        
        private void cmdPegar_Click(object sender, EventArgs e)
        {
            txtSecuencia.SelectAll();
            txtSecuencia.Copy();

            rtfBoveda.Select(rtfBoveda.TextLength, 0);
            rtfBoveda.Paste();

            rtfBoveda.Select(0, 0);

        }
        
        private void cmdGuardarBoveda_Click(object sender, EventArgs e)
        {
            rtfBoveda.SaveFile("boveda.rtf");
        }
        
        private void cmdCerrarBoveda_Click(object sender, EventArgs e)
        {
            rtfBoveda.SaveFile("boveda.rtf");
            gbBoveda.Visible = false;
        }
        



        //////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////   METODOS PROPIOS   /////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////
        
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1) {
                seleccionarASCII();
                return true;
            }
            else if (keyData == Keys.F2) {
                /// C O L O R  P I C K E R  P A N E L
                gbColores.Visible = !gbColores.Visible;
                return true;
            }
            else if (keyData == Keys.F3) {
                /// M O S T R A R   B O V E D A
                gbBoveda.Visible = !gbBoveda.Visible;
            }
            else if (keyData == Keys.F5) {
                gbColores.Visible = false;
                hacerRender();
            }

                return base.ProcessCmdKey(ref msg, keyData);
        }


        private void seleccionarASCII() { 
            strBuffer = rtfFondo.Text;

            int col = 1;
            rtfFondo.Text = "";
            for (int i = 32; i < 256; i++) {
                if (i > 175 && i < 220) {
                    rtfFondo.Text += i.ToString() + ": " + cambiarASCII(i);
                }
                else {
                    rtfFondo.Text += i.ToString() + ": " + (char)i;
                }
                if (i < 100) {
                    rtfFondo.Text += "  |  ";
                }
                else { 
                    rtfFondo.Text += " | ";
                }
                
                col++;
                if (col>10) { 
                    rtfFondo.Text += Environment.NewLine;
                    col = 1; 
                }
            }

        }

        private void hacerRender() {

            if (txtSecuencia.Text.Length == 0) { return; }

            rtfFondo.Text = "";
            int s = 0;
            int l = 0;
            for (int i = 1; i < 24; i++)
            {
                System.Threading.Thread.Sleep(200);
                for (int j = 1; j < 81; j++)
                {
                    txtSecuencia.SelectionStart = s;
                    txtSecuencia.SelectionLength = 1;
                    Color aColor = txtSecuencia.SelectionColor;
                    
                    rtfFondo.AppendText(txtSecuencia.Text[s].ToString());
                    rtfFondo.Select(rtfFondo.Text.Length - 1, 1);
                    rtfFondo.SelectionColor = aColor;
                    
                    s++;
                    if (s == txtSecuencia.Text.Length)
                    {
                        s = 0;
                    }


                }

                for (int k = 0; k <= nmrEspaciado.Value; k++)
                {
                    rtfFondo.AppendText(Environment.NewLine);
                    l++;
                }
                if (l > 24)
                {
                    break;
                }
                s = 0;


            }
        }

        private void cambiarColorCaracter(object sender, EventArgs e) {
            if (txtSecuencia.SelectionLength == 0) { return; }

            txtSecuencia.SelectionColor = ((Button)sender).BackColor;

        }

        private char cambiarASCII(int c) {
            
            switch (c) {
                case 176: return '░';
                case 177: return '▒';
                case 178: return '▓';
                case 179: return '│';
                case 180: return '┤';
                case 181: return '╡';
                case 182: return '╢';
                case 183: return '╖';
                case 184: return '╕';
                case 185: return '╣';
                case 186: return '║';
                case 187: return '╗';
                case 188: return '╝';
                case 189: return '╜';
                case 190: return '╛';
                case 191: return '┐';
                case 192: return '└';
                case 193: return '┴';
                case 194: return '┬';
                case 195: return '├';
                case 196: return '─';
                case 197: return '┼';
                case 198: return '╞';
                case 199: return '╟';
                case 200: return '╚';
                case 201: return '╔';
                case 202: return '╩';
                case 203: return '╦';
                case 204: return '╠';
                case 205: return '═';
                case 206: return '╬';
                case 207: return '╧';
                case 208: return '╨';
                case 209: return '╤';
                case 210: return '╥';
                case 211: return '╙';
                case 212: return '╘';
                case 213: return '╒';
                case 214: return '╓';
                case 215: return '╫';
                case 216: return '╪';
                case 219: return '█';
                default: return (char)c;
            }
        }

        private void frmMain_DragEnter(object sender, DragEventArgs e)
        {
            if(e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;

        }

        private void frmMain_DragDrop(object sender, DragEventArgs e)
        {
            

            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (archivos.Length == 0) return;

            string rutaArchivo = archivos[0];

            try {
                string[] lineas = System.IO.File.ReadAllLines(rutaArchivo, Encoding.Default);

                foreach (string linea in lineas) {
                    hacerUnaLinea(linea);

                }
                
                


            }
            catch (Exception ex) {
                MessageBox.Show("Error al cargar el archivo: " + ex.Message);
            }

        }


        private void hacerUnaLinea(string lineaTXT) {
            /// AGREGAR LOGICA PARA CONTROLAR CUANTAS LINEAS YA SE AGREGARON
            /// E INSERTAR MAS CARACTERES EN LA LINEA SIGUIENTE AL LLEGAR A 80 COLUMNAS
            /// 

            string lineaTXTa = lineaTXT.Length >= 50
            ? lineaTXT.Substring(0, 50)
            : lineaTXT.PadRight(50, ' ');

            int s = 15;

            
            foreach (char c in lineaTXTa) {
                rtfFondo.Select(s, 1);
                rtfFondo.SelectedText = c.ToString();

                rtfFondo.Select(s, 1);
                rtfFondo.SelectionColor = Color.White;
                s++;
            }
        }

        
    }
}
