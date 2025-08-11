using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEmpleadosKamil
{
    public class FrmPuestoAlta : Form
    {
        private readonly string _cs;
        TextBox txtNombre, txtDescripcion;
        Button btnGuardar, btnCancelar;

        public FrmPuestoAlta(string cs)
        {
            _cs = cs;
            Text = "Alta de Puesto";
            StartPosition = FormStartPosition.CenterParent;
            Width = 520; Height = 260;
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

            txtNombre = new TextBox(); Row("Nombre *", txtNombre);
            txtDescripcion = new TextBox(); Row("Descripción", txtDescripcion);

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
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("El nombre es obligatorio."); return; }

            using (SqlConnection cn = new SqlConnection(_cs))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Puesto (Nombre, Descripcion) VALUES (@nom,@des);", cn))
            {
                cmd.Parameters.AddWithValue("@nom", txtNombre.Text.Trim());
                object des = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? (object)DBNull.Value : txtDescripcion.Text.Trim();
                cmd.Parameters.AddWithValue("@des", des);
                cn.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Puesto guardado.");
            Close();
        }
    }
}
