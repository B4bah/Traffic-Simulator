//namespace TrafficSimulator.Views.Simulation
//{
//    partial class FormSimulation
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            components = new System.ComponentModel.Container();
//            panelSimulation = new Panel();
//            gameTimer = new System.Windows.Forms.Timer(components);
//            buttonPause = new Button();
//            labelScore = new Label();
//            SuspendLayout();
//            // 
//            // panelSimulation
//            // 
//            panelSimulation.Location = new Point(12, 28);
//            panelSimulation.Name = "panelSimulation";
//            panelSimulation.Size = new Size(600, 600);
//            panelSimulation.TabIndex = 0;
//            // 
//            // gameTimer
//            // 
//            gameTimer.Interval = 200;
//            // 
//            // buttonPause
//            // 
//            buttonPause.Location = new Point(797, 12);
//            buttonPause.Name = "buttonPause";
//            buttonPause.Size = new Size(75, 23);
//            buttonPause.TabIndex = 1;
//            buttonPause.Text = "Pause";
//            buttonPause.UseVisualStyleBackColor = true;
//            // 
//            // labelScore
//            // 
//            labelScore.AutoSize = true;
//            labelScore.Location = new Point(12, 9);
//            labelScore.Name = "labelScore";
//            labelScore.Size = new Size(48, 15);
//            labelScore.TabIndex = 2;
//            labelScore.Text = "Score: 0";
//            // 
//            // FormSimulation
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(884, 661);
//            Controls.Add(labelScore);
//            Controls.Add(buttonPause);
//            Controls.Add(panelSimulation);
//            Name = "FormSimulation";
//            StartPosition = FormStartPosition.CenterScreen;
//            Text = "Traffic Simulator - Live";
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private Panel panelSimulation;
//        private System.Windows.Forms.Timer gameTimer;
//        private Button buttonPause;
//        private Label labelScore;
//    }
//}