namespace Bt_buoi2
{
    partial class Formbt1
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
            this.lbnum1 = new System.Windows.Forms.Label();
            this.lbnum2 = new System.Windows.Forms.Label();
            this.txtso1 = new System.Windows.Forms.TextBox();
            this.txtso2 = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radUSCLN = new System.Windows.Forms.RadioButton();
            this.radTatCaUSC = new System.Windows.Forms.RadioButton();
            this.btnthuchien = new System.Windows.Forms.Button();
            this.lstKetQua = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbnum1
            // 
            this.lbnum1.AutoSize = true;
            this.lbnum1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbnum1.Location = new System.Drawing.Point(81, 31);
            this.lbnum1.Name = "lbnum1";
            this.lbnum1.Size = new System.Drawing.Size(48, 20);
            this.lbnum1.TabIndex = 0;
            this.lbnum1.Text = "Số 1 ";
            // 
            // lbnum2
            // 
            this.lbnum2.AutoSize = true;
            this.lbnum2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbnum2.Location = new System.Drawing.Point(81, 79);
            this.lbnum2.Name = "lbnum2";
            this.lbnum2.Size = new System.Drawing.Size(43, 20);
            this.lbnum2.TabIndex = 1;
            this.lbnum2.Text = "Số 2";
            // 
            // txtso1
            // 
            this.txtso1.Location = new System.Drawing.Point(162, 31);
            this.txtso1.Name = "txtso1";
            this.txtso1.Size = new System.Drawing.Size(345, 22);
            this.txtso1.TabIndex = 2;
            // 
            // txtso2
            // 
            this.txtso2.Location = new System.Drawing.Point(162, 79);
            this.txtso2.Name = "txtso2";
            this.txtso2.Size = new System.Drawing.Size(345, 22);
            this.txtso2.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radTatCaUSC);
            this.groupBox1.Controls.Add(this.radUSCLN);
            this.groupBox1.Location = new System.Drawing.Point(49, 123);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(458, 72);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // radUSCLN
            // 
            this.radUSCLN.AutoSize = true;
            this.radUSCLN.Location = new System.Drawing.Point(55, 21);
            this.radUSCLN.Name = "radUSCLN";
            this.radUSCLN.Size = new System.Drawing.Size(73, 20);
            this.radUSCLN.TabIndex = 0;
            this.radUSCLN.TabStop = true;
            this.radUSCLN.Text = "USCLN";
            this.radUSCLN.UseVisualStyleBackColor = true;
            // 
            // radTatCaUSC
            // 
            this.radTatCaUSC.AutoSize = true;
            this.radTatCaUSC.Location = new System.Drawing.Point(249, 21);
            this.radTatCaUSC.Name = "radTatCaUSC";
            this.radTatCaUSC.Size = new System.Drawing.Size(97, 20);
            this.radTatCaUSC.TabIndex = 1;
            this.radTatCaUSC.TabStop = true;
            this.radTatCaUSC.Text = "Tất cả USC";
            this.radTatCaUSC.UseVisualStyleBackColor = true;
            // 
            // btnthuchien
            // 
            this.btnthuchien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthuchien.Location = new System.Drawing.Point(212, 205);
            this.btnthuchien.Name = "btnthuchien";
            this.btnthuchien.Size = new System.Drawing.Size(128, 46);
            this.btnthuchien.TabIndex = 5;
            this.btnthuchien.Text = "Thực hiện";
            this.btnthuchien.UseVisualStyleBackColor = true;
            this.btnthuchien.Click += new System.EventHandler(this.btnthuchien_Click);
            // 
            // lstKetQua
            // 
            this.lstKetQua.FormattingEnabled = true;
            this.lstKetQua.ItemHeight = 16;
            this.lstKetQua.Location = new System.Drawing.Point(49, 262);
            this.lstKetQua.Name = "lstKetQua";
            this.lstKetQua.Size = new System.Drawing.Size(458, 164);
            this.lstKetQua.TabIndex = 6;
            // 
            // Formbt1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 450);
            this.Controls.Add(this.lstKetQua);
            this.Controls.Add(this.btnthuchien);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtso2);
            this.Controls.Add(this.txtso1);
            this.Controls.Add(this.lbnum2);
            this.Controls.Add(this.lbnum1);
            this.Name = "Formbt1";
            this.Text = "Formbt1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbnum1;
        private System.Windows.Forms.Label lbnum2;
        private System.Windows.Forms.TextBox txtso1;
        private System.Windows.Forms.TextBox txtso2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radUSCLN;
        private System.Windows.Forms.RadioButton radTatCaUSC;
        private System.Windows.Forms.Button btnthuchien;
        private System.Windows.Forms.ListBox lstKetQua;
    }
}