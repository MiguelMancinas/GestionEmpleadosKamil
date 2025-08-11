using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEmpleadosKamil
{
    public class FrmEmpleadoAlta : Form
    {
        private readonly string _cs;

        TextBox txtNombre, txtApPat, txtApMat, txtRFC;
        DateTimePicker dtpFecha;
        ComboBox cboCentro, cboPuesto, cboCentroSup;
        CheckBox chkEsDirectivo, chkCombustible;
        Button btnGuardar, btnCancelar;

        public FrmEmpleadoAlta(string cs)
        {
            _cs = cs;
            Text = "Alta de Empleado";
            StartPosition = FormStartPosition.CenterParent;
            Width = 620; Height = 480;
            BuildUi();
            Load += new EventHandler(FrmEmpleadoAlta_Load);
        }

        private void FrmEmpleadoAlta_Load(object sender, EventArgs e)
        {
            CargaCentros(cboCentro);
            CargaPuestos();
            CargaCentros(cboCentroSup);
            ToggleDirectivo(false);
            RecalcRFC();
        }

        private void BuildUi()
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.ColumnCount = 2;
            table.RowCount = 12;
            table.Padding = new Padding(16);
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            Controls.Add(table);

            Func<string, Label> L = delegate (string t) { return new Label { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9) }; };
            Func<string, Control, Control> AddRow = delegate (string label, Control c)
            {
                table.Controls.Add(L(label), 0, table.RowCount - 1);
                table.Controls.Add(c, 1, table.RowCount - 1);
                table.RowCount++;
                return c;
            };

            txtNombre = new TextBox(); AddRow("Nombre *", txtNombre);
            txtApPat = new TextBox(); AddRow("Apellido Paterno *", txtApPat);
            txtApMat = new TextBox(); AddRow("Apellido Materno", txtApMat);
            dtpFecha = new DateTimePicker(); dtpFecha.Format = DateTimePickerFormat.Short; AddRow("Fecha Nacimiento *", dtpFecha);
            txtRFC = new TextBox(); txtRFC.ReadOnly = true; AddRow("RFC (auto)", txtRFC);

            cboCentro = new ComboBox(); cboCentro.DropDownStyle = ComboBoxStyle.DropDownList; AddRow("Centro *", cboCentro);
            cboPuesto = new ComboBox(); cboPuesto.DropDownStyle = ComboBoxStyle.DropDownList; AddRow("Puesto *", cboPuesto);

            chkEsDirectivo = new CheckBox(); chkEsDirectivo.Text = "Es Directivo";
            table.Controls.Add(new Label(), 0, table.RowCount - 1); table.Controls.Add(chkEsDirectivo, 1, table.RowCount - 1); table.RowCount++;

            cboCentroSup = new ComboBox(); cboCentroSup.DropDownStyle = ComboBoxStyle.DropDownList; AddRow("Centro Supervisado", cboCentroSup);
            chkCombustible = new CheckBox(); chkCombustible.Text = "Prestación de combustible";
            table.Controls.Add(new Label(), 0, table.RowCount - 1); table.Controls.Add(chkCombustible, 1, table.RowCount - 1); table.RowCount++;

            FlowLayoutPanel panelBtns = new FlowLayoutPanel();
            panelBtns.FlowDirection = FlowDirection.RightToLeft; panelBtns.Dock = DockStyle.Fill; panelBtns.Padding = new Padding(0, 12, 0, 0);
            btnGuardar = new Button(); btnGuardar.Text = "Guardar"; btnGuardar.Width = 100;
            btnCancelar = new Button(); btnCancelar.Text = "Cancelar"; btnCancelar.Width = 100;
            panelBtns.Controls.Add(btnGuardar); panelBtns.Controls.Add(btnCancelar);
            table.Controls.Add(new Label(), 0, table.RowCount - 1); table.Controls.Add(panelBtns, 1, table.RowCount - 1);

            chkEsDirectivo.CheckedChanged += delegate { ToggleDirectivo(chkEsDirectivo.Checked); };
            txtNombre.TextChanged += delegate { RecalcRFC(); };
            txtApPat.TextChanged += delegate { RecalcRFC(); };
            txtApMat.TextChanged += delegate { RecalcRFC(); };
            dtpFecha.ValueChanged += delegate { RecalcRFC(); };
            btnCancelar.Click += delegate { Close(); };
            btnGuardar.Click += new EventHandler(btnGuardar_Click);
        }

        private void ToggleDirectivo(bool on)
        {
            cboCentroSup.Enabled = on;
            chkCombustible.Enabled = on;
            if (!on) { cboCentroSup.SelectedIndex = -1; chkCombustible.Checked = false; }
        }

        private void CargaCentros(ComboBox cbo)
        {
            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT CentroID, NombreCentro FROM dbo.Centro ORDER BY CentroID", cn))
            {
                DataTable dt = new DataTable(); da.Fill(dt);
                cbo.DataSource = dt; cbo.DisplayMember = "NombreCentro"; cbo.ValueMember = "CentroID"; cbo.SelectedIndex = -1;
            }
        }

        private void CargaPuestos()
        {
            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT PuestoID, Nombre FROM dbo.Puesto ORDER BY Nombre", cn))
            {
                DataTable dt = new DataTable(); da.Fill(dt);
                cboPuesto.DataSource = dt; cboPuesto.DisplayMember = "Nombre"; cboPuesto.ValueMember = "PuestoID"; cboPuesto.SelectedIndex = -1;
            }
        }

        private static string Limpia(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            s = s.Trim().ToUpperInvariant();
            s = s.Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("Ü", "U").Replace("Ñ", "N");
            string ok = "";
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch >= 'A' && ch <= 'Z') ok += ch;
            }
            return ok;
        }

        private void RecalcRFC()
        {
            string n = Limpia(txtNombre.Text);
            string p = Limpia(txtApPat.Text);
            string m = Limpia(txtApMat.Text);
            DateTime f = dtpFecha.Value;

            char c1 = p.Length > 0 ? p[0] : 'X';
            char c2 = 'X'; for (int i = 1; i < p.Length; i++) { char ch = p[i]; if ("AEIOU".IndexOf(ch) >= 0) { c2 = ch; break; } }
            char c3 = m.Length > 0 ? m[0] : 'X';
            char c4 = n.Length > 0 ? n[0] : 'X';
            txtRFC.Text = string.Format("{0}{1}{2}{3}{4}XXX", c1, c2, c3, c4, f.ToString("yyMMdd"));
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApPat.Text) ||
                cboCentro.SelectedIndex < 0 || cboPuesto.SelectedIndex < 0)
            { MessageBox.Show("Faltan datos obligatorios."); return; }

            int esDir = chkEsDirectivo.Checked ? 1 : 0;
            object centroSup = DBNull.Value, comb = DBNull.Value;
            if (esDir == 1)
            {
                if (cboCentroSup.SelectedIndex < 0) { MessageBox.Show("Seleccione el centro supervisado."); return; }
                centroSup = cboCentroSup.SelectedValue;
                comb = chkCombustible.Checked ? (object)1 : (object)0;
            }

            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.Empleado
