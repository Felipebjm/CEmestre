using etapa_4.Estrategias;
using etapa_4.Facade;
using etapa_4.Modelo;
using etapa_4.Vista;

namespace etapa_4
{
    /// <summary>
    /// Vista principal de CEmestre. Carga el catalogo al abrir, permite cargar
    /// los resultados de Prolog, muestra el estado de la combinacion escogida
    /// y pinta su horario semanal.
    /// </summary>
    public partial class CEmestre : Form
    {
        private const float AltoEncabezado = 40F;
        private const float AltoFilaMediaHora = 20F;

        // Un color por curso dentro de la combinacion, para distinguirlos en el horario.
        private static readonly Color[] ColoresCursos =
        {
            Color.FromArgb(198, 219, 252),
            Color.FromArgb(200, 236, 214),
            Color.FromArgb(253, 226, 190),
            Color.FromArgb(232, 212, 247),
            Color.FromArgb(252, 205, 210),
            Color.FromArgb(207, 236, 240),
            Color.FromArgb(240, 233, 190),
            Color.FromArgb(222, 226, 232)
        };

        private readonly FacadeCarga facadeCarga = new FacadeCarga();
        private readonly List<Label> bloquesPintados = new();
        private List<Combinacion> combinaciones = new();

        public CEmestre()
        {
            InitializeComponent();
            ConfigurarFilasDeMediaHora();
            ConfigurarSelectorDeOrden();
            btnCargarArchivos.Click += BtnCargarArchivos_Click;
            lstCombinaciones.SelectedIndexChanged += LstCombinaciones_SelectedIndexChanged;
            CargarCatalogoInicial();
        }

        /// <summary>
        /// El diseño trae una fila por hora, pero las clases del TEC empiezan a las y media.
        /// Se cambia la tabla a filas de media hora y cada etiqueta de hora ocupa dos filas.
        /// </summary>
        private void ConfigurarFilasDeMediaHora()
        {
            Label[] etiquetasHora =
            {
                lblHora7, lblHora8, lblHora9, lblHora10, lblHora11, lblHora12, lblHora13, lblHora14,
                lblHora15, lblHora16, lblHora17, lblHora18, lblHora19, lblHora20, lblHora21
            };

            int filas = UbicadorHorario.CantidadFilas;

            tlpHorarioSemanal.SuspendLayout();
            tlpHorarioSemanal.RowStyles.Clear();
            tlpHorarioSemanal.RowCount = UbicadorHorario.PrimeraFilaDeHoras + filas;
            tlpHorarioSemanal.RowStyles.Add(new RowStyle(SizeType.Absolute, AltoEncabezado));
            for (int i = 0; i < filas; i++)
            {
                tlpHorarioSemanal.RowStyles.Add(new RowStyle(SizeType.Absolute, AltoFilaMediaHora));
            }

            for (int i = 0; i < etiquetasHora.Length; i++)
            {
                int fila = UbicadorHorario.PrimeraFilaDeHoras + i * 2;
                tlpHorarioSemanal.SetCellPosition(etiquetasHora[i], new TableLayoutPanelCellPosition(0, fila));
                tlpHorarioSemanal.SetRowSpan(etiquetasHora[i], 2);
            }

            // Alto total, encabezado, filas y una linea de borde por fila.
            tlpHorarioSemanal.Height = (int)(AltoEncabezado + filas * AltoFilaMediaHora) + tlpHorarioSemanal.RowCount + 1;
            tlpHorarioSemanal.ResumeLayout();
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
        // Llena el selector con los criterios que da la fabrica. La ventana no conoce
        // las clases concretas, solo la interfaz ICriterioOrden.
        private void ConfigurarSelectorDeOrden()
        {
            cmbCriterio.Items.Clear();
            cmbCriterio.DisplayMember = nameof(ICriterioOrden.Nombre);
            foreach (ICriterioOrden criterio in FabricaCriterios.ObtenerCriterios())
            {
                cmbCriterio.Items.Add(criterio);
            }

            if (cmbCriterio.Items.Count > 0)
            {
                cmbCriterio.SelectedIndex = 0;
            }

            cmbCriterio.SelectedIndexChanged += CmbCriterio_SelectedIndexChanged;
        }

        private void CmbCriterio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (combinaciones.Count > 0)
            {
                MostrarCombinaciones();
            }
        }

