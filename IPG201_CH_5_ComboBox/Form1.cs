using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IPG201_CH_5_ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void imageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // إنشاء سطح رسم مباشر على النموذج الحالي
            Graphics myGraphics = base.CreateGraphics();

            // إنشاء قلم أحمر غامق لرسم الحدود (الأشكال المجوفة)
            Pen myPen = new Pen(Color.DarkRed);

            // إنشاء فرشاة حمراء غامقة لتعبئة الأشكال المصمتة
            SolidBrush mySolidBrush = new SolidBrush(Color.DarkRed);

            // مسح منطقة الرسم وتلوينها بالأبيض قبل رسم الشكل الجديد
            myGraphics.Clear(Color.White);

            // اختيار الشكل المراد رسمه حسب رقم العنصر المحدد في القائمة المنسدلة
            switch (imageComboBox.SelectedIndex)
            {
                case 0:
                    // رسم دائرة مفرغة (عرض وارتفاع متساويان 150x150)
                    myGraphics.DrawEllipse(myPen, 50, 50, 150, 150);
                    break;
                case 1:
                    // رسم مربع/مستطيل مفرغ
                    myGraphics.DrawRectangle(myPen, 50, 50, 150, 150);
                    break;
                case 2:
                    // رسم قطع ناقص (شكل بيضوي) مفرغ
                    myGraphics.DrawEllipse(myPen, 50, 85, 150, 115);
                    break;
                case 3:
                    // رسم قطاع دائري (فطيرة) مفرغ من الزاوية 0 بزاوية مسح 45 درجة
                    myGraphics.DrawPie(myPen, 50, 50, 150, 150, 0, 45);
                    break;
                case 4:
                    // رسم دائرة معبأة بالكامل
                    myGraphics.FillEllipse(mySolidBrush, 50, 50, 150, 150);
                    break;
                case 5:
                    // رسم مربع/مستطيل معبأ بالكامل
                    myGraphics.FillRectangle(mySolidBrush, 50, 50, 150, 150);
                    break;
                case 6:
                    // رسم قطع ناقص معبأ بالكامل
                    myGraphics.FillEllipse(mySolidBrush, 50, 85, 150, 115);
                    break;
                case 7:
                    // رسم قطاع دائري (فطيرة) معبأ بالكامل
                    myGraphics.FillPie(mySolidBrush, 50, 50, 150, 150, 0, 45);
                    break;
            }

            // تحرير موارد كائن الرسم بعد الانتهاء لتجنب تسرب الذاكرة
            myGraphics.Dispose();
        }
    }
}