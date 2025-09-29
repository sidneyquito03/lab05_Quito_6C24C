using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab05_QuitoSantiago
{
    public partial class MainWindow : Window
    {
        private Conexion _conexion = new Conexion();
        private List<Cliente> _clientes = new List<Cliente>(); // lista en memoria

        public MainWindow()
        {
            InitializeComponent();
            CargarClientes(); // cargar lista al iniciar
        }

        private void CargarClientes()
        {
            _clientes = _conexion.ListarClientes();
            dgClientes.ItemsSource = _clientes;
        }

        private void BtnListar_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            RegistrarCliente ventana = new RegistrarCliente();
            if (ventana.ShowDialog() == true)
            {
                CargarClientes();
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente clienteSeleccionado)
            {
                RegistrarCliente ventana = new RegistrarCliente(clienteSeleccionado);
                if (ventana.ShowDialog() == true)
                {
                    CargarClientes();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para editar.", "Atención", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente clienteSeleccionado)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"¿Está seguro de eliminar al cliente '{clienteSeleccionado.NombreCompañia}'?",
                    "Confirmación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _conexion.EliminarCliente(clienteSeleccionado.IdCliente);
                        MessageBox.Show("Cliente eliminado con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        CargarClientes(); // refrescar lista
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Atención", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                CargarClientes(); // muestra todos
            }
            else
            {
                var filtrados = _conexion.BuscarClientes(texto);
                dgClientes.ItemsSource = filtrados;
            }
        }
    }
}