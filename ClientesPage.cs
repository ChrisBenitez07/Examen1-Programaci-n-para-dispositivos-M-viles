using System;
using Microsoft.Maui.Controls;

namespace CRUDMaui
{
    internal class ClientesPage : ContentPage
    {
        Entry idEntry, nombreEntry, apellidoEntry, emailEntry, telefonoEntry, direccionEntry;
        Picker estadoPicker;

        public ClientesPage()
        {
            Title = "Agregar Cliente";

            idEntry = new Entry { Placeholder = "IdCliente", Keyboard = Keyboard.Numeric };
            nombreEntry = new Entry { Placeholder = "Nombre" };
            apellidoEntry = new Entry { Placeholder = "Apellido" };
            emailEntry = new Entry { Placeholder = "Email", Keyboard = Keyboard.Email };
            telefonoEntry = new Entry { Placeholder = "Teléfono", Keyboard = Keyboard.Telephone };
            direccionEntry = new Entry { Placeholder = "Dirección" };

            estadoPicker = new Picker { Title = "Estado" };
            estadoPicker.Items.Add("Activo");
            estadoPicker.Items.Add("Inactivo");

            var saveButton = new Button { Text = "Guardar" };
            saveButton.Clicked += OnSaveClicked;

            Content = new ScrollView
            {
                Content = new StackLayout
                {
                    Padding = 20,
                    Spacing = 10,
                    Children =
                    {
                        new Label { Text = "Agregar Cliente", FontAttributes = FontAttributes.Bold, FontSize = 20 },
                        new Label { Text = "IdCliente" },
                        idEntry,
                        new Label { Text = "Nombre" },
                        nombreEntry,
                        new Label { Text = "Apellido" },
                        apellidoEntry,
                        new Label { Text = "Email" },
                        emailEntry,
                        new Label { Text = "Teléfono" },
                        telefonoEntry,
                        new Label { Text = "Dirección" },
                        direccionEntry,
                        new Label { Text = "Estado" },
                        estadoPicker,
                        saveButton
                    }
                }
            };
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nombreEntry.Text) || string.IsNullOrWhiteSpace(apellidoEntry.Text))
            {
                await DisplayAlert("Error", "Nombre y Apellido son obligatorios.", "OK");
                return;
            }

            if (!int.TryParse(idEntry.Text, out int id))
            {
                await DisplayAlert("Error", "IdCliente debe ser numérico.", "OK");
                return;
            }

            var cliente = new Cliente
            {
                IdCliente = id,
                Nombre = nombreEntry.Text?.Trim(),
                Apellido = apellidoEntry.Text?.Trim(),
                Email = emailEntry.Text?.Trim(),
                Telefono = telefonoEntry.Text?.Trim(),
                Direccion = direccionEntry.Text?.Trim(),
                Estado = estadoPicker.SelectedIndex >= 0 ? estadoPicker.Items[estadoPicker.SelectedIndex] : null
            };

            // Aquí puede añadirse lógica para persistir el cliente (base de datos, API, etc.)
            await DisplayAlert("Guardado", $"Cliente {cliente.Nombre} {cliente.Apellido} guardado.", "OK");

            // Limpiar campos
            idEntry.Text = nombreEntry.Text = apellidoEntry.Text = emailEntry.Text = telefonoEntry.Text = direccionEntry.Text = string.Empty;
            estadoPicker.SelectedIndex = -1;
        }

        class Cliente
        {
            public int IdCliente { get; set; }
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Email { get; set; }
            public string Telefono { get; set; }
            public string Direccion { get; set; }
            public string Estado { get; set; }
        }
    }
}
