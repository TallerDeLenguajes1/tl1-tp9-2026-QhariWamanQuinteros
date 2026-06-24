using System.Text;
using EspacioDirectorio;
List<Directorio> directorios = new List<Directorio>();
List<Archivo> archivos = new List<Archivo>();
string path;
do
{
    Console.WriteLine("Ingrese el path de un directorio que desee analizar");
    path = Console.ReadLine();
    if (!Directory.Exists(path))
    {
        Console.WriteLine("El directorio ingresado no existe");
    }
} while (!Directory.Exists(path));
foreach (string directorio in Directory.GetDirectories(path))
{
    directorios.Add(new Directorio(directorio));
}
Console.WriteLine("Nombre del subdirectorio:");
foreach (Directorio directorio in directorios)
{
    Console.WriteLine($"\t\t{directorio.NombreDirectorio}");
}
foreach (string rutaArchivo in Directory.GetFiles(path))
{
    FileInfo archivo = new FileInfo(rutaArchivo);
    archivos.Add(new Archivo(archivo.Name, Math.Ceiling((decimal)archivo.Length) / 1024));
}
Console.WriteLine($"Nombre del Archivo: \t\t\tTamaño del Archivo:");
foreach (Archivo archivo in archivos)
{
    Console.WriteLine($"{archivo.NombreArchivo} \t\t{Math.Ceiling(archivo.TamanoArchivo)} KB (KiloBytes)");
}

string ruta = Path.Combine(path, "reporte_archivos.csv");
FileStream fs = new FileStream(ruta, FileMode.OpenOrCreate);
using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
{
    sw.WriteLine("Nombre de archivo;Tamaño KB (KiloBytes);Ultima Modificación");
    foreach (var rutaArchivo in Directory.GetFiles(path))
    {
        FileInfo archivo = new FileInfo(rutaArchivo);
        sw.WriteLine($"{archivo.Name};{Math.Round(archivo.Length / 1024M, 2)};{archivo.LastWriteTime.ToString("dd/MM/yyyy   -   HH:mm:ss")}");
    }
}