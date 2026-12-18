using System.Drawing.Printing;
namespace SIGCA;

// Vista previa e impresión del contenido de una tabla (DataGridView).
public static class Impresion
{
    public static void Imprimir(IWin32Window dueno, string titulo, DataGridView grid)
    {
        var cols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
        if (cols.Count == 0 || grid.Rows.Count == 0) { MessageBox.Show("No hay datos para imprimir.", "SIGCA"); return; }
        int fila = 0;
        var doc = new PrintDocument();
        doc.DefaultPageSettings.Landscape = true;
        doc.BeginPrint += (_, _) => fila = 0;
        doc.PrintPage += (_, e) =>
        {
            var g = e.Graphics!; var m = e.MarginBounds; float y = m.Top;
            using var fT = new Font("Segoe UI", 14, FontStyle.Bold);
            using var fH = new Font("Segoe UI", 9, FontStyle.Bold);
            using var fC = new Font("Segoe UI", 9);
            g.DrawString("SIGCA - " + titulo, fT, Brushes.Black, m.Left, y); y += fT.Height + 2;
            g.DrawString("Impreso: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fC, Brushes.Gray, m.Left, y); y += fC.Height + 10;
            float total = cols.Sum(c => (float)c.Width);
            var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            float rowH = fC.Height + 6;
            void Linea(Func<DataGridViewColumn, string> texto, Font f, Brush fondo)
            {
                float x = m.Left;
                foreach (var c in cols)
                {
                    float w = m.Width * c.Width / total;
                    g.FillRectangle(fondo, x, y, w, rowH);
                    g.DrawRectangle(Pens.Gray, x, y, w, rowH);
                    g.DrawString(texto(c), f, Brushes.Black, new RectangleF(x + 2, y + 3, w - 4, rowH - 3), sf);
                    x += w;
                }
                y += rowH;
            }
            Linea(c => c.HeaderText, fH, Brushes.LightGray);
            while (fila < grid.Rows.Count)
            {
                if (y + rowH > m.Bottom) { e.HasMorePages = true; return; }
                var r = grid.Rows[fila];
                Linea(c => Convert.ToString(r.Cells[c.Index].FormattedValue) ?? "", fC, Brushes.White);
                fila++;
            }
            e.HasMorePages = false;
        };
        using var dlg = new PrintPreviewDialog { Document = doc, WindowState = FormWindowState.Maximized };
        dlg.ShowDialog(dueno);
    }
}
