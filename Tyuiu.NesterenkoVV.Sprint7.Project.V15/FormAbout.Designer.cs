namespace Tyuiu.NesterenkoVV.Sprint7.Project.V15
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAva = new PictureBox();
            textBoxAbout = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAva).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAva
            // 
            pictureBoxAva.Image = (Image)resources.GetObject("pictureBoxAva.Image");
            pictureBoxAva.Location = new Point(12, 24);
            pictureBoxAva.Name = "pictureBoxAva";
            pictureBoxAva.Size = new Size(236, 237);
            pictureBoxAva.TabIndex = 0;
            pictureBoxAva.TabStop = false;
            // 
            // textBoxAbout
            // 
            textBoxAbout.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxAbout.Location = new Point(259, 19);
            textBoxAbout.Multiline = true;
            textBoxAbout.Name = "textBoxAbout";
            textBoxAbout.ReadOnly = true;
            textBoxAbout.Size = new Size(363, 242);
            textBoxAbout.TabIndex = 2;
            textBoxAbout.Text = resources.GetString("textBoxAbout.Text");
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 267);
            Controls.Add(textBoxAbout);
            Controls.Add(pictureBoxAva);
            MaximizeBox = false;
            MaximumSize = new Size(641, 306);
            MinimizeBox = false;
            MinimumSize = new Size(641, 306);
            Name = "FormAbout";
            Text = "FormAbout";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAva).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAva;
        private TextBox textBoxAbout;
    }
}