(Nombre, ApellidoPaterno, ApellidoMaterno, FechaNacimiento, RFC, CentroTrabajoID, PuestoID, EsDirectivo, CentroSupervisadoID, PrestacionCombustible)
VALUES (@n,@ap,@am,@f,@rfc,@centro,@puesto,@esd,@cs,@comb);", cn))
            {
                cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@ap", txtApPat.Text.Trim());
                cmd.Parameters.AddWithValue("@am", string.IsNullOrWhiteSpace(txtApMat.Text) ? (object)DBNull.Value : txtApMat.Text.Trim());
                cmd.Parameters.AddWithValue("@f", dtpFecha.Value.Date);
                cmd.Parameters.AddWithValue("@rfc", string.IsNullOrWhiteSpace(txtRFC.Text) ? (object)DBNull.Value : txtRFC.Text.Trim());
                cmd.Parameters.AddWithValue("@centro", cboCentro.SelectedValue);
                cmd.Parameters.AddWithValue("@puesto", cboPuesto.SelectedValue);
                cmd.Parameters.AddWithValue("@esd", esDir);
                cmd.Parameters.AddWithValue("@cs", centroSup);
                cmd.Parameters.AddWithValue("@comb", comb);
                cn.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Empleado guardado.");
            Close();
        }
    }
}
