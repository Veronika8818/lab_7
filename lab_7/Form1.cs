using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_7
{
    public partial class Form1 : Form
    {
        public static string sumText = "";
        public static string planText = "";
        public static string newline = "\r\n";

        public Form1()
        {
            InitializeComponent();
        }

        public class Person
        {
            public string Name { get; set; }

            public Person(string name)
            {
                Name = name;
            }

            public virtual string Speak(string text)
            {
                return $"{Name}: {text}";
            }
        }

        public class Dispatcher : Person
        {
            private int aggressionLevel = 0; 

            public Dispatcher(string name) : base(name) { }

            
            public void IncreaseAggression()
            {
                aggressionLevel++;
            }

            
            public virtual string AnswerTime()
            {
                if (aggressionLevel < 2)
                    return Speak("Десять годин.");
                else if (aggressionLevel < 4)
                    return Speak("Десять!");
                else if (aggressionLevel < 6)
                    return Speak("ДЕСЯТЬ!!!");
                else
                    return Speak("ТА ДЕСЯТЬ!!! Я Ж КАЖУ!!!");
            }

            public int GetAggressionLevel()
            {
                return aggressionLevel;
            }
        }

       
        public class Baba : Person
        {
            public Baba(string name) : base(name) { }

            public string AskTime()
            {
                return Speak("Скажіть, пожалуста, скільки годин?");
            }

            public virtual string Mishear(int stage)
            {
                switch (stage)
                {
                    case 1: return Speak("А?");
                    case 2: return Speak("Дев’ять?");
                    case 3: return Speak("Дев’ять чи десять?");
                    case 4: return Speak("Ой, не чує баба...");
                    case 5: return Speak("Без двадцяти десять, да?");
                    default: return Speak("Ой спасібо");
                }
            }
        }

        public class Dialog
        {
            private Baba baba;
            private Dispatcher dispatcher;

            public Dialog(Baba b, Dispatcher d)
            {
                baba = b;
                dispatcher = d;
            }

            public void StartConversation()
            {
                Form1.sumText += baba.AskTime() + Form1.newline;
                Form1.sumText += dispatcher.AnswerTime() + Form1.newline;

               
                for (int i = 1; i <= 6; i++)
                {
                    
                    Form1.sumText += baba.Mishear(i) + Form1.newline;

                   
                    dispatcher.IncreaseAggression();
                    Form1.sumText += dispatcher.AnswerTime() + Form1.newline;

                   
                    if (i == 5)
                    {
                        Form1.sumText += baba.Speak("Ой спасібо") + Form1.newline;
                        break;
                    }
                }

               
                Form1.sumText += dispatcher.Speak("Досвіданія.") + Form1.newline;
            }
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            planText = "План роботи:" + newline;
            planText += "1. Створити об’єкти класів Baba і Dispatcher." + newline;
            planText += "2. Реалізувати у Dispatcher лічильник агресії." + newline;
            planText += "3. На кожне перепитування баби збільшувати рівень агресії." + newline;
            planText += "4. Виводити різні фрази залежно від рівня агресії." + newline;
            planText += "5. Вивести повний діалог у label2." + newline;

            sumText = "Десять чи дев'ять?" + newline;

            Baba baba = new Baba("Баба");
            Dispatcher dispatcher = new Dispatcher("Диспетчер");
            Dialog dialog = new Dialog(baba, dispatcher);

            dialog.StartConversation();

            label1.Text = planText;
            label2.Text = sumText;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}