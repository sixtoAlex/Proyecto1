using System;
using System.IO;            
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp6
{
    /// <summary>
    /// Lógica de interacción para Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private readonly string rutaNombreArch = @"c:\carpetanuevo\datosUsr.txt";
        public Window1()
        {
            InitializeComponent();
        }
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtNombres.Text = "";
            txtApPaterno.Text = "";
            txtApMaterno.Text = "";
            txtEmail.Text = "";
            txtCelular.Text = "";
            txtAnioNac.Text = "";
            pwdContraseña.Password = "";
           

        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombres.Text == "" || txtApPaterno.Text == "" || txtApMaterno.Text == "" || txtEmail.Text == "" || txtCelular.Text == "" || txtAnioNac.Text == "" || pwdContraseña.Password == "")
            {
                lblMensajes.Content = "Deb completar TODOS los datos";
                lblMensajes.Foreground = Brushes.Red;
            }
            else
            {
                try
                {
                    lblMensajes.Content = "Bienvenido al sistema NN" + txtNombres.Text + "..";

                    txtResumen.Text = txtNombres.Text + "," + txtApPaterno.Text + "," +
                        txtApMaterno.Text + "," + txtEmail.Text + ","
                        + txtCelular.Text + "," + txtAnioNac.Text + ","
                        + pwdContraseña.Password + ",";
                    string datos = txtResumen.Text;
                    File.AppendAllText(rutaNombreArch, datos);
                    WindowPrincipal winP = new WindowPrincipal();
                    winP.Show();

                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo" + ex.Message);
                }


            }
        }



        private void txtNombres_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexNombre = new Regex("^[a-zA-Z ]$");
            e.Handled = !regexNombre.IsMatch(e.Text);
        }

        private void txtEmail_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexEmail = new Regex("^[a-zA-Z0-9@.]$");
            e.Handled = !regexEmail.IsMatch(e.Text);
        }

        private void txtCelular_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexCelular = new Regex("^[0-9-]+$");
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void txtApPaterno_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexApPat = new Regex("^[a-zA-Z ]$");
            e.Handled = !regexApPat.IsMatch(e.Text);
        }

        private void txtApMaterno_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexApMat = new Regex("^[a-zA-Z ]$");
            e.Handled = !regexApMat.IsMatch(e.Text);
        }

        private void txtAnioNac_PreviewTextChanged(object sender, TextCompositionEventArgs e)
        {
            Regex regexCelular = new Regex("^[0-9-]+$");
            e.Handled = !char.IsDigit(e.Text, 0);
        }


    }
}


       
   
