using System.Drawing;
using System.Windows.Forms;

namespace GradesApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            Text = "Qiymət idarəetməsi";
            ClientSize = new Size(690, 450);
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var p1 = new TabPage("Qiymətlər");
            var p2 = new TabPage("Fənlər");
            tabs.TabPages.AddRange(new[] { p1, p2 });
            Controls.Add(tabs);

            BuildGrades(p1);
            BuildCourses(p2);
            Load += (s, e) => { LoadStudents(); LoadCourses(); LoadGrades(); };
        }

        static int? SelectedId(DataGridView g) => g.CurrentRow?.Cells["Id"].Value as int?;

        private void InitializeComponent()
        {

        }
    }
}