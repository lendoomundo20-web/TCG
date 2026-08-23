using Microsoft.Maui.Controls;

namespace TCGLab
{
    public class UserSignIn : ContentPage
    {
        public UserSignIn()
        {
            Title = "Sign In";
            Content = new StackLayout
            {
                Padding = 20,
                Children =
                {
                    new Label { Text = "User Sign In page" }
                }
            };
        }
    }
}
