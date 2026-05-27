namespace MOPR10_Risks
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewPareto = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            buttonArray = new Button();
            button_Array = new Button();
            button_Pareto = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPareto
            // 
            dataGridViewPareto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPareto.Location = new Point(12, 12);
            dataGridViewPareto.Name = "dataGridViewPareto";
            dataGridViewPareto.Size = new Size(695, 235);
            dataGridViewPareto.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 261);
            label1.Name = "label1";
            label1.Size = new Size(258, 15);
            label1.TabIndex = 1;
            label1.Text = "Используя критерий ожидаемой полезности:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 298);
            label2.Name = "label2";
            label2.Size = new Size(253, 15);
            label2.TabIndex = 2;
            label2.Text = "Используя критерий дисперсии полезности:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(278, 261);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 4;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(278, 298);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 3;
            label4.Text = "label4";
            // 
            // buttonArray
            // 
            buttonArray.Location = new Point(613, 253);
            buttonArray.Name = "buttonArray";
            buttonArray.Size = new Size(94, 23);
            buttonArray.TabIndex = 5;
            buttonArray.Text = "Массив";
            buttonArray.UseVisualStyleBackColor = true;
            buttonArray.Click += ButtonArray_Click;
            // 
            // button_Array
            // 
            button_Array.Location = new Point(613, 282);
            button_Array.Name = "button_Array";
            button_Array.Size = new Size(94, 23);
            button_Array.TabIndex = 6;
            button_Array.Text = "Перезапись массива";
            button_Array.UseVisualStyleBackColor = true;
            button_Array.Click += Button1_Click;
            // 
            // button_Pareto
            // 
            button_Pareto.Location = new Point(613, 311);
            button_Pareto.Name = "button_Pareto";
            button_Pareto.Size = new Size(94, 23);
            button_Pareto.TabIndex = 7;
            button_Pareto.Text = "Вычислить";
            button_Pareto.UseVisualStyleBackColor = true;
            button_Pareto.Click += Button_Pareto_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 350);
            Controls.Add(button_Pareto);
            Controls.Add(button_Array);
            Controls.Add(buttonArray);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewPareto);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewPareto;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button buttonArray;
        private Button button_Array;
        private Button button_Pareto;
    }
}
