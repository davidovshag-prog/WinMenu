namespace WinMenu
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
            msMain = new MenuStrip();
            msMainFile = new ToolStripMenuItem();
            msMain_FileExit = new ToolStripMenuItem();
            smOperation = new ToolStripMenuItem();
            smMain_OperationsCreateUser = new ToolStripMenuItem();
            msMain.SuspendLayout();
            SuspendLayout();
            // 
            // msMain
            // 
            msMain.ImageScalingSize = new Size(24, 24);
            msMain.Items.AddRange(new ToolStripItem[] { msMainFile, smOperation });
            msMain.Location = new Point(0, 0);
            msMain.Name = "msMain";
            msMain.Size = new Size(800, 33);
            msMain.TabIndex = 0;
            msMain.Text = "menuStrip1";
            // 
            // msMainFile
            // 
            msMainFile.DropDownItems.AddRange(new ToolStripItem[] { msMain_FileExit });
            msMainFile.Name = "msMainFile";
            msMainFile.Size = new Size(54, 29);
            msMainFile.Text = "File";
            // 
            // msMain_FileExit
            // 
            msMain_FileExit.Name = "msMain_FileExit";
            msMain_FileExit.ShortcutKeys = Keys.Control | Keys.X;
            msMain_FileExit.Size = new Size(270, 34);
            msMain_FileExit.Text = "Exit";
            msMain_FileExit.Click += msMain_FileExit_Click;
            // 
            // smOperation
            // 
            smOperation.DropDownItems.AddRange(new ToolStripItem[] { smMain_OperationsCreateUser });
            smOperation.Name = "smOperation";
            smOperation.Size = new Size(116, 29);
            smOperation.Text = "Operations";
            // 
            // smMain_OperationsCreateUser
            // 
            smMain_OperationsCreateUser.Name = "smMain_OperationsCreateUser";
            smMain_OperationsCreateUser.Size = new Size(270, 34);
            smMain_OperationsCreateUser.Text = "CreateUser";
            smMain_OperationsCreateUser.Click += smMain_OperationsCreateUser_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(msMain);
            MainMenuStrip = msMain;
            Name = "MainForm";
            Text = "MainForm";
            FormClosing += MainForm_FormClosing;
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMain;
        private ToolStripMenuItem msMainFile;
        private ToolStripMenuItem msMain_FileExit;
        private ToolStripMenuItem smOperation;
        private ToolStripMenuItem smMain_OperationsCreateUser;
    }
}