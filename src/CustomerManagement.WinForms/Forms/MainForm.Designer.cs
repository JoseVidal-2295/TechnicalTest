namespace CustomerManagement.WinForms.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.ddMaintenance = new System.Windows.Forms.ToolStripDropDownButton();
            this.miCustomerTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.miCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.tsInvoices = new System.Windows.Forms.ToolStripButton();
            this.tsMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsMain
            // 
            this.tsMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ddMaintenance,
            this.tsInvoices});
            this.tsMain.Location = new System.Drawing.Point(0, 0);
            this.tsMain.Name = "tsMain";
            this.tsMain.Size = new System.Drawing.Size(1101, 34);
            this.tsMain.TabIndex = 1;
            this.tsMain.Text = "Main toolbar";
            // 
            // ddMaintenance
            // 
            this.ddMaintenance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddMaintenance.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCustomerTypes,
            this.miCustomers});
            this.ddMaintenance.Image = ((System.Drawing.Image)(resources.GetObject("ddMaintenance.Image")));
            this.ddMaintenance.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ddMaintenance.Name = "ddMaintenance";
            this.ddMaintenance.Size = new System.Drawing.Size(205, 29);
            this.ddMaintenance.Text = "Customers";
            // 
            // miCustomerTypes
            // 
            this.miCustomerTypes.Name = "miCustomerTypes";
            this.miCustomerTypes.Size = new System.Drawing.Size(270, 34);
            this.miCustomerTypes.Text = "Customer types";
            this.miCustomerTypes.Click += new System.EventHandler(this.miCustomerTypes_Click);
            // 
            // miCustomers
            // 
            this.miCustomers.Name = "miCustomers";
            this.miCustomers.Size = new System.Drawing.Size(270, 34);
            this.miCustomers.Text = "Customers";
            this.miCustomers.Click += new System.EventHandler(this.miCustomers_Click);
            // 
            // tsInvoices
            // 
            this.tsInvoices.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsInvoices.Image = ((System.Drawing.Image)(resources.GetObject("tsInvoices.Image")));
            this.tsInvoices.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsInvoices.Name = "tsInvoices";
            this.tsInvoices.Size = new System.Drawing.Size(72, 29);
            this.tsInvoices.Text = "Invoices";
            this.tsInvoices.Click += new System.EventHandler(this.tsInvoices_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 609);
            this.Controls.Add(this.tsMain);
            this.IsMdiContainer = true;
            this.Name = "MainForm";
            this.Text = "Customer Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ToolStrip tsMain;
        private ToolStripDropDownButton ddMaintenance;
        private ToolStripMenuItem miCustomerTypes;
        private ToolStripMenuItem miCustomers;
        private ToolStripButton tsInvoices;
    }
}