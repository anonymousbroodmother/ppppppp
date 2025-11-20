namespace WinFormsApp1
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
            listBoxProjects = new ListBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnViewTasks = new Button();
            btnAnalytics = new Button();
            SuspendLayout();
            // 
            // listBoxProjects
            // 
            listBoxProjects.FormattingEnabled = true;
            listBoxProjects.Location = new Point(25, 12);
            listBoxProjects.Name = "listBoxProjects";
            listBoxProjects.Size = new Size(772, 559);
            listBoxProjects.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(814, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(204, 70);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Новый заказ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(814, 88);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(204, 76);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Редактировать заказ";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(814, 170);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(204, 77);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить заказ";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnViewTasks
            // 
            btnViewTasks.Location = new Point(814, 353);
            btnViewTasks.Name = "btnViewTasks";
            btnViewTasks.Size = new Size(204, 76);
            btnViewTasks.TabIndex = 5;
            btnViewTasks.Text = "Этапы перевозки";
            btnViewTasks.UseVisualStyleBackColor = true;
            btnViewTasks.Click += btnViewTasks_Click;
            // 
            // btnAnalytics
            // 
            btnAnalytics.Location = new Point(814, 253);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Size = new Size(204, 81);
            btnAnalytics.TabIndex = 6;
            btnAnalytics.Text = "Аналитика";
            btnAnalytics.UseVisualStyleBackColor = true;
            btnAnalytics.Click += btnAnalytics_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 598);
            Controls.Add(btnAnalytics);
            Controls.Add(btnViewTasks);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(listBoxProjects);
            Name = "Form1";
            Text = "Управление грузоперевозками";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxProjects;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnViewTasks;
        private Button btnAnalytics;
    }
}
