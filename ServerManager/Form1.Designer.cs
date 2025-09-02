namespace ServerManager
{
    partial class Form1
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
            this.btnDropUnauthTbl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbUid = new System.Windows.Forms.TextBox();
            this.tbPw = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSingIn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDropUnauthTbl
            // 
            this.btnDropUnauthTbl.Location = new System.Drawing.Point(18, 105);
            this.btnDropUnauthTbl.Name = "btnDropUnauthTbl";
            this.btnDropUnauthTbl.Size = new System.Drawing.Size(199, 44);
            this.btnDropUnauthTbl.TabIndex = 22;
            this.btnDropUnauthTbl.Text = "Drop Unauthorise Table";
            this.btnDropUnauthTbl.UseVisualStyleBackColor = true;
            this.btnDropUnauthTbl.Click += new System.EventHandler(this.btnDropUnauthTbl_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "User id";
            // 
            // tbUid
            // 
            this.tbUid.Location = new System.Drawing.Point(61, 27);
            this.tbUid.Name = "tbUid";
            this.tbUid.Size = new System.Drawing.Size(100, 20);
            this.tbUid.TabIndex = 24;
            this.tbUid.Text = "sadmin";
            // 
            // tbPw
            // 
            this.tbPw.Location = new System.Drawing.Point(232, 27);
            this.tbPw.Name = "tbPw";
            this.tbPw.Size = new System.Drawing.Size(130, 20);
            this.tbPw.TabIndex = 25;
            this.tbPw.Text = "Qwert3201";
            this.tbPw.UseSystemPasswordChar = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSingIn);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnDropUnauthTbl);
            this.groupBox1.Controls.Add(this.tbPw);
            this.groupBox1.Controls.Add(this.tbUid);
            this.groupBox1.Location = new System.Drawing.Point(12, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(397, 168);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Want to delete unauthorise table?  Plz sing in.";
            // 
            // btnSingIn
            // 
            this.btnSingIn.Location = new System.Drawing.Point(287, 62);
            this.btnSingIn.Name = "btnSingIn";
            this.btnSingIn.Size = new System.Drawing.Size(75, 23);
            this.btnSingIn.TabIndex = 27;
            this.btnSingIn.Text = "SIGN IN";
            this.btnSingIn.UseVisualStyleBackColor = true;
            this.btnSingIn.Click += new System.EventHandler(this.btnSingIn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(173, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "Password";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(425, 189);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDropUnauthTbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbUid;
        private System.Windows.Forms.TextBox tbPw;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSingIn;
    }
}

