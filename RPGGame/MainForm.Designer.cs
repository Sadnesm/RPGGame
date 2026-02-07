namespace RPGGame
{
    partial class MainForm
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
            lblLocationName = new Label();
            rtbDescription = new RichTextBox();
            lbObjects = new ListBox();
            lblStats = new Label();
            lbInventory = new ListBox();
            btnUseItem = new Button();
            btnDropItem = new Button();
            btnNorth = new Button();
            btnSouth = new Button();
            btnEast = new Button();
            btnWest = new Button();
            btnInteract = new Button();
            rtbLog = new RichTextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblLocationName
            // 
            lblLocationName.AutoSize = true;
            lblLocationName.Location = new Point(12, 9);
            lblLocationName.Name = "lblLocationName";
            lblLocationName.Size = new Size(140, 20);
            lblLocationName.TabIndex = 0;
            lblLocationName.Text = "Название локации";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(12, 44);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.ReadOnly = true;
            rtbDescription.Size = new Size(251, 189);
            rtbDescription.TabIndex = 1;
            rtbDescription.Text = "";
            // 
            // lbObjects
            // 
            lbObjects.FormattingEnabled = true;
            lbObjects.Location = new Point(279, 44);
            lbObjects.Name = "lbObjects";
            lbObjects.Size = new Size(123, 184);
            lbObjects.TabIndex = 2;
            // 
            // lblStats
            // 
            lblStats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStats.AutoSize = true;
            lblStats.Location = new Point(10, 330);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(181, 20);
            lblStats.TabIndex = 3;
            lblStats.Text = "Здоровье: 100 | Атака: 10";
            // 
            // lbInventory
            // 
            lbInventory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbInventory.FormattingEnabled = true;
            lbInventory.Location = new Point(223, 330);
            lbInventory.Name = "lbInventory";
            lbInventory.Size = new Size(150, 124);
            lbInventory.TabIndex = 4;
            // 
            // btnUseItem
            // 
            btnUseItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUseItem.Location = new Point(10, 364);
            btnUseItem.Name = "btnUseItem";
            btnUseItem.Size = new Size(94, 29);
            btnUseItem.TabIndex = 5;
            btnUseItem.Text = "Использовать";
            btnUseItem.UseVisualStyleBackColor = true;
            btnUseItem.Click += btnUseItem_Click;
            // 
            // btnDropItem
            // 
            btnDropItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDropItem.Location = new Point(111, 364);
            btnDropItem.Name = "btnDropItem";
            btnDropItem.Size = new Size(94, 29);
            btnDropItem.TabIndex = 6;
            btnDropItem.Text = "Выбросить";
            btnDropItem.UseVisualStyleBackColor = true;
            btnDropItem.Click += btnDropItem_Click;
            // 
            // btnNorth
            // 
            btnNorth.Location = new Point(523, 55);
            btnNorth.Name = "btnNorth";
            btnNorth.Size = new Size(94, 29);
            btnNorth.TabIndex = 7;
            btnNorth.Text = "Север";
            btnNorth.UseVisualStyleBackColor = true;
            btnNorth.Click += btnNorth_Click;
            // 
            // btnSouth
            // 
            btnSouth.Location = new Point(523, 125);
            btnSouth.Name = "btnSouth";
            btnSouth.Size = new Size(94, 29);
            btnSouth.TabIndex = 8;
            btnSouth.Text = "Юг";
            btnSouth.UseVisualStyleBackColor = true;
            btnSouth.Click += btnSouth_Click;
            // 
            // btnEast
            // 
            btnEast.Location = new Point(602, 90);
            btnEast.Name = "btnEast";
            btnEast.Size = new Size(94, 29);
            btnEast.TabIndex = 9;
            btnEast.Text = "Восток";
            btnEast.UseVisualStyleBackColor = true;
            btnEast.Click += btnEast_Click;
            // 
            // btnWest
            // 
            btnWest.Location = new Point(437, 90);
            btnWest.Name = "btnWest";
            btnWest.Size = new Size(94, 29);
            btnWest.TabIndex = 10;
            btnWest.Text = "Запад";
            btnWest.UseVisualStyleBackColor = true;
            btnWest.Click += btnWest_Click;
            // 
            // btnInteract
            // 
            btnInteract.Location = new Point(437, 199);
            btnInteract.Name = "btnInteract";
            btnInteract.Size = new Size(170, 29);
            btnInteract.TabIndex = 11;
            btnInteract.Text = "Взаимодействовать";
            btnInteract.UseVisualStyleBackColor = true;
            btnInteract.Click += btnInteract_Click;
            // 
            // rtbLog
            // 
            rtbLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            rtbLog.Location = new Point(10, 416);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(195, 47);
            rtbLog.TabIndex = 12;
            rtbLog.Text = "";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.Location = new Point(437, 425);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(144, 29);
            btnSave.TabIndex = 13;
            btnSave.Text = "Сохранить игру";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(715, 476);
            Controls.Add(btnSave);
            Controls.Add(rtbLog);
            Controls.Add(btnInteract);
            Controls.Add(btnWest);
            Controls.Add(btnEast);
            Controls.Add(btnSouth);
            Controls.Add(btnNorth);
            Controls.Add(btnDropItem);
            Controls.Add(btnUseItem);
            Controls.Add(lbInventory);
            Controls.Add(lblStats);
            Controls.Add(lbObjects);
            Controls.Add(rtbDescription);
            Controls.Add(lblLocationName);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLocationName;
        private RichTextBox rtbDescription;
        private ListBox lbObjects;
        private Label lblStats;
        private ListBox lbInventory;
        private Button btnUseItem;
        private Button btnDropItem;
        private Button btnNorth;
        private Button btnSouth;
        private Button btnEast;
        private Button btnWest;
        private Button btnInteract;
        private RichTextBox rtbLog;
        private Button btnSave;
    }
}
