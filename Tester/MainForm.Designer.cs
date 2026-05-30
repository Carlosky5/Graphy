namespace Tester
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.graphy2 = new Graphy.Graphy();
            this.graphy1 = new Graphy.Graphy();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            //
            // graphy2 — Upload (RoyalBlue, matches NetworkMonitor)
            //
            this.graphy2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.graphy2.BackColor = System.Drawing.Color.Transparent;
            this.graphy2.EnableAntiAliasing = true;
            this.graphy2.IndexIndicatorColour = System.Drawing.Color.White;
            this.graphy2.LineColour = System.Drawing.Color.RoyalBlue;
            this.graphy2.Location = new System.Drawing.Point(94, 118);
            this.graphy2.MinimumSize = new System.Drawing.Size(100, 50);
            this.graphy2.Name = "graphy2";
            this.graphy2.OverlayColour = System.Drawing.Color.Red;
            this.graphy2.OverlayText = "UB: ";
            this.graphy2.PaddingHeight = 0.9F;
            this.graphy2.ShowTextOverlay = true;
            this.graphy2.Size = new System.Drawing.Size(110, 100);
            this.graphy2.TabIndex = 2;
            this.graphy2.Type = Graphy.GraphType.Gradient;
            this.graphy2.VerticalLineInterval = 10;
            this.graphy2.VerticalLineIntervalColour = System.Drawing.Color.LightBlue;
            //
            // graphy1 — Download (Green, matches NetworkMonitor)
            //
            this.graphy1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.graphy1.BackColor = System.Drawing.Color.Transparent;
            this.graphy1.EnableAntiAliasing = true;
            this.graphy1.IndexIndicatorColour = System.Drawing.Color.White;
            this.graphy1.LineColour = System.Drawing.Color.Green;
            this.graphy1.Location = new System.Drawing.Point(94, 12);
            this.graphy1.MinimumSize = new System.Drawing.Size(100, 50);
            this.graphy1.Name = "graphy1";
            this.graphy1.OverlayColour = System.Drawing.Color.Red;
            this.graphy1.OverlayText = "DB: ";
            this.graphy1.PaddingHeight = 0.9F;
            this.graphy1.ShowTextOverlay = true;
            this.graphy1.Size = new System.Drawing.Size(110, 100);
            this.graphy1.TabIndex = 1;
            this.graphy1.Type = Graphy.GraphType.Gradient;
            this.graphy1.VerticalLineInterval = 10;
            this.graphy1.VerticalLineIntervalColour = System.Drawing.Color.LightBlue;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(216, 229);
            this.Controls.Add(this.graphy2);
            this.Controls.Add(this.graphy1);
            this.Controls.Add(this.button1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private Graphy.Graphy graphy1;
        private System.Windows.Forms.Timer timer1;
        private Graphy.Graphy graphy2;
    }
}

