using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using UiKit;

namespace GradesApp
{
    public partial class MainForm
    {
        ComboBox cbStudent, cbCourse;
        NumericUpDown numScore;
        Label lblAvg;
        DataGridView dgvGrades;
        Button btnAdd, btnUpdate, btnDelete;

        void BuildGrades(TabPage p)
        {
            Ui.Label(p, "Tələbə:", 10, 10); cbStudent = Ui.Add(p, Ui.Combo(), 100, 10, 200);
            Ui.Label(p, "Fənn:", 320, 10); cbCourse = Ui.Add(p, Ui.Combo(), 410, 10, 200);
            Ui.Label(p, "Qiymət:", 10, 45); numScore = Ui.Add(p, new NumericUpDown { Maximum = 100 }, 100, 45, 80);
            btnAdd = Ui.Add(p, Ui.Button("Əlavə et"), 200, 45, 100);
            btnUpdate = Ui.Add(p, Ui.Button("Yenilə"), 310, 45, 100);
            btnDelete = Ui.Add(p, Ui.Button("Sil"), 420, 45, 100);
            lblAvg = Ui.Add(p, new Label(), 10, 85, 400);
            dgvGrades = Ui.Grid(p, 115, 290);

            cbStudent.SelectedIndexChanged += (s, e) => ShowAverage();
            btnAdd.Click += (s, e) => SaveGrade(false);
            btnUpdate.Click += (s, e) => SaveGrade(true);
            btnDelete.Click += (s, e) => DeleteGrade();
            dgvGrades.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvGrades.Rows[e.RowIndex];
                cbStudent.SelectedValue = r.Cells["StudentId"].Value;
                cbCourse.SelectedValue = r.Cells["CourseId"].Value;
                numScore.Value = (int)r.Cells["Qiymət"].Value;
            };
        }

        void LoadStudents()
        {
            using (var db = new SchoolContext())
            {
                cbStudent.DisplayMember = "Name";
                cbStudent.ValueMember = "Id";
                cbStudent.DataSource = db.Students.OrderBy(x => x.Name).ToList();
            }
        }

        void LoadGrades()
        {
            using (var db = new SchoolContext())
                dgvGrades.DataSource = db.Grades.Select(g => new
                {
                    g.Id,
                    g.StudentId,
                    g.CourseId,
                    Tələbə = g.Student.Name,
                    Fənn = g.Course.Name,
                    Qiymət = g.Score
                }).ToList();
            ShowAverage();
        }

        void ShowAverage()
        {
            if (!(cbStudent.SelectedValue is int id)) return;
            using (var db = new SchoolContext())
            {
                double? avg = db.Grades.Where(g => g.StudentId == id).Average(g => (double?)g.Score);
                lblAvg.Text = avg == null ? "Qiymət yoxdur" : $"Orta bal: {avg:F2}";
            }
        }

        void SaveGrade(bool update)
        {
            if (!(cbStudent.SelectedValue is int sid) || !(cbCourse.SelectedValue is int cid)) return;
            int? id = SelectedId(dgvGrades);
            if (update && id == null) return;
            using (var db = new SchoolContext())
            {
                var g = update ? db.Grades.Find(id.Value) : db.Grades.Add(new Grade());
                if (g == null) return;
                g.StudentId = sid;
                g.CourseId = cid;
                g.Score = (int)numScore.Value;
                db.SaveChanges();
            }
            LoadGrades();
        }

        void DeleteGrade()
        {
            int? id = SelectedId(dgvGrades);
            if (id == null || MessageBox.Show("Qiymət silinsin?", "Təsdiq",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using (var db = new SchoolContext())
            {
                var g = db.Grades.Find(id.Value);
                if (g != null) { db.Grades.Remove(g); db.SaveChanges(); }
            }
            LoadGrades();
        }
    }
}