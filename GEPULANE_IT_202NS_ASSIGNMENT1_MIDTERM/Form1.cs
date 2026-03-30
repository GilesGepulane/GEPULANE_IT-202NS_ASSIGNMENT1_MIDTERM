using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GEPULANE_IT_202NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            for (int i = 1; i <= 48; i++)
            {
                TextBox tb = this.Controls.Find($"textBox{i}", true).FirstOrDefault() as TextBox;
                if (tb != null)
                {
                    tb.TextChanged += TextBox_Validated;
                }
            }
        }

        private void TextBox_Validated(object sender, EventArgs e)
        {
            if (sender is TextBox tb)
            {
                if (!string.IsNullOrWhiteSpace(tb.Text))
                {
                    if (!double.TryParse(tb.Text, out double value) || value < 0 || value > 100)
                    {
                        MessageBox.Show(
                            "Please enter a number between 0 and 100.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        tb.Clear();
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 48; i++)
            {
                // Case sensitivity: Find uses "ControlName", and type check is TextBox
                Control[] found = this.Controls.Find("textbox" + i, true);
                if (found.Length > 0 && found[0] is TextBox)
                {
                    // Cast to TextBox, not textbox
                    ((TextBox)found[0]).Clear();
                }
            }

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            double prelim_ass1, prelim_ass2, prelim_sw1, prelim_sw2, prelim_recitation1, prelim_recitation2;
            double prelim_lab1, prelim_lab2, prelim_lab3, prelim_lab4;
            double prelim_q1, prelim_q2, prelim_q3;
            double prelim_lab_exam1, prelim_lab_exam2;
            double prelim_exam;

            double midterm_ass1, midterm_ass2, midterm_sw1, midterm_sw2, midterm_recitation1, midterm_recitation2;
            double midterm_lab1, midterm_lab2, midterm_lab3, midterm_lab4;
            double midterm_q1, midterm_q2, midterm_q3;
            double midterm_lab_exam1, midterm_lab_exam2;
            double midterm_exam;

            double finals_ass1, finals_ass2, finals_sw1, finals_sw2, finals_recitation1, finals_recitation2;
            double finals_lab1, finals_lab2, finals_lab3, finals_lab4;
            double finals_q1, finals_q2, finals_q3;
            double finals_presentation, finals_manuscript;
            double finals_exam;

            //prelim
            double.TryParse(textBox1.Text, out prelim_ass1);
            double.TryParse(textBox2.Text, out prelim_ass2);
            double.TryParse(textBox3.Text, out prelim_sw1);
            double.TryParse(textBox4.Text, out prelim_sw2);
            double.TryParse(textBox5.Text, out prelim_recitation1);
            double.TryParse(textBox6.Text, out prelim_recitation2);

            double.TryParse(textBox7.Text, out prelim_lab1);
            double.TryParse(textBox8.Text, out prelim_lab2);
            double.TryParse(textBox9.Text, out prelim_lab3);
            double.TryParse(textBox10.Text, out prelim_lab4);

            double.TryParse(textBox11.Text, out prelim_q1);
            double.TryParse(textBox12.Text, out prelim_q2);
            double.TryParse(textBox13.Text, out prelim_q3);

            double.TryParse(textBox14.Text, out prelim_lab_exam1);
            double.TryParse(textBox15.Text, out prelim_lab_exam2);

            double.TryParse(textBox16.Text, out prelim_exam);

            ////midterm
            double.TryParse(textBox17.Text, out midterm_ass1);
            double.TryParse(textBox18.Text, out midterm_ass2);
            double.TryParse(textBox19.Text, out midterm_sw1);
            double.TryParse(textBox20.Text, out midterm_sw2);
            double.TryParse(textBox21.Text, out midterm_recitation1);
            double.TryParse(textBox22.Text, out midterm_recitation2);

            double.TryParse(textBox23.Text, out midterm_lab1);
            double.TryParse(textBox24.Text, out midterm_lab2);
            double.TryParse(textBox25.Text, out midterm_lab3);
            double.TryParse(textBox26.Text, out midterm_lab4);

            double.TryParse(textBox27.Text, out midterm_q1);
            double.TryParse(textBox28.Text, out midterm_q2);
            double.TryParse(textBox29.Text, out midterm_q3);

            double.TryParse(textBox30.Text, out midterm_lab_exam1);
            double.TryParse(textBox31.Text, out midterm_lab_exam2);

            double.TryParse(textBox32.Text, out midterm_exam);

            //finals
            double.TryParse(textBox33.Text, out finals_ass1);
            double.TryParse(textBox34.Text, out finals_ass2);
            double.TryParse(textBox35.Text, out finals_sw1);
            double.TryParse(textBox36.Text, out finals_sw2);
            double.TryParse(textBox37.Text, out finals_recitation1);
            double.TryParse(textBox38.Text, out finals_recitation2);

            double.TryParse(textBox39.Text, out finals_lab1);
            double.TryParse(textBox40.Text, out finals_lab2);
            double.TryParse(textBox41.Text, out finals_lab3);
            double.TryParse(textBox42.Text, out finals_lab4);

            double.TryParse(textBox43.Text, out finals_q1);
            double.TryParse(textBox44.Text, out finals_q2);
            double.TryParse(textBox45.Text, out finals_q3);

            double.TryParse(textBox46.Text, out finals_presentation);
            double.TryParse(textBox47.Text, out finals_manuscript);

            double.TryParse(textBox48.Text, out finals_exam);



            //prelim
            double[] prelim_class_performance = { prelim_ass1, prelim_ass2, prelim_sw1, prelim_sw2, prelim_recitation1, prelim_recitation2 };
            double prelim_class_performance_total = 0;
            for (int i = 0; i < prelim_class_performance.Length; i++)
            {
                prelim_class_performance[i] = (prelim_class_performance[i] / 100 * 60 + 40);
                prelim_class_performance_total += prelim_class_performance[i];
            }
            prelim_class_performance_total /= prelim_class_performance.Length;

            double[] prelim_lab_exercise = { prelim_lab1, prelim_lab2, prelim_lab3, prelim_lab4 };
            double prelim_lab_exercise_total = 0;
            for (int i = 0; i < prelim_lab_exercise.Length; i++)
            {
                prelim_lab_exercise[i] = (prelim_lab_exercise[i] / 100 * 60 + 40);
                prelim_lab_exercise_total += prelim_lab_exercise[i];
            }
            prelim_lab_exercise_total /= prelim_lab_exercise.Length;

            double[] prelim_quizzes = { prelim_q1, prelim_q2, prelim_q3 };
            double prelim_quizzes_total = 0;
            for (int i = 0; i < prelim_quizzes.Length; i++)
            {
                prelim_quizzes[i] = (prelim_quizzes[i] / 100 * 60 + 40);
                prelim_quizzes_total += prelim_quizzes[i];
            }
            prelim_quizzes_total /= prelim_quizzes.Length;

            double[] prelim_lab_exam = { prelim_lab_exam1, prelim_lab_exam2 };
            double prelim_lab_exam_total = 0;
            for (int i = 0; i < prelim_lab_exam.Length; i++)
            {
                prelim_lab_exam[i] = (prelim_lab_exam[i] / 100 * 60 + 40);
                prelim_lab_exam_total += prelim_lab_exam[i];
            }
            prelim_lab_exam_total /= prelim_lab_exam.Length;

            double prelim_exam_score = prelim_exam / 100 * 60 + 40;

            double prelim_total = (prelim_class_performance_total * 0.1) +
                                  (prelim_lab_exercise_total * 0.1) +
                                  (prelim_quizzes_total * 0.2) +
                                  (prelim_lab_exam_total * 0.2) +
                                  (prelim_exam_score * 0.4);

            //midterm
            double[] midterm_class_performance = { midterm_ass1, midterm_ass2, midterm_sw1, midterm_sw2, midterm_recitation1, midterm_recitation2 };
            double midterm_class_performance_total = 0;
            for (int i = 0; i < midterm_class_performance.Length; i++)
            {
                midterm_class_performance[i] = (midterm_class_performance[i] / 100 * 60 + 40);
                midterm_class_performance_total += midterm_class_performance[i];
            }
            midterm_class_performance_total /= midterm_class_performance.Length;

            double[] midterm_lab_exercise = { midterm_lab1, midterm_lab2, midterm_lab3, midterm_lab4 };
            double midterm_lab_exercise_total = 0;
            for (int i = 0; i < midterm_lab_exercise.Length; i++)
            {
                midterm_lab_exercise[i] = (midterm_lab_exercise[i] / 100 * 60 + 40);
                midterm_lab_exercise_total += midterm_lab_exercise[i];
            }
            midterm_lab_exercise_total /= midterm_lab_exercise.Length;

            double[] midterm_quizzes = { midterm_q1, midterm_q2, midterm_q3 };
            double midterm_quizzes_total = 0;
            for (int i = 0; i < midterm_quizzes.Length; i++)
            {
                midterm_quizzes[i] = (midterm_quizzes[i] / 100 * 60 + 40);
                midterm_quizzes_total += midterm_quizzes[i];
            }
            midterm_quizzes_total /= midterm_quizzes.Length;

            double[] midterm_lab_exam = { midterm_lab_exam1, midterm_lab_exam2 };
            double midterm_lab_exam_total = 0;
            for (int i = 0; i < midterm_lab_exam.Length; i++)
            {
                midterm_lab_exam[i] = (midterm_lab_exam[i] / 100 * 60 + 40);
                midterm_lab_exam_total += midterm_lab_exam[i];
            }
            midterm_lab_exam_total /= midterm_lab_exam.Length;

            double midterm_exam_score = midterm_exam / 100 * 60 + 40;

            double midterm_total = (midterm_class_performance_total * 0.1) +
                                   (midterm_lab_exercise_total * 0.1) +
                                   (midterm_quizzes_total * 0.2) +
                                   (midterm_lab_exam_total * 0.2) +
                                   (midterm_exam_score * 0.4);

            //finals
            double[] finals_class_performance = { finals_ass1, finals_ass2, finals_sw1, finals_sw2, finals_recitation1, finals_recitation2 };
            double finals_class_performance_total = 0;
            for (int i = 0; i < finals_class_performance.Length; i++)
            {
                finals_class_performance[i] = (finals_class_performance[i] / 100 * 60 + 40);
                finals_class_performance_total += finals_class_performance[i];
            }
            finals_class_performance_total /= finals_class_performance.Length;

            double[] finals_lab_exercise = { finals_lab1, finals_lab2, finals_lab3, finals_lab4 };
            double finals_lab_exercise_total = 0;
            for (int i = 0; i < finals_lab_exercise.Length; i++)
            {
                finals_lab_exercise[i] = (finals_lab_exercise[i] / 100 * 60 + 40);
                finals_lab_exercise_total += finals_lab_exercise[i];
            }
            finals_lab_exercise_total /= finals_lab_exercise.Length;

            double[] finals_quizzes = { finals_q1, finals_q2, finals_q3 };
            double finals_quizzes_total = 0;
            for (int i = 0; i < finals_quizzes.Length; i++)
            {
                finals_quizzes[i] = (finals_quizzes[i] / 100 * 60 + 40);
                finals_quizzes_total += finals_quizzes[i];
            }
            finals_quizzes_total /= finals_quizzes.Length;

            double[] finals_project = { finals_presentation, finals_manuscript };
            double finals_project_total = 0;
            for (int i = 0; i < finals_project.Length; i++)
            {
                finals_project[i] = (finals_project[i] / 100 * 60 + 40);
                finals_project_total += finals_project[i];
            }
            finals_project_total /= finals_project.Length;

            double finals_exam_score = finals_exam / 100 * 60 + 40;

            double finals_total = (finals_class_performance_total * 0.05) +
                                  (finals_lab_exercise_total * 0.1) +
                                  (finals_quizzes_total * 0.2) +
                                  (finals_project_total * 0.25) +
                                  (finals_exam_score * 0.4);

            double main_total;
            main_total = (prelim_total * 0.33) + (midterm_total * 0.33) + (finals_total * 0.34);

            MessageBox.Show(
                "=== PRELIM ===" + Environment.NewLine +
                "Class Perf: " + prelim_class_performance_total.ToString("F2") + Environment.NewLine +
                "Lab Ex: " + prelim_lab_exercise_total.ToString("F2") + Environment.NewLine +
                "Quizzes: " + prelim_quizzes_total.ToString("F2") + Environment.NewLine +
                "Lab Exam: " + prelim_lab_exam_total.ToString("F2") + Environment.NewLine +
                "Exam: " + prelim_exam_score.ToString("F2") + Environment.NewLine +
                "Total: " + prelim_total.ToString("F2") + Environment.NewLine +

                "\n=== MIDTERM ===" + Environment.NewLine +
                "Class Perf: " + midterm_class_performance_total.ToString("F2") + Environment.NewLine +
                "Lab Ex: " + midterm_lab_exercise_total.ToString("F2") + Environment.NewLine +
                "Quizzes: " + midterm_quizzes_total.ToString("F2") + Environment.NewLine +
                "Lab Exam: " + midterm_lab_exam_total.ToString("F2") + Environment.NewLine +
                "Exam: " + midterm_exam_score.ToString("F2") + Environment.NewLine +
                "Total: " + midterm_total.ToString("F2") + Environment.NewLine +

                "\n=== FINALS ===" + Environment.NewLine +
                "Class Perf: " + finals_class_performance_total.ToString("F2") + Environment.NewLine +
                "Lab Ex: " + finals_lab_exercise_total.ToString("F2") + Environment.NewLine +
                "Quizzes: " + finals_quizzes_total.ToString("F2") + Environment.NewLine +
                "Project: " + finals_project_total.ToString("F2") + Environment.NewLine +
                "Exam: " + finals_exam_score.ToString("F2") + Environment.NewLine +
                "Total: " + finals_total.ToString("F2") + Environment.NewLine +

                "\n========================" + Environment.NewLine +
                "FINAL GRADE: " + main_total.ToString("F2"),
                "Full Grade Breakdown",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );


        }

        private void groupBox2_Enter_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}


