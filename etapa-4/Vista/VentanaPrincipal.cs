using etapa_4.Facade;

namespace etapa_4
{
    /// <summary>
    /// Vista principal de CEmestre, con carga inicial del catálogo de cursos.
    /// </summary>
    public partial class CEmestre : Form
    {
        private readonly FacadeCarga facadeCarga = new FacadeCarga();

        public CEmestre()
        {
            InitializeComponent();
            CargarCatalogoInicial();
        }

        private void CargarCatalogoInicial()
        {
            try
            {
                DirectoryInfo? carpeta = new DirectoryInfo(AppContext.BaseDirectory);
                while (carpeta != null)
                {
                    string rutaCatalogo = Path.Combine(carpeta.FullName, "data", "contracts", "catalogo_salido.json");
                    if (File.Exists(rutaCatalogo))
                    {
                        facadeCarga.CargarCatalogo(rutaCatalogo);
                        return;
                    }

                    carpeta = carpeta.Parent;
                }

                throw new FileNotFoundException(
                    $"No se encontró 'data/contracts/catalogo_salido.json' en las carpetas superiores de '{AppContext.BaseDirectory}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"No se pudo cargar el catálogo inicial de cursos.\n\n{ex.Message}",
                    "Error al cargar el catálogo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
