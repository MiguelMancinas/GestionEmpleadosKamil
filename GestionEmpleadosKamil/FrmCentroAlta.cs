using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEmpleadosKamil
{
    public class FrmCentroAlta : Form
    {
        private readonly string _cs;
        TextBox txtId, txtNombre, txtCiudad;
        Button btnGuardar, btnCancelar;

        public FrmCentroAlta(string cs)
        {
            _cs = cs;
            Text = "Alta de Centro";
            StartPosition = FormStartPosition.CenterParent;
            Width = 520; Height = 300;
            BuildUi();
        }

        private void BuildUi()
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill; t.ColumnCount = 2; t.Padding = new Padding(16);
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            Controls.Add(t);

            Func<string, Label> L = delegate (string s) { return new Label { Text = s, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9) }; };
            Func<string, Control, Control> Row = delegate (string s, Control c) { t.Controls.Add(L(s), 0, t.RowCount); t.Controls.Add(c, 1, t.RowCount); t.RowCount++; return c; };

            txtId = new TextBox(); Row("CentroID (6) *", txtId);
            txtNombre = new TextBox(); Row("Nombre Centro *", txtNombre);
            txtCiudad = new TextBox(); Row("Ciudad *", txtCiudad);

            FlowLayoutPanel p = new FlowLayoutPanel(); p.FlowDirection = FlowDirection.RightToLeft; p.Dock = DockStyle.Fill; p.Padding = new Padding(0, 12, 0, 0);
            btnGuardar = new Button(); btnGuardar.Text = "Guardar"; btnGuardar.Width = 100;
            btnCancelar = new Button(); btnCancelar.Text = "Cancelar"; btnCancelar.Width = 100;
            p.Controls.Add(btnGuardar); p.Controls.Add(btnCancelar);
            t.Controls.Add(new Label(), 0, t.RowCount);
            t.Controls.Add(p, 1, t.RowCount);

            btnCancelar.Click += delegate { Close(); };
            btnGuardar.Click += new EventHandler(btnGuardar_Click);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Length != 6 || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCiudad.Text))
            { MessageBox.Show("Completa los campos. CentroID debe ser de 6 caracteres."); return; }

            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Centro (CentroID, NombreCentro, Ciudad) VALUES (@id,@nom,@ciu);", cn))
            {
                cmd.Parameters.AddWithValue("@id", txtId.Text.Trim());
                cmd.Parameters.AddWithValue("@nom", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@ciu", txtCiudad.Text.Trim());
                cn.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Centro guardado.");
            Close();
        }
    }
}
