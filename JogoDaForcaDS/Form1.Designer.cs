namespace JogoDaForcaDS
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
            btn_1P = new Button();
            btn_2P = new Button();
            lbl_1 = new Label();
            SuspendLayout();
            // 
            // btn_1P
            // 
            btn_1P.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            btn_1P.Location = new Point(230, 124);
            btn_1P.Name = "btn_1P";
            btn_1P.Size = new Size(341, 71);
            btn_1P.TabIndex = 0;
            btn_1P.Text = "1 Jogador";
            btn_1P.UseVisualStyleBackColor = true;
            btn_1P.Click += btn_1P_Click;
            // 
            // btn_2P
            // 
            btn_2P.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            btn_2P.Location = new Point(230, 223);
            btn_2P.Name = "btn_2P";
            btn_2P.RightToLeft = RightToLeft.Yes;
            btn_2P.Size = new Size(341, 71);
            btn_2P.TabIndex = 1;
            btn_2P.Text = "2 Jogadores";
            btn_2P.UseVisualStyleBackColor = true;
            // 
            // lbl_1
            // 
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_1.Location = new Point(253, 36);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(300, 37);
            lbl_1.TabIndex = 2;
            lbl_1.Text = "Qual a forma de jogo?";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_1);
            Controls.Add(btn_2P);
            Controls.Add(btn_1P);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_1P;
        private Button btn_2P;
        private Label lbl_1;
    }
}
