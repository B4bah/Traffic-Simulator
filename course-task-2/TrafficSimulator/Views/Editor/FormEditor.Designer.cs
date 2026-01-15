namespace TrafficSimulator.Views.Editor
{
    partial class FormEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEditor));
            panelMap = new Panel();
            toolStrip = new ToolStrip();
            toolStripButtonSave = new ToolStripButton();
            toolStripButtonLoad = new ToolStripButton();
            toolStripButtonAddEntry = new ToolStripButton();
            toolStripButtonAddExit = new ToolStripButton();
            toolStripButtonAddRoad = new ToolStripButton();
            toolStripButtonAddCrossroad = new ToolStripButton();
            toolStripButtonTestScene = new ToolStripButton();
            toolStripButtonStart = new ToolStripButton();
            statusStrip = new StatusStrip();
            statusLabelInfo = new ToolStripStatusLabel();
            toolStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelMap
            // 
            panelMap.BackColor = SystemColors.ControlDark;
            panelMap.BorderStyle = BorderStyle.FixedSingle;
            panelMap.Location = new Point(12, 28);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(600, 600);
            panelMap.TabIndex = 0;
            // 
            // toolStrip
            // 
            toolStrip.Items.AddRange(new ToolStripItem[] { toolStripButtonSave, toolStripButtonLoad, toolStripButtonAddEntry, toolStripButtonAddExit, toolStripButtonAddRoad, toolStripButtonAddCrossroad, toolStripButtonTestScene, toolStripButtonStart });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(884, 25);
            toolStrip.TabIndex = 1;
            // 
            // toolStripButtonSave
            // 
            toolStripButtonSave.Image = (Image)resources.GetObject("toolStripButtonSave.Image");
            toolStripButtonSave.ImageTransparentColor = Color.Magenta;
            toolStripButtonSave.Name = "toolStripButtonSave";
            toolStripButtonSave.Size = new Size(51, 22);
            toolStripButtonSave.Text = "Save";
            // 
            // toolStripButtonLoad
            // 
            toolStripButtonLoad.Image = (Image)resources.GetObject("toolStripButtonLoad.Image");
            toolStripButtonLoad.ImageTransparentColor = Color.Magenta;
            toolStripButtonLoad.Name = "toolStripButtonLoad";
            toolStripButtonLoad.Size = new Size(53, 22);
            toolStripButtonLoad.Text = "Load";
            // 
            // toolStripButtonAddEntry
            // 
            toolStripButtonAddEntry.Image = (Image)resources.GetObject("toolStripButtonAddEntry.Image");
            toolStripButtonAddEntry.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddEntry.Name = "toolStripButtonAddEntry";
            toolStripButtonAddEntry.Size = new Size(79, 22);
            toolStripButtonAddEntry.Text = "Add Entry";
            // 
            // toolStripButtonAddExit
            // 
            toolStripButtonAddExit.Image = (Image)resources.GetObject("toolStripButtonAddExit.Image");
            toolStripButtonAddExit.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddExit.Name = "toolStripButtonAddExit";
            toolStripButtonAddExit.Size = new Size(70, 22);
            toolStripButtonAddExit.Text = "Add Exit";
            // 
            // toolStripButtonAddRoad
            // 
            toolStripButtonAddRoad.Image = (Image)resources.GetObject("toolStripButtonAddRoad.Image");
            toolStripButtonAddRoad.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddRoad.Name = "toolStripButtonAddRoad";
            toolStripButtonAddRoad.Size = new Size(79, 22);
            toolStripButtonAddRoad.Text = "Add Road";
            // 
            // toolStripButtonAddCrossroad
            // 
            toolStripButtonAddCrossroad.Image = (Image)resources.GetObject("toolStripButtonAddCrossroad.Image");
            toolStripButtonAddCrossroad.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddCrossroad.Name = "toolStripButtonAddCrossroad";
            toolStripButtonAddCrossroad.Size = new Size(105, 22);
            toolStripButtonAddCrossroad.Text = "Add Crossroad";
            // 
            // toolStripButtonTestScene
            // 
            toolStripButtonTestScene.Image = (Image)resources.GetObject("toolStripButtonTestScene.Image");
            toolStripButtonTestScene.ImageTransparentColor = Color.Magenta;
            toolStripButtonTestScene.Name = "toolStripButtonTestScene";
            toolStripButtonTestScene.Size = new Size(82, 22);
            toolStripButtonTestScene.Text = "Test Scene";
            // 
            // toolStripButtonStart
            // 
            toolStripButtonStart.Image = (Image)resources.GetObject("toolStripButtonStart.Image");
            toolStripButtonStart.ImageTransparentColor = Color.Magenta;
            toolStripButtonStart.Name = "toolStripButtonStart";
            toolStripButtonStart.Size = new Size(111, 22);
            toolStripButtonStart.Text = "Start Simulation";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabelInfo });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(884, 22);
            statusStrip.TabIndex = 2;
            // 
            // statusLabelInfo
            // 
            statusLabelInfo.Name = "statusLabelInfo";
            statusLabelInfo.Size = new Size(869, 17);
            statusLabelInfo.Spring = true;
            statusLabelInfo.Text = "Ready";
            // 
            // FormEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 661);
            Controls.Add(statusStrip);
            Controls.Add(toolStrip);
            Controls.Add(panelMap);
            Name = "FormEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Traffic Simulator Editor";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMap;
        private ToolStrip toolStrip;
        private ToolStripButton toolStripButtonAddCrossroad;
        private ToolStripButton toolStripButtonSave;
        private ToolStripButton toolStripButtonLoad;
        private ToolStripButton toolStripButtonStart;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabelInfo;
        private ToolStripButton toolStripButtonTestScene;
        private ToolStripButton toolStripButtonAddEntry;
        private ToolStripButton toolStripButtonAddExit;
        private ToolStripButton toolStripButtonAddRoad;
    }
}