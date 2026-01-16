using Tocaciu_NiculinaLarisa_Lab11.Data;
using Tocaciu_NiculinaLarisa_Lab11.Models;

namespace Tocaciu_NiculinaLarisa_Lab11
{
    public partial class ProductPage : ContentPage
    {
        IRestService restService;

        public ProductPage()
        {
            InitializeComponent();
            restService = new RestService();
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var product = (Product)BindingContext;
  
            await restService.SaveProductAsync(product, product.ID == 0);


            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var product = (Product)BindingContext;
            await restService.DeleteProductAsync(product.ID);


            await Navigation.PopAsync();
        }
    }
}