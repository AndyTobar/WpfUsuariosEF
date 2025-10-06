using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfUsuariosEF.Models;
using WpfUsuariosEF.Helpers;
namespace WpfUsuariosEF.Views
{
    public partial class UsuarioModal : Window
    {
        public Usuario Usuario { get; private set; }
        private bool esEdicion;
        public UsuarioModal(Usuario usuario = null)
        {
            InitializeComponent();
            if (usuario != null)
            {
                Usuario = usuario;
                TxtNombre.Text = usuario.Nombre;
                TxtCorreo.Text = usuario.Correo;
                esEdicion = true;
            }
            else
            {
                Usuario = new Usuario();
                esEdicion = false;
            }
        }
        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación",
               MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtNombre.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(TxtCorreo.Text))
            {
                MessageBox.Show("El correo es obligatorio", "Validación",
               MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtCorreo.Focus();
                return;
            }
            // En agregar siempre pedimos contraseña
            if (!esEdicion && string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("La contraseña es obligatoria para un nuevo usuario",
               "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtPassword.Focus();
                return;
            }
            Usuario.Nombre = TxtNombre.Text.Trim();
            Usuario.Correo = TxtCorreo.Text.Trim();
            if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                Usuario.PasswordHash =
               Helpers.PasswordHelper.HashPassword(TxtPassword.Password);
            }
            DialogResult = true;
            Close();
        }
        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}