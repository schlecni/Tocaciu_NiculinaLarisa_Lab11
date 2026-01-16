using Tocaciu_NiculinaLarisa_Lab11.Data;
using Tocaciu_NiculinaLarisa_Lab11.Models;

namespace Tocaciu_NiculinaLarisa_Lab11
{
    public partial class ProductListPage : ContentPage
    {
        IRestService restService;

        public ProductListPage()
        {
            InitializeComponent();
            restService = new RestService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            listView.ItemsSource = await restService.RefreshProductDataAsync();
        }

        async void OnItemAdded(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductPage
            {
                BindingContext = new Product()
            });
        }

        async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                await Navigation.PushAsync(new ProductPage
                {
                    BindingContext = e.SelectedItem as Product
                });
            }
        }
    }
}