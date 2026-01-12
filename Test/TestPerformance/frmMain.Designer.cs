namespace TestPerformance
{
    partial class frmMain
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
            this.btnStart = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnRunSingle = new System.Windows.Forms.Button();
            this.cbAsync = new System.Windows.Forms.CheckBox();
            this.cbNoWebApi = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbUrlWebApi = new System.Windows.Forms.ComboBox();
            this.cmbQueue = new System.Windows.Forms.ComboBox();
            this.cmbLogin = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbPwd = new System.Windows.Forms.ComboBox();
            this.tbNumberOfThreads = new System.Windows.Forms.NumericUpDown();
            this.txtTimerSec = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtLoginTime = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnDetail = new System.Windows.Forms.Button();
            this.tbNumberOfCallsPerSecond = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtThreadNum = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbLastTime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbNumberOfCalls = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNumErrors = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtTimeAvgCall = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCalls = new System.Windows.Forms.NumericUpDown();
            this.rbForSec = new System.Windows.Forms.RadioButton();
            this.rbForCalls = new System.Windows.Forms.RadioButton();
            this.btnLoginDetail = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tbNumberOfThreads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimerSec)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCalls)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(90, 125);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Threads";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(150, 157);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(88, 30);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Run for";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(63, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "URL web api";
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(150, 196);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(88, 30);
            this.btnStop.TabIndex = 7;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnRunSingle
            // 
            this.btnRunSingle.Location = new System.Drawing.Point(428, 157);
            this.btnRunSingle.Margin = new System.Windows.Forms.Padding(4);
            this.btnRunSingle.Name = "btnRunSingle";
            this.btnRunSingle.Size = new System.Drawing.Size(88, 30);
            this.btnRunSingle.TabIndex = 2;
            this.btnRunSingle.Text = "Run once";
            this.btnRunSingle.UseVisualStyleBackColor = true;
            this.btnRunSingle.Click += new System.EventHandler(this.btnRunSingle_Click);
            // 
            // cbAsync
            // 
            this.cbAsync.AutoSize = true;
            this.cbAsync.Location = new System.Drawing.Point(321, 124);
            this.cbAsync.Margin = new System.Windows.Forms.Padding(4);
            this.cbAsync.Name = "cbAsync";
            this.cbAsync.Size = new System.Drawing.Size(60, 21);
            this.cbAsync.TabIndex = 15;
            this.cbAsync.Text = "Async";
            this.cbAsync.UseVisualStyleBackColor = true;
            // 
            // cbNoWebApi
            // 
            this.cbNoWebApi.AutoSize = true;
            this.cbNoWebApi.Location = new System.Drawing.Point(417, 125);
            this.cbNoWebApi.Margin = new System.Windows.Forms.Padding(4);
            this.cbNoWebApi.Name = "cbNoWebApi";
            this.cbNoWebApi.Size = new System.Drawing.Size(98, 21);
            this.cbNoWebApi.TabIndex = 16;
            this.cbNoWebApi.Text = "No Web Api";
            this.cbNoWebApi.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(70, 89);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 17);
            this.label7.TabIndex = 5;
            this.label7.Text = "Ping queue";
            // 
            // cmbUrlWebApi
            // 
            this.cmbUrlWebApi.FormattingEnabled = true;
            this.cmbUrlWebApi.Items.AddRange(new object[] {
            "http://api.aruba.it/common/",
            "http://api.aruba.it/dc-services/",
            "http://api.aruba.it/delivery/",
            "http://api.aruba.it/commservices/",
            "http://api.aruba.it/voucher/",
            "http://api.aruba.it/dns/",
            "http://api.aruba.it/operator/",
            "http://api.aruba.it/custarea/",
            "http://api.aruba.it/infrastructure/",
            "http://localhost:58074/",
            "http://localhost/Aruba.Workflow.WebApi/"});
            this.cmbUrlWebApi.Location = new System.Drawing.Point(150, 14);
            this.cmbUrlWebApi.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUrlWebApi.Name = "cmbUrlWebApi";
            this.cmbUrlWebApi.Size = new System.Drawing.Size(364, 25);
            this.cmbUrlWebApi.TabIndex = 17;
            this.cmbUrlWebApi.Text = "http://api.aruba.it/common/";
            // 
            // cmbQueue
            // 
            this.cmbQueue.FormattingEnabled = true;
            this.cmbQueue.Items.AddRange(new object[] {
            ".",
            "BlackListAsync",
            "BlackListFast",
            "CommonAsync",
            "CommonFast",
            "CommServicesAsync",
            "CommServicesFast",
            "DcServicesAsync",
            "DcServicesFast",
            "Default",
            "DeliveryAsync",
            "DeliveryFast",
            "DnsAsync",
            "DnsFast",
            "OperatorAsync",
            "OperatorFast",
            "Test",
            "VoucherAsync",
            "VoucherFast"});
            this.cmbQueue.Location = new System.Drawing.Point(150, 85);
            this.cmbQueue.Margin = new System.Windows.Forms.Padding(4);
            this.cmbQueue.Name = "cmbQueue";
            this.cmbQueue.Size = new System.Drawing.Size(364, 25);
            this.cmbQueue.TabIndex = 18;
            this.cmbQueue.Text = ".";
            // 
            // cmbLogin
            // 
            this.cmbLogin.FormattingEnabled = true;
            this.cmbLogin.Items.AddRange(new object[] {
            "admin-cart@aruba.it",
            "24884@aruba.it"});
            this.cmbLogin.Location = new System.Drawing.Point(150, 50);
            this.cmbLogin.Margin = new System.Windows.Forms.Padding(4);
            this.cmbLogin.Name = "cmbLogin";
            this.cmbLogin.Size = new System.Drawing.Size(168, 25);
            this.cmbLogin.TabIndex = 21;
            this.cmbLogin.Text = "admin-cart@aruba.it";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(105, 54);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(40, 17);
            this.label11.TabIndex = 20;
            this.label11.Text = "Login";
            // 
            // cmbPwd
            // 
            this.cmbPwd.FormattingEnabled = true;
            this.cmbPwd.Items.AddRange(new object[] {
            "123aruba",
            "aruba123",
            "123456Ab"});
            this.cmbPwd.Location = new System.Drawing.Point(347, 50);
            this.cmbPwd.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPwd.Name = "cmbPwd";
            this.cmbPwd.Size = new System.Drawing.Size(168, 25);
            this.cmbPwd.TabIndex = 22;
            this.cmbPwd.Text = "123aruba";
            // 
            // tbNumberOfThreads
            // 
            this.tbNumberOfThreads.InterceptArrowKeys = false;
            this.tbNumberOfThreads.Location = new System.Drawing.Point(150, 120);
            this.tbNumberOfThreads.Margin = new System.Windows.Forms.Padding(4);
            this.tbNumberOfThreads.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.tbNumberOfThreads.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.tbNumberOfThreads.Name = "tbNumberOfThreads";
            this.tbNumberOfThreads.Size = new System.Drawing.Size(88, 25);
            this.tbNumberOfThreads.TabIndex = 25;
            this.tbNumberOfThreads.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtTimerSec
            // 
            this.txtTimerSec.InterceptArrowKeys = false;
            this.txtTimerSec.Location = new System.Drawing.Point(307, 161);
            this.txtTimerSec.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimerSec.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtTimerSec.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtTimerSec.Name = "txtTimerSec";
            this.txtTimerSec.Size = new System.Drawing.Size(76, 25);
            this.txtTimerSec.TabIndex = 26;
            this.txtTimerSec.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLoginDetail);
            this.groupBox1.Controls.Add(this.txtLoginTime);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.btnDetail);
            this.groupBox1.Controls.Add(this.tbNumberOfCallsPerSecond);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtThreadNum);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.tbLastTime);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tbNumberOfCalls);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTime);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtNumErrors);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtTimeAvgCall);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(8, 233);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(532, 210);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Results";
            // 
            // txtLoginTime
            // 
            this.txtLoginTime.Enabled = false;
            this.txtLoginTime.Location = new System.Drawing.Point(150, 171);
            this.txtLoginTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtLoginTime.Name = "txtLoginTime";
            this.txtLoginTime.Size = new System.Drawing.Size(116, 25);
            this.txtLoginTime.TabIndex = 36;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(76, 175);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 17);
            this.label12.TabIndex = 35;
            this.label12.Text = "Login time";
            // 
            // btnDetail
            // 
            this.btnDetail.Location = new System.Drawing.Point(396, 133);
            this.btnDetail.Margin = new System.Windows.Forms.Padding(4);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(116, 30);
            this.btnDetail.TabIndex = 34;
            this.btnDetail.Text = "Calls details...";
            this.btnDetail.UseVisualStyleBackColor = true;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // tbNumberOfCallsPerSecond
            // 
            this.tbNumberOfCallsPerSecond.Enabled = false;
            this.tbNumberOfCallsPerSecond.Location = new System.Drawing.Point(150, 60);
            this.tbNumberOfCallsPerSecond.Margin = new System.Windows.Forms.Padding(4);
            this.tbNumberOfCallsPerSecond.Name = "tbNumberOfCallsPerSecond";
            this.tbNumberOfCallsPerSecond.Size = new System.Drawing.Size(116, 25);
            this.tbNumberOfCallsPerSecond.TabIndex = 33;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(40, 64);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(105, 17);
            this.label6.TabIndex = 32;
            this.label6.Text = "Calls per second";
            // 
            // txtThreadNum
            // 
            this.txtThreadNum.Enabled = false;
            this.txtThreadNum.Location = new System.Drawing.Point(396, 60);
            this.txtThreadNum.Margin = new System.Windows.Forms.Padding(4);
            this.txtThreadNum.Name = "txtThreadNum";
            this.txtThreadNum.Size = new System.Drawing.Size(119, 25);
            this.txtThreadNum.TabIndex = 30;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(341, 64);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 17);
            this.label8.TabIndex = 28;
            this.label8.Text = "Threads";
            // 
            // tbLastTime
            // 
            this.tbLastTime.Enabled = false;
            this.tbLastTime.Location = new System.Drawing.Point(398, 97);
            this.tbLastTime.Margin = new System.Windows.Forms.Padding(4);
            this.tbLastTime.Name = "tbLastTime";
            this.tbLastTime.Size = new System.Drawing.Size(116, 25);
            this.tbLastTime.TabIndex = 31;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(313, 101);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 17);
            this.label5.TabIndex = 29;
            this.label5.Text = "Last call time";
            // 
            // tbNumberOfCalls
            // 
            this.tbNumberOfCalls.Enabled = false;
            this.tbNumberOfCalls.Location = new System.Drawing.Point(150, 25);
            this.tbNumberOfCalls.Margin = new System.Windows.Forms.Padding(4);
            this.tbNumberOfCalls.Name = "tbNumberOfCalls";
            this.tbNumberOfCalls.Size = new System.Drawing.Size(116, 25);
            this.tbNumberOfCalls.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(80, 29);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 17);
            this.label4.TabIndex = 26;
            this.label4.Text = "Total calls";
            // 
            // txtTime
            // 
            this.txtTime.Enabled = false;
            this.txtTime.Location = new System.Drawing.Point(396, 25);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(119, 25);
            this.txtTime.TabIndex = 23;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(281, 29);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(115, 17);
            this.label9.TabIndex = 20;
            this.label9.Text = "Total time elapsed";
            // 
            // txtNumErrors
            // 
            this.txtNumErrors.Enabled = false;
            this.txtNumErrors.Location = new System.Drawing.Point(150, 133);
            this.txtNumErrors.Margin = new System.Windows.Forms.Padding(4);
            this.txtNumErrors.Name = "txtNumErrors";
            this.txtNumErrors.Size = new System.Drawing.Size(116, 25);
            this.txtNumErrors.TabIndex = 24;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(101, 137);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(44, 17);
            this.label10.TabIndex = 21;
            this.label10.Text = "Errors";
            // 
            // txtTimeAvgCall
            // 
            this.txtTimeAvgCall.Enabled = false;
            this.txtTimeAvgCall.Location = new System.Drawing.Point(150, 97);
            this.txtTimeAvgCall.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimeAvgCall.Name = "txtTimeAvgCall";
            this.txtTimeAvgCall.Size = new System.Drawing.Size(116, 25);
            this.txtTimeAvgCall.TabIndex = 25;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 101);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 17);
            this.label2.TabIndex = 22;
            this.label2.Text = "Average time per call";
            // 
            // txtCalls
            // 
            this.txtCalls.InterceptArrowKeys = false;
            this.txtCalls.Location = new System.Drawing.Point(307, 199);
            this.txtCalls.Margin = new System.Windows.Forms.Padding(4);
            this.txtCalls.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtCalls.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCalls.Name = "txtCalls";
            this.txtCalls.Size = new System.Drawing.Size(76, 25);
            this.txtCalls.TabIndex = 28;
            this.txtCalls.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // rbForSec
            // 
            this.rbForSec.AutoSize = true;
            this.rbForSec.Checked = true;
            this.rbForSec.Location = new System.Drawing.Point(246, 161);
            this.rbForSec.Margin = new System.Windows.Forms.Padding(4);
            this.rbForSec.Name = "rbForSec";
            this.rbForSec.Size = new System.Drawing.Size(45, 21);
            this.rbForSec.TabIndex = 29;
            this.rbForSec.TabStop = true;
            this.rbForSec.Text = "sec";
            this.rbForSec.UseVisualStyleBackColor = true;
            this.rbForSec.CheckedChanged += new System.EventHandler(this.rbForSec_CheckedChanged);
            // 
            // rbForCalls
            // 
            this.rbForCalls.AutoSize = true;
            this.rbForCalls.Location = new System.Drawing.Point(246, 199);
            this.rbForCalls.Margin = new System.Windows.Forms.Padding(4);
            this.rbForCalls.Name = "rbForCalls";
            this.rbForCalls.Size = new System.Drawing.Size(51, 21);
            this.rbForCalls.TabIndex = 30;
            this.rbForCalls.Text = "calls";
            this.rbForCalls.UseVisualStyleBackColor = true;
            this.rbForCalls.CheckedChanged += new System.EventHandler(this.rbForCalls_CheckedChanged);
            // 
            // btnLoginDetail
            // 
            this.btnLoginDetail.Location = new System.Drawing.Point(396, 171);
            this.btnLoginDetail.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoginDetail.Name = "btnLoginDetail";
            this.btnLoginDetail.Size = new System.Drawing.Size(116, 30);
            this.btnLoginDetail.TabIndex = 37;
            this.btnLoginDetail.Text = "Login details...";
            this.btnLoginDetail.UseVisualStyleBackColor = true;
            this.btnLoginDetail.Click += new System.EventHandler(this.btnLoginDetail_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(546, 447);
            this.Controls.Add(this.rbForCalls);
            this.Controls.Add(this.rbForSec);
            this.Controls.Add(this.txtCalls);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtTimerSec);
            this.Controls.Add(this.tbNumberOfThreads);
            this.Controls.Add(this.cmbPwd);
            this.Controls.Add(this.cmbLogin);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmbQueue);
            this.Controls.Add(this.cmbUrlWebApi);
            this.Controls.Add(this.cbNoWebApi);
            this.Controls.Add(this.cbAsync);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnRunSingle);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.Text = "Test WebApi Performances";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.tbNumberOfThreads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimerSec)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCalls)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnRunSingle;
        private System.Windows.Forms.CheckBox cbAsync;
        private System.Windows.Forms.CheckBox cbNoWebApi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbUrlWebApi;
        private System.Windows.Forms.ComboBox cmbQueue;
        private System.Windows.Forms.ComboBox cmbLogin;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbPwd;
        private System.Windows.Forms.NumericUpDown tbNumberOfThreads;
        private System.Windows.Forms.NumericUpDown txtTimerSec;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDetail;
        private System.Windows.Forms.TextBox tbNumberOfCallsPerSecond;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtThreadNum;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbLastTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbNumberOfCalls;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtNumErrors;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtTimeAvgCall;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown txtCalls;
        private System.Windows.Forms.RadioButton rbForSec;
        private System.Windows.Forms.RadioButton rbForCalls;
        private System.Windows.Forms.TextBox txtLoginTime;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnLoginDetail;
    }
}

