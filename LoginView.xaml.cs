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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InVoiceManagement
{
    /// <summary>
    /// LoginView.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        public void OnLoginButtonClicked(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("비밀번호를 입력해주세요");
                return;
            }

            var passwordEnterted = PasswordBox.Password;

            string? envPw = Environment.GetEnvironmentVariable("InvoiceManagement");

            if(envPw != null)
            {
                if(passwordEnterted == envPw)
                {
                    MessageBox.Show("옳은 비밀번호를 입력했습니다.");
                }
                else
                {
                    MessageBox.Show("비밀번호가 틀렸습니다.");
                }
            }
            else
            {
                MessageBox.Show("환경 변수가 존재하지 않습니다.");
            }
        }

        public void OnPasswordChanged(object sender, EventArgs e)
        {
            LoginButton.IsEnabled = !string.IsNullOrWhiteSpace(PasswordBox.Password);
        }
    }
}
