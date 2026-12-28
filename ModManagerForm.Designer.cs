namespace Kiwi
{
    partial class ModManagerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModManagerForm));
            this.lstMods = new System.Windows.Forms.ListBox();
            this.btnAddMod = new System.Windows.Forms.Button();
            this.btnRemoveMod = new System.Windows.Forms.Button();
            this.btnOpenMods = new System.Windows.Forms.Button();
            this.lblModCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstMods
            // 
            this.lstMods.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMods.FormattingEnabled = true;
            this.lstMods.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lstMods.Location = new System.Drawing.Point(12, 8);
            this.lstMods.Name = "lstMods";
            this.lstMods.Size = new System.Drawing.Size(120, 117);
            this.lstMods.TabIndex = 0;
            // 
            // btnAddMod
            // 
            this.btnAddMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMod.Location = new System.Drawing.Point(12, 130);
            this.btnAddMod.Name = "btnAddMod";
            this.btnAddMod.Size = new System.Drawing.Size(19, 21);
            this.btnAddMod.TabIndex = 1;
            this.btnAddMod.Text = "+";
            this.btnAddMod.UseVisualStyleBackColor = true;
            this.btnAddMod.Click += new System.EventHandler(this.btnAddMod_Click_1);
            // 
            // btnRemoveMod
            // 
            this.btnRemoveMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveMod.Location = new System.Drawing.Point(37, 130);
            this.btnRemoveMod.Name = "btnRemoveMod";
            this.btnRemoveMod.Size = new System.Drawing.Size(19, 21);
            this.btnRemoveMod.TabIndex = 2;
            this.btnRemoveMod.Text = "-";
            this.btnRemoveMod.UseVisualStyleBackColor = true;
            this.btnRemoveMod.Click += new System.EventHandler(this.btnRemoveMod_Click_2);
            // 
            // btnOpenMods
            // 
            this.btnOpenMods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenMods.Location = new System.Drawing.Point(113, 130);
            this.btnOpenMods.Name = "btnOpenMods";
            this.btnOpenMods.Size = new System.Drawing.Size(19, 21);
            this.btnOpenMods.TabIndex = 3;
            this.btnOpenMods.Text = "^";
            this.btnOpenMods.UseVisualStyleBackColor = true;
            this.btnOpenMods.Click += new System.EventHandler(this.btnOpenMods_Click_2);
            // 
            // lblModCount
            // 
            this.lblModCount.AutoSize = true;
            this.lblModCount.Location = new System.Drawing.Point(138, 8);
            this.lblModCount.Name = "lblModCount";
            this.lblModCount.Size = new System.Drawing.Size(54, 13);
            this.lblModCount.TabIndex = 4;
            this.lblModCount.Text = "modcount";
            // 
            // ModManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(229, 160);
            this.Controls.Add(this.lblModCount);
            this.Controls.Add(this.btnOpenMods);
            this.Controls.Add(this.btnRemoveMod);
            this.Controls.Add(this.btnAddMod);
            this.Controls.Add(this.lstMods);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ModManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "KiwiForged";
            this.Load += new System.EventHandler(this.ModManagerForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstMods;
        private System.Windows.Forms.Button btnAddMod;
        private System.Windows.Forms.Button btnRemoveMod;
        private System.Windows.Forms.Button btnOpenMods;
        private System.Windows.Forms.Label lblModCount;
    }
}