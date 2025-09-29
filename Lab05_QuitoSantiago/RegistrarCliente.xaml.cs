using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Lab05_QuitoSantiago;

namespace Lab05_QuitoSantiago
{
    public partial class RegistrarCliente : Window
    {
        private Conexion _conexion = new Conexion();
        private Cliente _clienteEditar;

        // Constructor para "Nuevo"
        public RegistrarCliente()
        {
            InitializeComponent();
        }

        // Constructor para "Editar"
        public RegistrarCliente(Cliente cliente) : this()
        {
            _clienteEditar = cliente;

            txtIdCliente.Text = cliente.IdCliente;
            txtNombreCompañia.Text = cliente.NombreCompañia;
            txtNombreContacto.Text = cliente.NombreContacto;
            txtCargoContacto.Text = cliente.CargoContacto;
            txtDireccion.Text = cliente.Direccion;
            txtCiudad.Text = cliente.Ciudad;
            txtRegion.Text = cliente.Region;
            txtCodPostal.Text = cliente.CodPostal;
            txtPais.Text = cliente.Pais;
            txtTelefono.Text = cliente.Telefono;
            txtFax.Text = cliente.Fax;

            txtIdCliente.IsEnabled = false; // no permitir cambiar el ID al editar
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            Cliente cliente = new Cliente
            {
                IdCliente = txtIdCliente.Text,
                NombreCompañia = txtNombreCompañia.Text,
                NombreContacto = txtNombreContacto.Text,
                CargoContacto = txtCargoContacto.Text,
                Direccion = txtDireccion.Text,
                Ciudad = txtCiudad.Text,
                Region = txtRegion.Text,
                CodPostal = txtCodPostal.Text,
                Pais = txtPais.Text,
                Telefono = txtTelefono.Text,
                Fax = txtFax.Text
            };

            try
            {
                if (_clienteEditar == null) 
                {
                    _conexion.RegistrarCliente(cliente);
                    MessageBox.Show("Cliente registrado con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _conexion.ActualizarCliente(cliente);
                    MessageBox.Show("Cliente actualizado con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}