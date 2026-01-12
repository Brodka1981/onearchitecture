namespace TestPerformance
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
            this.label1 = new System.Windows.Forms.Label();
            this.tbNumberOfThreads = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.tbTime = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbUrlWebApi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.tbNumberOfCalls = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbLastTime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbNumberOfCallsPerSecond = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnRunSingle = new System.Windows.Forms.Button();
            this.cbAsync = new System.Windows.Forms.CheckBox();
            this.cbNoWebApi = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Numero di threads";
            // 
            // tbNumberOfThreads
            // 
            this.tbNumberOfThreads.Location = new System.Drawing.Point(120, 41);
            this.tbNumberOfThreads.Name = "tbNumberOfThreads";
            this.tbNumberOfThreads.Size = new System.Drawing.Size(53, 20);
            this.tbNumberOfThreads.TabIndex = 1;
            this.tbNumberOfThreads.Text = "1";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(189, 39);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "Run";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // tbTime
            // 
            this.tbTime.Enabled = false;
            this.tbTime.Location = new System.Drawing.Point(120, 122);
            this.tbTime.Name = "tbTime";
            this.tbTime.Size = new System.Drawing.Size(144, 20);
            this.tbTime.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(-3, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tempo medio impiegato";
            // 
            // tbUrlWebApi
            // 
            this.tbUrlWebApi.Location = new System.Drawing.Point(120, 12);
            this.tbUrlWebApi.Name = "tbUrlWebApi";
            this.tbUrlWebApi.Size = new System.Drawing.Size(397, 20);
            this.tbUrlWebApi.TabIndex = 6;
            this.tbUrlWebApi.Text = "http://localhost:58074";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "URL web api";
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(395, 39);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 7;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // tbNumberOfCalls
            // 
            this.tbNumberOfCalls.Enabled = false;
            this.tbNumberOfCalls.Location = new System.Drawing.Point(383, 122);
            this.tbNumberOfCalls.Name = "tbNumberOfCalls";
            this.tbNumberOfCalls.Size = new System.Drawing.Size(53, 20);
            this.tbNumberOfCalls.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(268, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Chiamate totali";
            // 
            // tbLastTime
            // 
            this.tbLastTime.Enabled = false;
            this.tbLastTime.Location = new System.Drawing.Point(120, 148);
            this.tbLastTime.Name = "tbLastTime";
            this.tbLastTime.Size = new System.Drawing.Size(144, 20);
            this.tbLastTime.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(-3, 151);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Ultimo";
            // 
            // tbNumberOfCallsPerSecond
            // 
            this.tbNumberOfCallsPerSecond.Enabled = false;
            this.tbNumberOfCallsPerSecond.Location = new System.Drawing.Point(383, 148);
            this.tbNumberOfCallsPerSecond.Name = "tbNumberOfCallsPerSecond";
            this.tbNumberOfCallsPerSecond.Size = new System.Drawing.Size(53, 20);
            this.tbNumberOfCallsPerSecond.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(268, 151);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Chiamate al secondo";
            // 
            // btnRunSingle
            // 
            this.btnRunSingle.Location = new System.Drawing.Point(289, 39);
            this.btnRunSingle.Name = "btnRunSingle";
            this.btnRunSingle.Size = new System.Drawing.Size(75, 23);
            this.btnRunSingle.TabIndex = 2;
            this.btnRunSingle.Text = "Run Single";
            this.btnRunSingle.UseVisualStyleBackColor = true;
            this.btnRunSingle.Click += new System.EventHandler(this.btnRunSingle_Click);
            // 
            // cbAsync
            // 
            this.cbAsync.AutoSize = true;
            this.cbAsync.Location = new System.Drawing.Point(189, 79);
            this.cbAsync.Name = "cbAsync";
            this.cbAsync.Size = new System.Drawing.Size(55, 17);
            this.cbAsync.TabIndex = 15;
            this.cbAsync.Text = "Async";
            this.cbAsync.UseVisualStyleBackColor = true;
            // 
            // cbNoWebApi
            // 
            this.cbNoWebApi.AutoSize = true;
            this.cbNoWebApi.Location = new System.Drawing.Point(271, 79);
            this.cbNoWebApi.Name = "cbNoWebApi";
            this.cbNoWebApi.Size = new System.Drawing.Size(84, 17);
            this.cbNoWebApi.TabIndex = 16;
            this.cbNoWebApi.Text = "No Web Api";
            this.cbNoWebApi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(529, 197);
            this.Controls.Add(this.cbNoWebApi);
            this.Controls.Add(this.cbAsync);
            this.Controls.Add(this.tbNumberOfCallsPerSecond);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbLastTime);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbNumberOfCalls);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.tbUrlWebApi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRunSingle);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.tbNumberOfThreads);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNumberOfThreads;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.TextBox tbTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbUrlWebApi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.TextBox tbNumberOfCalls;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbLastTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbNumberOfCallsPerSecond;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnRunSingle;
        private System.Windows.Forms.CheckBox cbAsync;
        private System.Windows.Forms.CheckBox cbNoWebApi;
    }
}

