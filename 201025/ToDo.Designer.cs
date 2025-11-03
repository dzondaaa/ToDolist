namespace _201025
{
    partial class ToDo
    {
        /// <summary> 
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód vygenerovaný pomocí Návrháře komponent

        /// <summary> 
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            todoTitle = new Label();
            description = new Label();
            checkBox1 = new CheckBox();
            delete = new Button();
            edit = new Button();
            SuspendLayout();
            // 
            // todoTitle
            // 
            todoTitle.AutoSize = true;
            todoTitle.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 238);
            todoTitle.Location = new Point(84, 16);
            todoTitle.Name = "todoTitle";
            todoTitle.Size = new Size(120, 50);
            todoTitle.TabIndex = 0;
            todoTitle.Text = "label1";
            todoTitle.Click += todoTitle_Click;
            // 
            // description
            // 
            description.AutoSize = true;
            description.ForeColor = SystemColors.GrayText;
            description.Location = new Point(102, 66);
            description.Name = "description";
            description.Size = new Size(78, 32);
            description.TabIndex = 1;
            description.Text = "label1";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(37, 52);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(28, 27);
            checkBox1.TabIndex = 2;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // delete
            // 
            delete.Location = new Point(906, 40);
            delete.Name = "delete";
            delete.Size = new Size(71, 58);
            delete.TabIndex = 3;
            delete.Text = "❌";
            delete.UseVisualStyleBackColor = true;
            // 
            // edit
            // 
            edit.Location = new Point(829, 40);
            edit.Name = "edit";
            edit.Size = new Size(71, 58);
            edit.TabIndex = 4;
            edit.Text = "✏️";
            edit.UseVisualStyleBackColor = true;
            // 
            // ToDo
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(edit);
            Controls.Add(delete);
            Controls.Add(checkBox1);
            Controls.Add(description);
            Controls.Add(todoTitle);
            Name = "ToDo";
            Size = new Size(1126, 233);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label todoTitle;
        private Label description;
        private CheckBox checkBox1;
        private Button delete;
        private Button edit;
    }
}
