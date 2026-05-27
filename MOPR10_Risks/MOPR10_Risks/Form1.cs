namespace MOPR10_Risks
{
    public partial class Form1 : Form
    {
        // 2 состояния среды (Тип I, Тип II) и 3 решения (D1, D2, D3)
        double[,] myArr = new double[2, 3]; // Матрица выигрышей/проигрышей
        double[] myArr1 = new double[2];    // Количество урн каждого типа
        double[] myArr2 = new double[2];    // Рассчитанные вероятности типов урн
        double[] myArr3 = new double[3];    // Ожидаемая полезность (критерий Байеса) для D1, D2, D3

        public Form1()
        {
            InitializeComponent();
            GenArray(); // Заполняем начальными данными задачи

            // Настройка таблицы
            dataGridViewPareto.RowCount = 4; // 3 решения + 1 строка для количества
            dataGridViewPareto.Rows[0].Cells[0].Value = "D1 (Назвать Тип I)";
            dataGridViewPareto.Rows[1].Cells[0].Value = "D2 (Назвать Тип II)";
            dataGridViewPareto.Rows[2].Cells[0].Value = "D3 (Отказ от игры)";
            dataGridViewPareto.Rows[3].Cells[0].Value = "Количество урн";

            ShowArray();
        }

        public void GenArray() // Инициализация данных по условию задачи
        {
            // Строка D1: Выигрыш $750 при Типе I, проигрыш -$300 при Типе II
            myArr[0, 0] = 750.0;
            myArr[1, 0] = -300.0;

            // Строка D2: Проигрыш -$350 при Типе I, выигрыш $700 при Типе II
            myArr[0, 1] = -350.0;
            myArr[1, 1] = 700.0;

            // Строка D3: Отказ от игры (в обоих случаях 0)
            myArr[0, 2] = 0.0;
            myArr[1, 2] = 0.0;

            // Количество урн
            myArr1[0] = 25.0; // Тип I
            myArr1[1] = 35.0; // Тип II
        }

        public void ShowArray() // Вывод данных в таблицу DataGridView
        {
            dataGridViewPareto.RowCount = 4;
            if (dataGridViewPareto.ColumnCount < 4) dataGridViewPareto.ColumnCount = 4;

            // Заполнение матрицы выигрышей (строки 0, 1, 2; столбцы 1, 2)
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    dataGridViewPareto.Rows[i].Cells[j + 1].Value = myArr[j, i];
                }
            }
            // Заполнение количества урн (строка 3; столбцы 1, 2)
            for (int i = 0; i < 2; i++)
            {
                dataGridViewPareto.Rows[3].Cells[i + 1].Value = myArr1[i];
            }
        }

        public void ReadArray() // Чтение измененных пользователем данных из таблицы
        {
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        myArr[j, i] = Convert.ToDouble(dataGridViewPareto.Rows[i].Cells[j + 1].Value);
                    }
                }
                for (int i = 0; i < 2; i++)
                {
                    myArr1[i] = Convert.ToDouble(dataGridViewPareto.Rows[3].Cells[i + 1].Value);
                }
                MessageBox.Show("Данные успешно обновлены из таблицы!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при считывании данных. Проверьте правильность ввода чисел.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button_Pareto_Click(object sender, EventArgs e) // Кнопка "Вычислить"
        {
            // Очищаем массив ожидаемой полезности перед каждым расчетом, чтобы данные не суммировались
            Array.Clear(myArr3, 0, myArr3.Length);

            label3.Text = ""; // Сюда выведем лучшее решение
            label4.Text = ""; // Сюда выведем худшее решение

            double totalUrns = myArr1[0] + myArr1[1]; // Общее количество урн (60)

            if (totalUrns <= 0)
            {
                MessageBox.Show("Общее количество урн должно быть больше 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Расчет вероятностей состояний среды
            for (int j = 0; j < 2; j++)
            {
                myArr2[j] = myArr1[j] / totalUrns;
            }

            // 2. Расчет ожидаемой полезности (критерий Байеса) для каждого решения
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    myArr3[i] += (myArr[j, i] * myArr2[j]);
                }
            }

            // 3. Вывод результатов расчета в колонку H (Cells[3])
            for (int i = 0; i < 3; i++)
            {
                // Округлим до 2 знаков для красоты отображения
                dataGridViewPareto.Rows[i].Cells[3].Value = Math.Round(myArr3[i], 2);
            }

            // 4. Поиск наилучшего и наихудшего решений
            double min = myArr3[0];
            double max = myArr3[0];
            int bestIndex = 0;
            int worstIndex = 0;

            for (int i = 1; i < 3; i++)
            {
                if (myArr3[i] < min)
                {
                    min = myArr3[i];
                    worstIndex = i;
                }
                if (myArr3[i] > max)
                {
                    max = myArr3[i];
                    bestIndex = i;
                }
            }

            // Массив с понятными названиями альтернатив для вывода в лейблы
            string[] decisionNames = { "D1 (Выбрать Тип I)", "D2 (Выбрать Тип II)", "D3 (Отказ от игры)" };

            // Вывод информации на форму
            label3.Text = $"{decisionNames[bestIndex]} (E = {Math.Round(max, 2)})";
            label4.Text = $"{decisionNames[worstIndex]} (E = {Math.Round(min, 2)})";
        }

        private void ButtonArray_Click(object sender, EventArgs e) // Кнопка "Массив"
        {
            GenArray();
            ShowArray();
        }

        private void Button1_Click(object sender, EventArgs e) // Кнопка "Перезапись массива"
        {
            ReadArray();
        }
    }
}
