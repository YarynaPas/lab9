using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Клас, який одночасно описує транзистор і виступає як "бібліотека" транзисторів з індексатором
        public class CaseTransistors
        {
            // Публічні властивості одного транзистора
            public string TransType { get; set; }       // тип транзистора
            public string TransName { get; set; }       // назва транзистора
            public string TransModelName { get; set; }  // назва математичної моделі

            // Масив для зберігання правильних префіксів імен транзисторів
            private TransPrefixName[] _prefixes;

            // Масив транзисторів, який ми індексуємо
            private CaseTransistors[] _transistors;

            // Кількість елементів у бібліотеці
            public int Length { get; private set; }

            // Код помилки:
            // 0 - все добре
            // 1 - поганий індекс
            // 2 - поганий префікс імені
            public int ErrorKod { get; private set; }

            // Структура для опису префікса і його тексту
            private struct TransPrefixName
            {
                public string PrefixName;
                public string PrefixText;
            }

            // Конструктор: створюємо масив заданого розміру і заповнюємо довідник префіксів
            public CaseTransistors(int size, string type, string tname, string modelName)
            {
                _transistors = new CaseTransistors[size];
                Length = size;
                TransType = type;
                TransName = tname;
                TransModelName = modelName;

                SetPrefixName();
            }

            // Перевизначений ToString для красивого виводу про один транзистор
            public override string ToString()
            {
                return $"Транзистор {TransName}; Тип: {TransType}; Модель: {TransModelName}";
            }

            // Заповнення довідника правильних префіксів
            private void SetPrefixName()
            {
                _prefixes = new TransPrefixName[14];

                _prefixes[0].PrefixName = "AC"; _prefixes[0].PrefixText = "Germanium small-signal AF";
                _prefixes[1].PrefixName = "AD"; _prefixes[1].PrefixText = "Germanium AF power";
                _prefixes[2].PrefixName = "AF"; _prefixes[2].PrefixText = "Germanium small-signal RF";
                _prefixes[3].PrefixName = "AL"; _prefixes[3].PrefixText = "Germanium RF power";
                _prefixes[4].PrefixName = "AS"; _prefixes[4].PrefixText = "Germanium switching";
                _prefixes[5].PrefixName = "AU"; _prefixes[5].PrefixText = "Germanium power switching";
                _prefixes[6].PrefixName = "BC"; _prefixes[6].PrefixText = "Silicon small-signal";
                _prefixes[7].PrefixName = "BD"; _prefixes[7].PrefixText = "Silicon power";
                _prefixes[8].PrefixName = "BF"; _prefixes[8].PrefixText = "Silicon RF / HF";
                _prefixes[9].PrefixName = "BS"; _prefixes[9].PrefixText = "Silicon switching";
                _prefixes[10].PrefixName = "BL"; _prefixes[10].PrefixText = "Silicon HF high power";
                _prefixes[11].PrefixName = "BU"; _prefixes[11].PrefixText = "Silicon high voltage";
                _prefixes[12].PrefixName = "CF"; _prefixes[12].PrefixText = "GaAs small-signal";
                _prefixes[13].PrefixName = "CL"; _prefixes[13].PrefixText = "GaAs microwave power";
            }

            // Перевірка правильності префікса (2 перші символи імені)
            private bool OkPrefixName(string prefix)
            {
                for (int i = 0; i < _prefixes.Length; i++)
                {
                    if (_prefixes[i].PrefixName == prefix)
                        return true;
                }
                return false;
            }

            // Перевірка правильності індексу
            private bool OkIndex(int i)
            {
                return i >= 0 && i < Length;
            }

            // Індексатор по масиву _transistors
            public CaseTransistors this[int index]
            {
                get
                {
                    if (OkIndex(index))
                    {
                        ErrorKod = 0;
                        return _transistors[index];
                    }
                    ErrorKod = 1;
                    return null;
                }
                set
                {
                    // Перевірка індексу
                    if (!OkIndex(index))
                    {
                        ErrorKod = 1;
                        return;
                    }

                    if (value == null || string.IsNullOrEmpty(value.TransName) || value.TransName.Length < 2)
                    {
                        ErrorKod = 2;
                        return;
                    }

                    // Перевіряємо префікс (перші 2 символи імені транзистора)
                    string prefix = value.TransName.Substring(0, 2);
                    if (!OkPrefixName(prefix))
                    {
                        ErrorKod = 2;
                        return;
                    }

                    // Якщо все добре — записуємо транзистор у масив
                    _transistors[index] = value;
                    ErrorKod = 0;
                }
            }
        }

        // Обробник кнопки
        private void button1_Click(object sender, EventArgs e)
        {
            // Основна "бібліотека" на 5 транзисторів
            CaseTransistors myLib = new CaseTransistors(5, "Bipolar", "AC126", "Ebers-Moll");

            // Окремі транзистори (екземпляри), які будемо пробувати додавати в myLib
            CaseTransistors tr1 = new CaseTransistors(1, "Field-effect", "AC126", "Gummel-Poon");
            CaseTransistors tr2 = new CaseTransistors(1, "Field-effect", "AD133", "Gummel-Poon");
            CaseTransistors tr3 = new CaseTransistors(1, "Schottky", "BD139", "Gummel-Poon");
            CaseTransistors tr4 = new CaseTransistors(1, "Avalanche", "OO117", "Ebers-Moll"); // неправильний префікс
            CaseTransistors tr5 = new CaseTransistors(1, "Darlington", "BLW34", "Ebers-Moll");
            CaseTransistors tr6 = new CaseTransistors(1, "Photo", "BU508", "Ebers-Moll");
            CaseTransistors tr7 = new CaseTransistors(1, "Bipolar", "CLY10", "Ebers-Moll");

            string sMessage = "";

            // Додаємо через індексатор і після кожної операції перевіряємо ErrorKod
            myLib[0] = tr1;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n1 Транзистор НЕ додано {tr1.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n1 Транзистор додано {tr1.TransName}";

            myLib[1] = tr2;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n2 Транзистор НЕ додано {tr2.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n2 Транзистор додано {tr2.TransName}";

            myLib[2] = tr3;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n3 Транзистор НЕ додано {tr3.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n3 Транзистор додано {tr3.TransName}";

            myLib[3] = tr4;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n4 Транзистор НЕ додано {tr4.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n4 Транзистор додано {tr4.TransName}";

            myLib[4] = tr5;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n5 Транзистор НЕ додано {tr5.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n5 Транзистор додано {tr5.TransName}";

            // Спроба вийти за межі (індекс 5 при розмірі 5) — очікувана помилка індексу
            myLib[5] = tr6;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n6 Транзистор НЕ додано {tr6.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n6 Транзистор додано {tr6.TransName}";

            myLib[6] = tr7;
            if (myLib.ErrorKod > 0)
                sMessage += $"\n7 Транзистор НЕ додано {tr7.TransName}, код помилки - {myLib.ErrorKod}";
            else
                sMessage += $"\n7 Транзистор додано {tr7.TransName}";

            // Виводимо протокол роботи у верхню мітку
            label1.Text = sMessage;

            // Формуємо інформацію про ті транзистори, які реально записались у масив
            string listMessage = "";
            for (int i = 0; i < myLib.Length; i++)
            {
                if (myLib[i] != null)
                    listMessage += "\n" + myLib[i].ToString();
            }

            label2.Text = listMessage;
        }
    }
}
