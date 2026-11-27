using System;
using System.Collections.Generic;
using System.IO;

namespace MesaPartesDigital
{
    class Documento
    {
        public string Codigo;
        public string Fecha;
        public string Remitente;
        public string Tipo;
        public string Descripcion;
    }

    class Program
    {
        static List<Documento> documentos = new List<Documento>();
        static string archivo = "documentos.txt";

        static void Main(string[] args)
        {
            CargarDocumentos();

            int opcion = 0;

            do
            {
                Console.Clear();

                Console.WriteLine("====================================");
                Console.WriteLine("      MESA DE PARTES DIGITAL");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Registrar documento");
                Console.WriteLine("2. Buscar documento");
                Console.WriteLine("3. Listar documentos");
                Console.WriteLine("4. Ordenar documentos");
                Console.WriteLine("5. Guardar documentos");
                Console.WriteLine("6. Salir");
                Console.WriteLine("====================================");
                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error: ingrese una opcion numerica.");
                    Pausar();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        RegistrarDocumento();
                        break;

                    case 2:
                        BuscarDocumento();
                        break;

                    case 3:
                        ListarDocumentos();
                        break;

                    case 4:
                        OrdenarDocumentos();
                        break;

                    case 5:
                        GuardarDocumentos();
                        Console.WriteLine("Documentos guardados correctamente.");
                        Pausar();
                        break;

                    case 6:
                        GuardarDocumentos();
                        Console.WriteLine("Gracias por utilizar el sistema.");
                        Pausar();
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        Pausar();
                        break;
                }

            } while (opcion != 6);
        }

        // REGISTRO DE DOCUMENTOS
        static void RegistrarDocumento()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRO DE DOCUMENTO ===");

            Documento nuevo = new Documento();

            Console.Write("Codigo del documento: ");
            nuevo.Codigo = LeerTexto("El codigo es obligatorio.");

            if (BuscarPorCodigo(nuevo.Codigo) != null)
            {
                Console.WriteLine("Error: ese codigo ya existe.");
                Pausar();
                return;
            }

            Console.Write("Fecha (dd/mm/aaaa): ");
            string fechaIngresada = Console.ReadLine();

            DateTime fecha;

            while (!DateTime.TryParse(fechaIngresada, out fecha))
            {
                Console.Write("Fecha incorrecta. Ingrese nuevamente: ");
                fechaIngresada = Console.ReadLine();
            }

            nuevo.Fecha = fecha.ToString("dd/MM/yyyy");

            Console.Write("Remitente: ");
            nuevo.Remitente = LeerTexto("El remitente es obligatorio.");

            Console.Write("Tipo de documento: ");
            nuevo.Tipo = LeerTexto("El tipo es obligatorio.");

            Console.Write("Descripcion: ");
            nuevo.Descripcion = LeerTexto("La descripcion es obligatoria.");

            documentos.Add(nuevo);

            GuardarDocumentos();

            Console.WriteLine();
            Console.WriteLine("Documento registrado correctamente.");
            Console.WriteLine("Codigo asignado: " + nuevo.Codigo);

            Pausar();
        }

        // BUSQUEDA DE DOCUMENTOS
        static void BuscarDocumento()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR DOCUMENTO ===");

            Console.Write("Ingrese el codigo: ");
            string codigo = Console.ReadLine();

            Documento encontrado = BuscarPorCodigo(codigo);

            if (encontrado != null)
            {
                MostrarDocumento(encontrado);
            }
            else
            {
                Console.WriteLine("No se encontro el documento.");
            }

            Pausar();
        }

        // BUSCAR POR CODIGO
        static Documento BuscarPorCodigo(string codigo)
        {
            foreach (Documento documento in documentos)
            {
                if (documento.Codigo.Equals(
                    codigo, StringComparison.OrdinalIgnoreCase))
                {
                    return documento;
                }
            }

            return null;
        }

        // LISTADO DE DOCUMENTOS
        static void ListarDocumentos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTADO DE DOCUMENTOS ===");

            if (documentos.Count == 0)
            {
                Console.WriteLine("No hay documentos registrados.");
            }
            else
            {
                foreach (Documento documento in documentos)
                {
                    MostrarDocumento(documento);
                    Console.WriteLine("------------------------------------");
                }

                Console.WriteLine("Total de documentos: " + documentos.Count);
            }

            Pausar();
        }

        // ORDENAMIENTO DE DOCUMENTOS
        static void OrdenarDocumentos()
        {
            Console.Clear();
            Console.WriteLine("=== ORDENAR DOCUMENTOS ===");

            documentos.Sort(delegate (Documento a, Documento b)
            {
                return string.Compare(
                    a.Codigo, b.Codigo,
                    StringComparison.OrdinalIgnoreCase);
            });

            Console.WriteLine("Documentos ordenados por codigo.");
            Console.WriteLine();

            foreach (Documento documento in documentos)
            {
                MostrarDocumento(documento);
                Console.WriteLine("------------------------------------");
            }

            Pausar();
        }

        // MOSTRAR INFORMACION
        static void MostrarDocumento(Documento documento)
        {
            Console.WriteLine("Codigo: " + documento.Codigo);
            Console.WriteLine("Fecha: " + documento.Fecha);
            Console.WriteLine("Remitente: " + documento.Remitente);
            Console.WriteLine("Tipo: " + documento.Tipo);
            Console.WriteLine("Descripcion: " + documento.Descripcion);
        }

        // VALIDACION DE TEXTO
        static string LeerTexto(string mensajeError)
        {
            string texto = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(texto) ||
                   texto.Contains("|"))
            {
                Console.WriteLine(mensajeError);
                Console.WriteLine("No deje el campo vacio ni use el simbolo |.");
                Console.Write("Ingrese nuevamente: ");
                texto = Console.ReadLine();
            }

            return texto.Trim();
        }

        // GUARDAR DOCUMENTOS EN ARCHIVO
        static void GuardarDocumentos()
        {
            using (StreamWriter escritor = new StreamWriter(archivo, false))
            {
                foreach (Documento documento in documentos)
                {
                    escritor.WriteLine(
                        documento.Codigo + "|" +
                        documento.Fecha + "|" +
                        documento.Remitente + "|" +
                        documento.Tipo + "|" +
                        documento.Descripcion);
                }
            }
        }

        // CARGAR DOCUMENTOS AL INICIAR
        static void CargarDocumentos()
        {
            if (!File.Exists(archivo))
            {
                return;
            }

            string[] lineas = File.ReadAllLines(archivo);

            foreach (string linea in lineas)
            {
                string[] datos = linea.Split('|');

                if (datos.Length == 5)
                {
                    Documento documento = new Documento();

                    documento.Codigo = datos[0];
                    documento.Fecha = datos[1];
                    documento.Remitente = datos[2];
                    documento.Tipo = datos[3];
                    documento.Descripcion = datos[4];

                    documentos.Add(documento);
                }
            }
        }

        // PAUSAR LA CONSOLA
        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}