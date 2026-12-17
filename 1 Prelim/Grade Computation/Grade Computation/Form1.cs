using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grade_Computation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            int quiz = int.Parse(txtQuiz.Text);
            int project = int.Parse(txtProject.Text);
            int exam = int.Parse(txtExam.Text);

            decimal quizzes = quiz * 0.3m;
            decimal projects = project * 0.3m;
            decimal exams = exam * 0.4m;
            decimal average = (quizzes + projects + exams);

            lblTotal.Text = average.ToString("F2");
        }
    }
}
