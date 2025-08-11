using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace GestionEmpleadosKamil
{
    public partial class Form1 : Form
    {
        // Cadena de conexión (ajústala si cambia el servidor/BD)
        private readonly string _cs =
            "Server=DAUZHELL97;Database=Kamil;Trusted_Connection=True;TrustServerCertificate=True;";

        // UI
        private DataGridView grid;
        private FlowLayoutPanel barra;
        private Button btnRefrescar, btnAltaEmp, btnAltaCentro, btnAltaPuesto, btnVerCentros, btnVerPuestos;
        private Button btnEditar, btnEliminar;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e) => Cargar();

        private void BuildUi()
        {
            Text = "Kamil – Empleados";
            WindowState = FormWindowState.Maximized;

            // Barra superior
            barra = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(10, 8, 0, 8)
            };

            // Botones
            btnRefrescar = new Button { Text = "Refrescar", Width = 95 };
            btnAltaEmp = new Button { Text = "Alta empleado", Width = 110 };
            btnAltaCentro = new Button { Text = "Alta centro", Width = 100 };
            btnAltaPuesto = new Button { Text = "Alta puesto", Width = 100 };
            btnVerCentros = new Button { Text = "Ver centros", Width = 100 };
            btnVerPuestos = new Button { Text = "Ver puestos", Width = 100 };
            btnEditar = new Button { Text = "Editar", Width = 80 };
            btnEliminar = new Button { Text = "Eliminar", Width = 80 };

            // Eventos
            btnRefrescar.Click += (s, e) => Cargar();

            // Si ya creaste estos formularios, déjalos así. Si no, comenta las líneas.
            btnAltaEmp.Click += (s, e) => { new FrmEmpleadoAlta(_cs).ShowDialog(); Cargar(); };
            btnAltaCentro.Click += (s, e) => { new FrmCentroAlta(_cs).ShowDialog(); Cargar(); };
            btnAltaPuesto.Click += (s, e) => { new FrmPuestoAlta(_cs).ShowDialog(); Cargar(); };
            btnVerCentros.Click += (s, e) => new FrmCentrosLista(_cs).ShowDialog();
            btnVerPuestos.Click += (s, e) => new FrmPuestosLista(_cs).ShowDialog();

            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            barra.Controls.AddRange(new Control[]
            {
                btnRefrescar, btnAltaEmp, btnAltaCentro, btnAltaPuesto, btnVerCentros, btnVerPuestos,
                btnEditar, btnEliminar
            });
            Controls.Add(barra);

            // Grid
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                RowHeadersVisible = false
            };
            Controls.Add(grid);
        }

        // Cargar datos
        private void Cargar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var da = new SqlDataAdapter(
                    "SELECT * FROM dbo.vw_ReporteEmpleados ORDER BY EmpleadoID;", cn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    // RFC en memoria si no existe
                    if (!dt.Columns.Contains("RFC"))
                        dt.Columns.Add("RFC", typeof(string));

                    foreach (DataRow r in dt.Rows)
                    {
                        string nombre = SafeStr(r, "Nombre");
                        string apPat = SafeStr(r, "ApellidoPaterno");
                        string apMat = SafeStr(r, "ApellidoMaterno");

                        DateTime fecha;
                        object rawFecha = r["FechaNacimiento"];
                        fecha = rawFecha == DBNull.Value ? DateTime.Today : Convert.ToDateTime(rawFecha);

                        r["RFC"] = GenerarRFC(nombre, apPat, apMat, fecha);
                    }

                    grid.DataSource = dt;
                    TuneaGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // Editar: usa fila seleccionada
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }

            if (!grid.Columns.Contains("EmpleadoID"))
            {
                MessageBox.Show("No se encontró la columna EmpleadoID.");
                return;
            }

            int empId = Convert.ToInt32(grid.CurrentRow.Cells["EmpleadoID"].Value);

            // Si tu formulario de edición acepta (cs, id), descomenta:
            // new FrmEmpleadoAlta(_cs, empId).ShowDialog();
            // Cargar();

            // Versión neutra si aún no tienes formulario de edición:
            MessageBox.Show("Editar pendiente de tu formulario de edición.\nEmpleadoID: " + empId,
                "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Eliminar: usa fila seleccionada
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }

            if (!grid.Columns.Contains("EmpleadoID"))
            {
                MessageBox.Show("No se encontró la columna EmpleadoID.");
                return;
            }

            int empId = Convert.ToInt32(grid.CurrentRow.Cells["EmpleadoID"].Value);

            var ok = MessageBox.Show(
                $"¿Seguro que deseas eliminar al empleado ID {empId}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ok != DialogResult.Yes) return;

            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand("DELETE FROM dbo.Empleado WHERE EmpleadoID=@id;", cn))
                {
                    cmd.Parameters.AddWithValue("@id", empId);
                    cn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    cn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Empleado eliminado.");
                        Cargar();
                    }
                    else
                    {
                        MessageBox.Show("No se eliminó ningún registro.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // ---------- Presentación del grid ----------
        private void TuneaGrid()
        {
            // Ajustes para evitar superposición encabezado / primera fila
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(2, 6, 2, 6);
            grid.RowTemplate.Height = 28;
            grid.DefaultCellStyle.Padding = new Padding(2, 2, 2, 2);
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.AllowUserToResizeRows = false;

            // Evita columnas congeladas que rompan AutoSize
            foreach (DataGridViewColumn c in grid.Columns)
                c.Frozen = false;

            // Nombres visibles
            void Ren(string name, string header)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].HeaderText = header;
            }
            Ren("EmpleadoID", "ID");
            Ren("ApellidoPaterno", "Ap. Paterno");
            Ren("ApellidoMaterno", "Ap. Materno");
            Ren("FechaNacimiento", "Fecha Nacim.");
            Ren("CentroTrabajoID", "CentroID");
            Ren("PuestoID", "PuestoID");
            Ren("DescripcionPuesto", "Descripción Puesto");
            Ren("CentroSupervisadoID", "CentroSupervisadoID");
            Ren("CentroSupervisado", "Centro Supervisado");
            Ren("PrestacionCombustible", "Prestación Combustible");
            Ren("EsDirectivo", "Es Directivo");

            // Orden sugerido
            string[] orden =
            {
                "EmpleadoID","Nombre","ApellidoPaterno","ApellidoMaterno",
                "FechaNacimiento","RFC",
                "CentroTrabajoID","Centro","Ciudad",
                "PuestoID","Puesto","DescripcionPuesto",
                "CentroSupervisadoID","CentroSupervisado",
                "PrestacionCombustible","EsDirectivo"
            };
            int idx = 0;
            foreach (var name in orden)
                if (grid.Columns.Contains(name))
                    grid.Columns[name].DisplayIndex = idx++;

            if (grid.Columns.Contains("FechaNacimiento"))
                grid.Columns["FechaNacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // AutoSize por defecto
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            // Anchas con Fill
            void Fill(string name, int weight = 200, int min = 150)
            {
                if (!grid.Columns.Contains(name)) return;
                var c = grid.Columns[name];
                c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                c.FillWeight = weight;
                c.MinimumWidth = min;
            }
            Fill("Centro", 160, 150);
            Fill("Puesto", 160, 150);
            Fill("DescripcionPuesto", 260, 220);
            Fill("CentroSupervisado", 200, 160);

            // Alineaciones a la derecha
            void Right(string name)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
            }
            Right("EmpleadoID");
            Right("CentroTrabajoID");
            Right("PuestoID");
        }

        // -------- Helpers RFC --------
        private static string SafeStr(DataRow r, string col)
        {
            object v = r[col];
            return v == DBNull.Value ? "" : v.ToString();
        }

        private static string GenerarRFC(string nombre, string apPat, string apMat, DateTime fecha)
        {
            string n = Limpia(nombre);
            string p = Limpia(apPat);
            string m = Limpia(apMat);

            char c1 = p.Length > 0 ? p[0] : 'X';

            char c2 = 'X';
            for (int i = 1; i < p.Length; i++)
            {
                char ch = p[i];
                if (ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U')
                {
                    c2 = ch;
                    break;
                }
            }

            char c3 = m.Length > 0 ? m[0] : 'X';
            char c4 = n.Length > 0 ? n[0] : 'X';

            string f = fecha.ToString("yyMMdd");
            return $"{c1}{c2}{c3}{c4}{f}XXX";
        }

        private static string Limpia(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            s = s.Trim().ToUpperInvariant();

            s = s
                .Replace("Á", "A").Replace("É", "E").Replace("Í", "I")
                .Replace("Ó", "O").Replace("Ú", "U").Replace("Ü", "U")
                .Replace("Ñ", "N");

            var sb = new StringBuilder(s.Length);
            foreach (var ch in s)
                if (ch >= 'A' && ch <= 'Z') sb.Append(ch);

            return sb.ToString();
        }
    }
}
