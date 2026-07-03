using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CRUDMaui.Models
{
    public class ClienteBase : ClienteBaseBase1
    {
        public class Cliente : INotifyPropertyChanged
        {
            private int _idCliente;
            private string? _nombre;
            private string? _apellido;
            private string? _email;
            private string? _telefono;
            private string? _direccion;
            private bool _estado; 

            public int IdCliente
            {
                get => _idCliente;
                set => SetProperty(ref _idCliente, value);
            }

            public string Nombre
            {
                get => _nombre;

                set => SetProperty(ref _nombre, value);
            }

            public string Apellido
            {
                get => _apellido;
                set => SetProperty(ref _apellido, value);
            }

           
            public string NombreCompleto => $"{Nombre} {Apellido}";

            public string Email
            {
                get => _email;
                set => SetProperty(ref _email, value);
            }

            public string Telefono
            {
                get => _telefono;
                set => SetProperty(ref _telefono, value);
            }

            public string Direccion
            {
                get => _direccion;
                set => SetProperty(ref _direccion, value);
            }

            public bool Estado
            {
                get => _estado;
                set => SetProperty(ref _estado, value);
            }

            #region INotifyPropertyChanged
            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
            {
                if (EqualityComparer<T>.Default.Equals(storage, value))
                    return false;

                storage = value;
                OnPropertyChanged(propertyName);
                return true;
            }
            #endregion
        }
    }

}