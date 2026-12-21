using System.Windows.Forms;

namespace UiKit
{
    public static class Ui
    {
        public static T Add<T>(Control parent, T c, int x, int y, int w = 160) where T : Control
        {
            c.SetBounds(x, y, w, 27);
            parent.Controls.Add(c);
            return c;
        }
        public static void Label(Control p, string text, int x, int y) =>
            Add(p, new Label { Text = text }, x, y + 4, 90);
        public static ComboBox Combo() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        public static Button Button(string text) => new Button { Text = text };

        public static DataGridView Grid(Control p, int y, int h)
        {
            var g = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            g.SetBounds(10, y, 660, h);
            g.DataBindingComplete += (s, e) =>   // Id sütunlarını gizlədir
            {
                foreach (DataGridViewColumn col in g.Columns)
                    if (col.Name.EndsWith("Id")) col.Visible = false;
            };
            p.Controls.Add(g);
            return g;
        }
    }
}