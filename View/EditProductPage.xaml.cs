using CRUDMaui.Data;
using CRUDMaui.Models;

namespace CRUDMaui.View;

public partial class EditProductPage : ContentPage
{
    private readonly appContext _context;
    private Producto _producto;

    // ? Constructor para CREAR
    public EditProductPage(appContext context)
    {
        InitializeComponent();
        _context = context;
        _producto = new Producto();
    }

    // ? Constructor para EDITAR (recibe producto existente)
    public EditProductPage(appContext context, Producto producto)
    {
        InitializeComponent();
        _context = context;
        _producto = producto;

        // Cargar datos en los campos
        entryName.Text = producto.Name;
        entryDescription.Text = producto.Description;
        switchState.IsToggled = producto.StatePro;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        // Validación básica
        if (string.IsNullOrWhiteSpace(entryName.Text))
        {
            await DisplayAlert("Error", "El nombre es obligatorio", "OK");
            return;
        }

        // Asignar valores
        _producto.Name = entryName.Text;
        _producto.Description = entryDescription.Text;
        _producto.StatePro = switchState.IsToggled;

        // Crear o actualizar
        if (_producto.IdProduct == 0)
            _context.productos.Add(_producto);      // ? Nuevo
        else
            _context.productos.Update(_producto);   // ? Existente

        await _context.SaveChangesAsync();
        await DisplayAlert("Éxito", "Producto guardado", "OK");
        await Navigation.PushAsync(new ProductosPage(_context));
    }
}