using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace P013_ServidorTCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Introduce la IP del servidor: ");
            string ip = Console.ReadLine();

            Console.Write("Introduce el puerto: ");
            int port = int.Parse(Console.ReadLine());

            try
            {
                using (TcpClient client = new TcpClient(ip, port))
                using (NetworkStream stream = client.GetStream())
                {
                    Console.WriteLine("Conectado al servidor. Escribe comandos (SALIR para terminar):");
                    while (true)
                    {
                        string comando = Console.ReadLine();
                        if (string.IsNullOrEmpty(comando))
                            continue;

                        byte[] data = Encoding.UTF8.GetBytes(comando + "\n");
                        stream.Write(data, 0, data.Length);

                        if (comando.ToUpper() == "SALIR")
                            break;

                        // Leer respuesta del servidor
                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine("Respuesta: " + respuesta.Trim());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

