using CRUDMaui.Data;
using CRUDMaui.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CRUDMaui.View;

public partial class ProductosPage : ContentPage
{
    private readonly appContext _context;
    public ObservableCollection<Producto> ProductsList { get; set; }

    public ProductosPage(appContext _appContext)
    {
        InitializeComponent();
        _context = _appContext;
        ProductsList = new ObservableCollection<Producto>();
        _ = LoadProducts();
    }

    private async Task LoadProducts()
    {
        var products = await _context.productos.ToListAsync();
        foreach (var product in products)
        {
            ProductsList.Add(product);
        }
        productsCollectionView.ItemsSource = ProductsList;

    }

    private async void OnAddProduct(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditProductPage(_context));
    }

    private async void OnProductSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Producto product)
        {
            await Navigation.PushAsync(new EditProductPage(_context, product));
        }
    }

    private async void OnDeleteProduct(object sender, EventArgs e)
    {
        var button = sender as Button;
        var producto = button?.CommandParameter as Producto;

        if (producto == null) return;

        // Confirmación antes de eliminar
        bool confirm = await DisplayAlert(
            "Eliminar",
            $"¿Estás seguro de eliminar este producto: '{producto.Name}'?",
            "Sí", "No"
        );

        if (!confirm) return;

        _context.productos.Remove(producto);
        await _context.SaveChangesAsync();
        await LoadProducts(); // refresca la lista
    }
}