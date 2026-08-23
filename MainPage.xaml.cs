
namespace TCGLab
{

    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void CreateUserClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new global::TCGLab.Controls.CreateUser());
        }

        private async void LoginUserClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new global::TCGLab.UserSignIn());
        }
    }

}