        // Llena la lista con las combinaciones ordenadas por el criterio escogido
        // y selecciona la primera.
        private void MostrarCombinaciones()
        {
            List<Combinacion> ordenadas = cmbCriterio.SelectedItem is ICriterioOrden criterio
                ? criterio.Ordenar(combinaciones)
                : combinaciones;

            lstCombinaciones.BeginUpdate();
            lstCombinaciones.Items.Clear();
            foreach (Combinacion combinacion in ordenadas)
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

        // Muestra creditos, estado, motivo de rechazo y el horario de la combinacion escogida.
        private void MostrarDetalle(Combinacion combinacion)
        {
            lblDetalleHorario.Text =
                $"Combinación {combinacion.Id}, {combinacion.Pares.Count} cursos, {combinacion.CreditosTotales} créditos";
            PintarHorario(combinacion);
            lblCreditosTotales.Text = combinacion.CreditosTotales.ToString();
            lblEstadoCombinacion.Text = combinacion.Cumple ? "Válida" : "Rechazada";
            lblEstadoCombinacion.ForeColor = combinacion.Cumple ? Color.ForestGreen : Color.Firebrick;
            lblMotivoRechazo.Text = combinacion.Cumple
                ? "Cumple todas las reglas de política."
                : DescribirRazon(combinacion.Razon);
        }

        private void LimpiarDetalle()
        {
            LimpiarHorario();
            lblDetalleHorario.Text = "Sin combinación seleccionada";
            lblCreditosTotales.Text = "—";
            lblEstadoCombinacion.Text = "Sin evaluar";
            lblEstadoCombinacion.ForeColor = Color.FromArgb(24, 43, 73);
            lblMotivoRechazo.Text = "Selecciona una combinación para consultar su estado.";
        }

        /// <summary>
        /// Pinta cada bloque de cada curso en su dia y hora. El bloque muestra el codigo,
        /// el numero de grupo, el nombre del curso y la hora, y ocupa tantas filas como dure.
        /// </summary>
        private void PintarHorario(Combinacion combinacion)
        {
            LimpiarHorario();
            tlpHorarioSemanal.SuspendLayout();

            for (int i = 0; i < combinacion.Pares.Count; i++)
            {
                ParCursoGrupo par = combinacion.Pares[i];
                if (par.GrupoDetalle is null)
                {
                    continue;
                }

                Color color = ColoresCursos[i % ColoresCursos.Length];
                string nombre = par.CursoDetalle?.Nombre ?? string.Empty;

                foreach (Horario horario in par.GrupoDetalle.Horario)
                {
                    UbicacionBloque? ubicacion = UbicadorHorario.Ubicar(horario);
                    if (ubicacion is null)
                    {
                        continue;
                    }

                    Label bloque = CrearBloque(par, nombre, horario, color);
                    tlpHorarioSemanal.Controls.Add(bloque, ubicacion.Value.Columna, ubicacion.Value.Fila);
                    tlpHorarioSemanal.SetRowSpan(bloque, ubicacion.Value.CantidadFilas);
                    bloquesPintados.Add(bloque);
                }
            }

            tlpHorarioSemanal.ResumeLayout();
        }

        private static Label CrearBloque(ParCursoGrupo par, string nombre, Horario horario, Color color)
        {
            return new Label
            {
                Text = $"{par.Curso}  G{par.Grupo}\n{nombre}\n{horario.Inicio} - {horario.Fin}",
                BackColor = color,
                ForeColor = Color.FromArgb(24, 43, 73),
                Font = new Font("Segoe UI", 8F),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(1)
            };
        }

        // Quita los bloques de la combinacion anterior, sin tocar los dias ni las horas.
        private void LimpiarHorario()
        {
            tlpHorarioSemanal.SuspendLayout();
            foreach (Label bloque in bloquesPintados)
            {
                tlpHorarioSemanal.Controls.Remove(bloque);
                bloque.Dispose();
            }
            bloquesPintados.Clear();
            tlpHorarioSemanal.ResumeLayout();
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
