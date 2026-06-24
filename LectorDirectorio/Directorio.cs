namespace EspacioDirectorio
{
    public class Directorio
    {
        private string nombreDirectorio;
        public string NombreDirectorio { get => nombreDirectorio; set => nombreDirectorio = value; }

        public Directorio(string nombreDirectorio)
        {
            NombreDirectorio = nombreDirectorio;
        }
    }
    public class Archivo
    {
        private string nombreArchivo;
        private decimal tamanoArchivo;
        public string NombreArchivo { get => nombreArchivo; set => nombreArchivo = value; }
        public decimal TamanoArchivo { get => tamanoArchivo; set => tamanoArchivo = value; }
        public Archivo(string nombreArchivo, decimal tamanoArchivo)
        {
            NombreArchivo = nombreArchivo;
            TamanoArchivo = tamanoArchivo;
        }
    }
}

