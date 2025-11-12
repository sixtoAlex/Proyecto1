using System;
using System.IO;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        private readonly string rutaNombreArch = @"c:\carpetanuevo\datosUsr.txt";

        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtEmail.Text = "";
            pwdContraseña.Password = "";

        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombres.Text == "" || txtEmail.Text == "" || pwdContraseña.Password == "")
            {
                lblMensajes.Content = "Debe completar TODOS los datos";
                lblMensajes.Foreground = Brushes.Red;
            }
            else
            {

                try
                {
                    string correo = txtEmail.Text;
                    string contra = pwdContraseña.Password;
                    string rutaNombreArch = "ruta\\del\\archivo.txt";

                    if (!File.Exists(rutaNombreArch))
                    {
                        lblMensajes.Content = "La ruta del archivo no existe";
                        lblMensajes.Foreground = Brushes.Red;
                        return;
                    }

                    var lineas = File.ReadLines(rutaNombreArch);
                    bool encontrado = false;

                    foreach (var unaLinea in lineas)
                    {
                        var partes = unaLinea.Split(',');


                        if (
                            correo.Equals(partes[1]) &&
                            contra.Equals(partes[3]))
                        {
                            encontrado = true;
                            break;
                        }
                    }

                    if (encontrado)
                    {
                        lblMensajes.Content = "Bienvenido al sistema NN";
                        lblMensajes.Foreground = Brushes.Green;
                        WindowPrincipal winSignUp = new WindowPrincipal();
                        winSignUp.Show();
                        this.Close();
                    }
                    else
                    {
                        lblMensajes.Content = "Correo o contraseña incorrectos";
                        lblMensajes.Foreground = Brushes.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblMensajes.Content = "Error: " + ex.Message;
                    lblMensajes.Foreground = Brushes.Red;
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

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            Window1 winSignUp = new Window1();
            winSignUp.Show();

            this.Close();
        }

        private void btnregistrarse_Click(object sender, RoutedEventArgs e)
        {
            Window1 winSignUp = new Window1();
            winSignUp.Show();
            this.Close();
        }
    }
}
