using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEmpleadosKamil
{
    public class FrmCentrosLista : Form
    {
        private readonly string _cs;
        DataGridView grid;

        public FrmCentrosLista(string cs)
        {
            _cs = cs;
            Text = "Centros";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800; Height = 500;
            BuildUi();
            Load += new EventHandler(FrmCentrosLista_Load);
        }

        private void FrmCentrosLista_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        private void BuildUi()
        {
            FlowLayoutPanel barra = new FlowLayoutPanel();
            barra.Dock = DockStyle.Top; barra.Height = 44; barra.Padding = new Padding(10, 8, 0, 8);
            Button btnRefrescar = new Button(); btnRefrescar.Text = "Refrescar"; btnRefrescar.Width = 100;
            btnRefrescar.Click += delegate { Cargar(); };
            barra.Controls.Add(btnRefrescar);
            Controls.Add(barra);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grid.CellContentClick += new DataGridViewCellEventHandler(Grid_CellContentClick);
            Controls.Add(grid);
        }

        private void Cargar()
        {
            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT CentroID, NombreCentro, Ciudad FROM dbo.Centro ORDER BY CentroID", cn))
            {
                DataTable dt = new DataTable(); da.Fill(dt);
                grid.DataSource = dt;
                EnsureDeleteColumn();
                FixHeader();
            }
        }

        private void EnsureDeleteColumn()
        {
            if (!grid.Columns.Contains("colDel"))
            {
                DataGridViewButtonColumn c = new DataGridViewButtonColumn();
                c.Name = "colDel"; c.HeaderText = "Eliminar"; c.Text = "Eliminar";
                c.UseColumnTextForButtonValue = true; c.Width = 70;
                c.DisplayIndex = 0; grid.Columns.Insert(0, c);
            }
        }

        private void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name != "colDel") return;

            string id = Convert.ToString(grid.Rows[e.RowIndex].Cells["CentroID"].Value);
            if (MessageBox.Show("¿Eliminar centro " + id + "?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection cn = new SqlConnection(_cs))
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Centro WHERE CentroID=@id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cn.Open(); cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("No se pudo eliminar (en uso por Empleados). " + ex.Message);
                }
                Cargar();
            }
        }

        private void FixHeader()
        {
            grid.EnableHeadersVisualStyles = false;
            DataGridViewCellStyle s = grid.ColumnHeadersDefaultCellStyle;
            s.BackColor = SystemColors.Control;
            s.ForeColor = SystemColors.ControlText;
            s.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }
    }
}

