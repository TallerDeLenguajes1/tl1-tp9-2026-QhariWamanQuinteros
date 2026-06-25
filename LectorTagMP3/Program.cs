using EspacioClase;
using System.Text;
string path = @"C:\Users\qhari\OneDrive\Escritorio\Philoeidos - El Intersticio.mp3.mpeg";
//string path = @"C:\Users\qhari\OneDrive\Escritorio\Spoons-Telecasted.mp3.mpeg";
if (!File.Exists(path))
{
    Console.WriteLine("");
}
else
{
    using (FileStream miStream = new FileStream(path, FileMode.Open))
    {


        if (miStream.Length < 128)
        {
            Console.WriteLine();
            return;
        }
        byte[] buffer = new byte[128];
        miStream.Seek(-128, SeekOrigin.End);
        int v = miStream.Read(buffer, 0, 128);
        string identificador = Encoding.Default.GetString(buffer, 0, 3);
        if (identificador == "TAG")
        {
            string titulo = Encoding.Default.GetString(buffer, 3, 30).Trim('\0', ' ');
            string artista = Encoding.Default.GetString(buffer, 33, 30).Trim('\0', ' ');
            string album = Encoding.Default.GetString(buffer, 63, 30).Trim('\0', ' ');
            string anio = Encoding.Default.GetString(buffer, 93, 4).Trim('\0', ' ');
            string comentario = Encoding.Default.GetString(buffer, 97, 30).Trim('\0', ' ');
            string genero = Encoding.Default.GetString(buffer, 127, 1).Trim('\0', ' ');
            Id3v1Tag objeto = new Id3v1Tag(identificador, titulo, artista, album, anio, genero, comentario);
            Console.WriteLine(objeto.Header);
            Console.WriteLine(objeto.Titulo);
            Console.WriteLine(objeto.Artista);
            Console.WriteLine(objeto.Album);
            Console.WriteLine(objeto.Anio);
            Console.WriteLine(objeto.Genero);
            Console.WriteLine(objeto.Comentario);
        }
    }
}