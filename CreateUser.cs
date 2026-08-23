using Microsoft.Maui.Controls;

namespace TCGLab
{
    public class CreateUser : ContentPage
    {
        public CreateUser()
        {
            Title = "Register";
            Content = new StackLayout
            {
                Padding = 20,
                Children =
                {
                    new Label { Text = "User Sign Up page" }
                }
            };
        }
    }
}
