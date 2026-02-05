namespace FuelList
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
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.rdLoyalYes = new System.Windows.Forms.RadioButton();
            this.rdLoyalNo = new System.Windows.Forms.RadioButton();
            this.cmbFuelType = new System.Windows.Forms.ComboBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblGST = new System.Windows.Forms.Label();
            this.lblBill = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(262, 261);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(177, 33);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(331, 182);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(99, 20);
            this.txtQuantity.TabIndex = 1;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            // 
            // rdLoyalYes
            // 
            this.rdLoyalYes.AutoSize = true;
            this.rdLoyalYes.Location = new System.Drawing.Point(142, 245);
            this.rdLoyalYes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rdLoyalYes.Name = "rdLoyalYes";
            this.rdLoyalYes.Size = new System.Drawing.Size(50, 17);
            this.rdLoyalYes.TabIndex = 2;
            this.rdLoyalYes.TabStop = true;
            this.rdLoyalYes.Text = "Loyal";
            this.rdLoyalYes.UseVisualStyleBackColor = true;
            // 
            // rdLoyalNo
            // 
            this.rdLoyalNo.AutoSize = true;
            this.rdLoyalNo.Location = new System.Drawing.Point(142, 277);
            this.rdLoyalNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rdLoyalNo.Name = "rdLoyalNo";
            this.rdLoyalNo.Size = new System.Drawing.Size(70, 17);
            this.rdLoyalNo.TabIndex = 3;
            this.rdLoyalNo.TabStop = true;
            this.rdLoyalNo.Text = "Not Loyal";
            this.rdLoyalNo.UseVisualStyleBackColor = true;
            // 
            // cmbFuelType
            // 
            this.cmbFuelType.FormattingEnabled = true;
            this.cmbFuelType.Location = new System.Drawing.Point(142, 182);
            this.cmbFuelType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbFuelType.Name = "cmbFuelType";
            this.cmbFuelType.Size = new System.Drawing.Size(121, 21);
            this.cmbFuelType.TabIndex = 4;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(396, 88);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(34, 13);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total:";
            // 
            // lblGST
            // 
            this.lblGST.AutoSize = true;
            this.lblGST.Location = new System.Drawing.Point(139, 88);
            this.lblGST.Name = "lblGST";
            this.lblGST.Size = new System.Drawing.Size(23, 13);
            this.lblGST.TabIndex = 7;
            this.lblGST.Text = "Gst";
            // 
            // lblBill
            // 
            this.lblBill.AutoSize = true;
            this.lblBill.Location = new System.Drawing.Point(270, 88);
            this.lblBill.Name = "lblBill";
            this.lblBill.Size = new System.Drawing.Size(26, 13);
            this.lblBill.TabIndex = 8;
            this.lblBill.Text = "Bill: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(139, 167);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Fuel Type";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(328, 167);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Littres";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 386);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBill);
            this.Controls.Add(this.lblGST);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.cmbFuelType);
            this.Controls.Add(this.rdLoyalNo);
            this.Controls.Add(this.rdLoyalYes);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnCalculate);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Fueling";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.RadioButton rdLoyalYes;
        private System.Windows.Forms.RadioButton rdLoyalNo;
        private System.Windows.Forms.ComboBox cmbFuelType;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblGST;
        private System.Windows.Forms.Label lblBill;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

