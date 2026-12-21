using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic.Devices;
using UiKit;

namespace GradesApp
{
    public partial class MainForm
    {
        readonly CourseRepository repo = new CourseRepository();
        ComboBox cbSort;
        NumericUpDown numCredits;
        TextBox txtCourse;
        Label lblCount;
        DataGridView dgvCourses;
        Button btnCAdd, btnCUpdate, btnCDelete;

        void BuildCourses(TabPage p)
        {
            Ui.Label(p, "Fənn adı:", 10, 10); txtCourse = Ui.Add(p, new TextBox(), 100, 10, 200);
            Ui.Label(p, "Kredit:", 320, 10);
            numCredits = Ui.Add(p, new NumericUpDown { Minimum = 1, Maximum = 30 }, 410, 10, 80);
            btnCAdd = Ui.Add(p, Ui.Button("Əlavə et"), 100, 45, 100);
            btnCUpdate = Ui.Add(p, Ui.Button("Yenilə"), 210, 45, 100);
            btnCDelete = Ui.Add(p, Ui.Button("Sil"), 320, 45, 100);
            Ui.Label(p, "Sıralama:", 10, 80); cbSort = Ui.Add(p, Ui.Combo(), 100, 80, 160);
            cbSort.Items.AddRange(new object[] { "Ada görə", "Kreditə görə" });
            cbSort.SelectedIndex = 0;
            lblCount = Ui.Add(p, new Label(), 320, 84, 200);
            dgvCourses = Ui.Grid(p, 115, 290);

            cbSort.SelectedIndexChanged += (s, e) => LoadCourses();
            btnCAdd.Click += (s, e) => SaveCourse(false);
            btnCUpdate.Click += (s, e) => SaveCourse(true);
            btnCDelete.Click += (s, e) => DeleteCourse();
            dgvCourses.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvCourses.Rows[e.RowIndex];
                txtCourse.Text = (string)r.Cells["Fənn"].Value;
                numCredits.Value = (int)r.Cells["Kredit"].Value;
            };
        }

        void LoadCourses()
        {
            var list = repo.GetAll(cbSort.SelectedIndex == 1);
            dgvCourses.DataSource = list.Select(c => new { c.Id, Fənn = c.Name, Kredit = c.Credits }).ToList();
            cbCourse.DisplayMember = "Name";
            cbCourse.ValueMember = "Id";
            cbCourse.DataSource = list;
            lblCount.Text = "Fənn sayı: " + repo.Count();
        }

        void SaveCourse(bool update)
        {
            if (string.IsNullOrWhiteSpace(txtCourse.Text)) { MessageBox.Show("Fənn adını yazın."); return; }
            int? id = SelectedId(dgvCourses);
            if (update && id == null) return;
            var c = new Course { Name = txtCourse.Text.Trim(), Credits = (int)numCredits.Value };
            if (update) { c.Id = id.Value; repo.Update(c); }
            else repo.Add(c);
            LoadCourses();
            LoadGrades();
        }

        void DeleteCourse()
        {
            int? id = SelectedId(dgvCourses);
            if (id == null) return;
            try
            {
                repo.Delete(id.Value);
                LoadCourses();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Bu fənni silmək olmaz: ona aid qiymətlər var. Əvvəlcə həmin qiymətləri silin.");
            }
        }
    }
}