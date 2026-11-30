using etapa_4.Facade;
using etapa_4.Modelo;

namespace etapa_4
{
    /// <summary>
    /// Vista principal de CEmestre. Carga el catalogo al abrir, permite cargar
    /// los resultados de Prolog y muestra el estado de la combinacion escogida.
    /// </summary>
    public partial class CEmestre : Form
    {
        private readonly FacadeCarga facadeCarga = new FacadeCarga();
        private List<Combinacion> combinaciones = new();

        public CEmestre()
        {
            InitializeComponent();
            btnCargarArchivos.Click += BtnCargarArchivos_Click;
            lstCombinaciones.SelectedIndexChanged += LstCombinaciones_SelectedIndexChanged;
            CargarCatalogoInicial();
        }

        private void CargarCatalogoInicial()
        {
            try
            {
                string rutaCatalogo = BuscarEnCarpetasSuperiores(Path.Combine("data", "contracts", "catalogo_salido.json"))
                    ?? throw new FileNotFoundException(
                        $"No se encontró 'data/contracts/catalogo_salido.json' en las carpetas superiores de '{AppContext.BaseDirectory}'.");

                facadeCarga.CargarCatalogo(rutaCatalogo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"No se pudo cargar el catálogo inicial de cursos.\n\n{ex.Message}",
                    "Error al cargar el catálogo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Busca un archivo subiendo desde la carpeta del ejecutable hasta la raiz del repositorio.
        /// Devuelve null si no lo encuentra.
        /// </summary>
        private static string? BuscarEnCarpetasSuperiores(string rutaRelativa)
        {
            DirectoryInfo? carpeta = new DirectoryInfo(AppContext.BaseDirectory);
            while (carpeta != null)
            {
                string ruta = Path.Combine(carpeta.FullName, rutaRelativa);
                if (File.Exists(ruta))
                {
                    return ruta;
                }

                carpeta = carpeta.Parent;
            }

            return null;
        }

        // Abre el resultado de Prolog, por defecto en la carpeta etapa-3/data.
        private void BtnCargarArchivos_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog
            {
                Title = "Seleccione el archivo de resultados de Prolog",
                Filter = "Archivos JSON (*.json)|*.json",
                FileName = "resultados.json"
            };

            string? rutaSugerida = BuscarEnCarpetasSuperiores(Path.Combine("etapa-3", "data", "resultados.json"));
            if (rutaSugerida != null)
            {
                dialogo.InitialDirectory = Path.GetDirectoryName(rutaSugerida);
            }

            if (dialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                combinaciones = facadeCarga.CargarCombinaciones(dialogo.FileName);
                MostrarCombinaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"No se pudieron cargar las combinaciones.\n\n{ex.Message}",
                    "Error al cargar resultados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Llena la lista con las combinaciones cargadas y selecciona la primera.
        private void MostrarCombinaciones()
        {
            lstCombinaciones.BeginUpdate();
            lstCombinaciones.Items.Clear();
            foreach (Combinacion combinacion in combinaciones)
            {
                lstCombinaciones.Items.Add(combinacion);
            }
            lstCombinaciones.EndUpdate();

            int validas = combinaciones.Count(c => c.Cumple);
            int rechazadas = combinaciones.Count - validas;
            lblAyudaCombinaciones.Text =
                $"{combinaciones.Count} combinaciones, {validas} válidas y {rechazadas} rechazadas.";

            LimpiarDetalle();
            if (combinaciones.Count > 0)
            {
                lstCombinaciones.SelectedIndex = 0;
            }
        }

        private void LstCombinaciones_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstCombinaciones.SelectedItem is Combinacion combinacion)
            {
                MostrarDetalle(combinacion);
            }
            else
            {
                LimpiarDetalle();
            }
        }

        // Muestra creditos, estado y motivo de rechazo de la combinacion escogida.
        private void MostrarDetalle(Combinacion combinacion)
        {
            lblDetalleHorario.Text = $"Combinación {combinacion.Id}";
            lblCreditosTotales.Text = combinacion.CreditosTotales.ToString();
            lblEstadoCombinacion.Text = combinacion.Cumple ? "Válida" : "Rechazada";
            lblEstadoCombinacion.ForeColor = combinacion.Cumple ? Color.ForestGreen : Color.Firebrick;
            lblMotivoRechazo.Text = combinacion.Cumple
                ? "Cumple todas las reglas de política."
                : DescribirRazon(combinacion.Razon);
        }

        private void LimpiarDetalle()
        {
            lblDetalleHorario.Text = "Sin combinación seleccionada";
            lblCreditosTotales.Text = "—";
            lblEstadoCombinacion.Text = "Sin evaluar";
            lblEstadoCombinacion.ForeColor = Color.FromArgb(24, 43, 73);
            lblMotivoRechazo.Text = "Selecciona una combinación para consultar su estado.";
        }

        // Convierte la razon que exporta Prolog a un texto que entienda el estudiante.
        private static string DescribirRazon(string? razon)
        {
            return razon switch
            {
                "balance_carreras" => "Una carrera supera su porcentaje máximo de créditos.",
                "limite_area" => "Tiene más cursos de una misma área que el máximo permitido.",
                "incompatibilidad" => "Incluye dos cursos declarados incompatibles.",
                null or "" => "Sin motivo reportado.",
                _ => razon
            };
        }
    }
}
