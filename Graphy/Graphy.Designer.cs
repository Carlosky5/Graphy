namespace Graphy
{
    partial class Graphy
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
            if (disposing)
            {
                components?.Dispose();
                DisposeGdiResources();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Graphy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(100, 50);
            this.Name = "Graphy";
            this.Size = new System.Drawing.Size(100, 50);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Graphy_Paint);
            this.Resize += new System.EventHandler(this.Graphy_Resize);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
