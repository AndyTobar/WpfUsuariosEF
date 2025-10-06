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
using WpfUsuariosEF.Data;
using WpfUsuariosEF.Helpers;
namespace WpfUsuariosEF.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Ingresar_Click(object sender, RoutedEventArgs e)
        {
            var correo = TxtCorreo.Text.Trim();
            var pass = TxtPassword.Password;
            using var db = new AppDbContext();
            var user = db.Usuarios.FirstOrDefault(u => u.Correo == correo);
            if (user != null && PasswordHelper.VerifyPassword(pass,
           user.PasswordHash))
            {
                var win = new UsuariosWindow();
                win.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Credenciales inválidas", "Error",
               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}