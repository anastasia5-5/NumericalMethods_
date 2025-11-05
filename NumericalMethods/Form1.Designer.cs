using System;
using System.Windows.Forms;
using ScottPlot.Plottables;


namespace NumericalMethods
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
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            formsPlot2 = new ScottPlot.WinForms.FormsPlot();
            formsPlot3 = new ScottPlot.WinForms.FormsPlot();
            tableLayoutPanel1 = new TableLayoutPanel();
            formsPlot4 = new ScottPlot.WinForms.FormsPlot();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // formsPlot1
            // 
            formsPlot1.BackColor = Color.LightSteelBlue;
            formsPlot1.DisplayScale = 1.25F;
            formsPlot1.Dock = DockStyle.Fill;
            formsPlot1.Location = new Point(5, 5);
            formsPlot1.Margin = new Padding(5);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(581, 234);
            formsPlot1.TabIndex = 0;
            // 
            // formsPlot2
            // 
            formsPlot2.BackColor = Color.LightSteelBlue;
            formsPlot2.DisplayScale = 1.25F;
            formsPlot2.Dock = DockStyle.Fill;
            formsPlot2.Location = new Point(596, 5);
            formsPlot2.Margin = new Padding(5);
            formsPlot2.Name = "formsPlot2";
            formsPlot2.Size = new Size(582, 234);
            formsPlot2.TabIndex = 1;
            // 
            // formsPlot3
            // 
            formsPlot3.BackColor = Color.LightSteelBlue;
            formsPlot3.DisplayScale = 1.25F;
            formsPlot3.Dock = DockStyle.Fill;
            formsPlot3.Location = new Point(5, 249);
            formsPlot3.Margin = new Padding(5);
            formsPlot3.Name = "formsPlot3";
            formsPlot3.Size = new Size(581, 235);
            formsPlot3.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(formsPlot4, 1, 1);
            tableLayoutPanel1.Controls.Add(formsPlot1, 0, 0);
            tableLayoutPanel1.Controls.Add(formsPlot3, 0, 1);
            tableLayoutPanel1.Controls.Add(formsPlot2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1183, 489);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // formsPlot4
            // 
            formsPlot4.BackColor = Color.LightSteelBlue;
            formsPlot4.DisplayScale = 2F;
            formsPlot4.Dock = DockStyle.Fill;
            formsPlot4.Location = new Point(594, 247);
            formsPlot4.Name = "formsPlot4";
            formsPlot4.Size = new Size(586, 239);
            formsPlot4.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1183, 489);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private ScottPlot.WinForms.FormsPlot formsPlot2;
        private ScottPlot.WinForms.FormsPlot formsPlot3;
        private TableLayoutPanel tableLayoutPanel1;
        private ScottPlot.WinForms.FormsPlot formsPlot4;
    }
}
