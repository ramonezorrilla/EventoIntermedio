using System;

namespace EventosConDatos {
    public class PedidoEventArgs : EventArgs { 
        
        public string Producto { get; set; }    
        public int Cantidad { get; set;  }

        public PedidoEventArgs(string producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }
    }

    public class Tienda { 
        public event EventHandler<PedidoEventArgs> PedidoRealizado;

        public void RealizarPedido(string producto, int cantidad)
        {
            Console.WriteLine("Tienda: Pedido realizado. ");
            PedidoRealizado?.Invoke(this, new PedidoEventArgs(producto, cantidad));
        
        }
    
    
    }

    public class Almacen {

        public void ProcesarPedido(object sender, PedidoEventArgs e)
        {
      Console.WriteLine($"Almacén: Preparando {e.Cantidad} unidades del producto {e.Producto}");
        
        }
    
    }


    class Program
    {
        static void Main(string[] args)
        { 
            var tienda = new Tienda();
            var almacen = new Almacen();

            tienda.PedidoRealizado += almacen.ProcesarPedido;

            tienda.RealizarPedido("Laptops Gaming", 5);
            Console.ReadKey();


        
        }
    
    
    }



}