namespace IdleEnergyTycoon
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
            this.components = new System.ComponentModel.Container();
            this.lblStaticCurrentEnergyText = new System.Windows.Forms.Label();
            this.lblCurrentEnergyValue = new System.Windows.Forms.Label();
            this.btnClick = new System.Windows.Forms.Button();
            this.lblStaticClickPowerText = new System.Windows.Forms.Label();
            this.lblClickPowerValue = new System.Windows.Forms.Label();
            this.lblBasicGenHeader = new System.Windows.Forms.Label();
            this.lblAdvancedGenHeader = new System.Windows.Forms.Label();
            this.lblUpgradesHeader = new System.Windows.Forms.Label();
            this.lblBasicGenLevelText = new System.Windows.Forms.Label();
            this.lblBasicGenLevelValue = new System.Windows.Forms.Label();
            this.btnBuyBasicGen = new System.Windows.Forms.Button();
            this.lblAdvancedGenLevelText = new System.Windows.Forms.Label();
            this.lblAdvancedGenLevelValue = new System.Windows.Forms.Label();
            this.btnBuyAdvancedGen = new System.Windows.Forms.Button();
            this.btnUpgradeClickPower = new System.Windows.Forms.Button();
            this.btnUpgradeEfficiency = new System.Windows.Forms.Button();
            this.btnUpgradeOfflineMultiplier = new System.Windows.Forms.Button();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblStaticCurrentEnergyText
            // 
            this.lblStaticCurrentEnergyText.AutoSize = true;
            this.lblStaticCurrentEnergyText.Location = new System.Drawing.Point(12, 23);
            this.lblStaticCurrentEnergyText.Name = "lblStaticCurrentEnergyText";
            this.lblStaticCurrentEnergyText.Size = new System.Drawing.Size(95, 16);
            this.lblStaticCurrentEnergyText.TabIndex = 0;
            this.lblStaticCurrentEnergyText.Text = "Current Energy";
            // 
            // lblCurrentEnergyValue
            // 
            this.lblCurrentEnergyValue.AutoSize = true;
            this.lblCurrentEnergyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentEnergyValue.Location = new System.Drawing.Point(113, 9);
            this.lblCurrentEnergyValue.Name = "lblCurrentEnergyValue";
            this.lblCurrentEnergyValue.Size = new System.Drawing.Size(97, 46);
            this.lblCurrentEnergyValue.TabIndex = 1;
            this.lblCurrentEnergyValue.Text = "0.00";
            // 
            // btnClick
            // 
            this.btnClick.Location = new System.Drawing.Point(12, 58);
            this.btnClick.Name = "btnClick";
            this.btnClick.Size = new System.Drawing.Size(185, 31);
            this.btnClick.TabIndex = 2;
            this.btnClick.Text = "Generate Energy (Click)";
            this.btnClick.UseVisualStyleBackColor = true;
            this.btnClick.Click += new System.EventHandler(this.btnClick_Click);
            // 
            // lblStaticClickPowerText
            // 
            this.lblStaticClickPowerText.AutoSize = true;
            this.lblStaticClickPowerText.Location = new System.Drawing.Point(12, 100);
            this.lblStaticClickPowerText.Name = "lblStaticClickPowerText";
            this.lblStaticClickPowerText.Size = new System.Drawing.Size(80, 16);
            this.lblStaticClickPowerText.TabIndex = 3;
            this.lblStaticClickPowerText.Text = "Click Power:";
            // 
            // lblClickPowerValue
            // 
            this.lblClickPowerValue.AutoSize = true;
            this.lblClickPowerValue.Location = new System.Drawing.Point(98, 100);
            this.lblClickPowerValue.Name = "lblClickPowerValue";
            this.lblClickPowerValue.Size = new System.Drawing.Size(14, 16);
            this.lblClickPowerValue.TabIndex = 4;
            this.lblClickPowerValue.Text = "1";
            // 
            // lblBasicGenHeader
            // 
            this.lblBasicGenHeader.AutoSize = true;
            this.lblBasicGenHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasicGenHeader.Location = new System.Drawing.Point(39, 191);
            this.lblBasicGenHeader.Name = "lblBasicGenHeader";
            this.lblBasicGenHeader.Size = new System.Drawing.Size(201, 20);
            this.lblBasicGenHeader.TabIndex = 5;
            this.lblBasicGenHeader.Text = "--- Basic Generator ---";
            // 
            // lblAdvancedGenHeader
            // 
            this.lblAdvancedGenHeader.AutoSize = true;
            this.lblAdvancedGenHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdvancedGenHeader.Location = new System.Drawing.Point(309, 191);
            this.lblAdvancedGenHeader.Name = "lblAdvancedGenHeader";
            this.lblAdvancedGenHeader.Size = new System.Drawing.Size(234, 20);
            this.lblAdvancedGenHeader.TabIndex = 6;
            this.lblAdvancedGenHeader.Text = "--- Advanced Generator ---";
            // 
            // lblUpgradesHeader
            // 
            this.lblUpgradesHeader.AutoSize = true;
            this.lblUpgradesHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpgradesHeader.Location = new System.Drawing.Point(344, 9);
            this.lblUpgradesHeader.Name = "lblUpgradesHeader";
            this.lblUpgradesHeader.Size = new System.Drawing.Size(143, 20);
            this.lblUpgradesHeader.TabIndex = 7;
            this.lblUpgradesHeader.Text = "--- Upgrades ---";
            // 
            // lblBasicGenLevelText
            // 
            this.lblBasicGenLevelText.AutoSize = true;
            this.lblBasicGenLevelText.Location = new System.Drawing.Point(12, 116);
            this.lblBasicGenLevelText.Name = "lblBasicGenLevelText";
            this.lblBasicGenLevelText.Size = new System.Drawing.Size(146, 16);
            this.lblBasicGenLevelText.TabIndex = 8;
            this.lblBasicGenLevelText.Text = "Basic Generator Level: ";
            // 
            // lblBasicGenLevelValue
            // 
            this.lblBasicGenLevelValue.AutoSize = true;
            this.lblBasicGenLevelValue.Location = new System.Drawing.Point(164, 116);
            this.lblBasicGenLevelValue.Name = "lblBasicGenLevelValue";
            this.lblBasicGenLevelValue.Size = new System.Drawing.Size(14, 16);
            this.lblBasicGenLevelValue.TabIndex = 9;
            this.lblBasicGenLevelValue.Text = "0";
            // 
            // btnBuyBasicGen
            // 
            this.btnBuyBasicGen.Location = new System.Drawing.Point(15, 214);
            this.btnBuyBasicGen.Name = "btnBuyBasicGen";
            this.btnBuyBasicGen.Size = new System.Drawing.Size(262, 31);
            this.btnBuyBasicGen.TabIndex = 10;
            this.btnBuyBasicGen.Text = "Buy Basic Generator (Cost: 10)";
            this.btnBuyBasicGen.UseVisualStyleBackColor = true;
            this.btnBuyBasicGen.Click += new System.EventHandler(this.btnBuyBasicGen_Click);
            // 
            // lblAdvancedGenLevelText
            // 
            this.lblAdvancedGenLevelText.AutoSize = true;
            this.lblAdvancedGenLevelText.Location = new System.Drawing.Point(12, 132);
            this.lblAdvancedGenLevelText.Name = "lblAdvancedGenLevelText";
            this.lblAdvancedGenLevelText.Size = new System.Drawing.Size(174, 16);
            this.lblAdvancedGenLevelText.TabIndex = 11;
            this.lblAdvancedGenLevelText.Text = "Advanced Generator Level: ";
            // 
            // lblAdvancedGenLevelValue
            // 
            this.lblAdvancedGenLevelValue.AutoSize = true;
            this.lblAdvancedGenLevelValue.Location = new System.Drawing.Point(192, 132);
            this.lblAdvancedGenLevelValue.Name = "lblAdvancedGenLevelValue";
            this.lblAdvancedGenLevelValue.Size = new System.Drawing.Size(14, 16);
            this.lblAdvancedGenLevelValue.TabIndex = 12;
            this.lblAdvancedGenLevelValue.Text = "0";
            // 
            // btnBuyAdvancedGen
            // 
            this.btnBuyAdvancedGen.Location = new System.Drawing.Point(283, 214);
            this.btnBuyAdvancedGen.Name = "btnBuyAdvancedGen";
            this.btnBuyAdvancedGen.Size = new System.Drawing.Size(282, 31);
            this.btnBuyAdvancedGen.TabIndex = 13;
            this.btnBuyAdvancedGen.Text = "Buy Advanced Generator (Cost: 100)";
            this.btnBuyAdvancedGen.UseVisualStyleBackColor = true;
            this.btnBuyAdvancedGen.Click += new System.EventHandler(this.btnBuyAdvancedGen_Click);
            // 
            // btnUpgradeClickPower
            // 
            this.btnUpgradeClickPower.Location = new System.Drawing.Point(283, 32);
            this.btnUpgradeClickPower.Name = "btnUpgradeClickPower";
            this.btnUpgradeClickPower.Size = new System.Drawing.Size(272, 31);
            this.btnUpgradeClickPower.TabIndex = 14;
            this.btnUpgradeClickPower.Text = "Upgrade Click Power (Cost: 5)";
            this.btnUpgradeClickPower.UseVisualStyleBackColor = true;
            this.btnUpgradeClickPower.Click += new System.EventHandler(this.btnUpgradeClickPower_Click);
            // 
            // btnUpgradeEfficiency
            // 
            this.btnUpgradeEfficiency.Location = new System.Drawing.Point(283, 69);
            this.btnUpgradeEfficiency.Name = "btnUpgradeEfficiency";
            this.btnUpgradeEfficiency.Size = new System.Drawing.Size(272, 31);
            this.btnUpgradeEfficiency.TabIndex = 15;
            this.btnUpgradeEfficiency.Text = "Upgrade Efficiency (Cost: 100)";
            this.btnUpgradeEfficiency.UseVisualStyleBackColor = true;
            this.btnUpgradeEfficiency.Click += new System.EventHandler(this.btnUpgradeEfficiency_Click);
            // 
            // btnUpgradeOfflineMultiplier
            // 
            this.btnUpgradeOfflineMultiplier.Location = new System.Drawing.Point(283, 106);
            this.btnUpgradeOfflineMultiplier.Name = "btnUpgradeOfflineMultiplier";
            this.btnUpgradeOfflineMultiplier.Size = new System.Drawing.Size(272, 31);
            this.btnUpgradeOfflineMultiplier.TabIndex = 16;
            this.btnUpgradeOfflineMultiplier.Text = "Upgrade Offline Multiplier (Cost: 200)";
            this.btnUpgradeOfflineMultiplier.UseVisualStyleBackColor = true;
            this.btnUpgradeOfflineMultiplier.Click += new System.EventHandler(this.btnUpgradeOfflineMultiplier_Click);
            // 
            // gameTimer
            // 
            this.gameTimer.Enabled = true;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 257);
            this.Controls.Add(this.btnUpgradeOfflineMultiplier);
            this.Controls.Add(this.btnUpgradeEfficiency);
            this.Controls.Add(this.btnUpgradeClickPower);
            this.Controls.Add(this.btnBuyAdvancedGen);
            this.Controls.Add(this.lblAdvancedGenLevelValue);
            this.Controls.Add(this.lblAdvancedGenLevelText);
            this.Controls.Add(this.btnBuyBasicGen);
            this.Controls.Add(this.lblBasicGenLevelValue);
            this.Controls.Add(this.lblBasicGenLevelText);
            this.Controls.Add(this.lblUpgradesHeader);
            this.Controls.Add(this.lblAdvancedGenHeader);
            this.Controls.Add(this.lblBasicGenHeader);
            this.Controls.Add(this.lblClickPowerValue);
            this.Controls.Add(this.lblStaticClickPowerText);
            this.Controls.Add(this.btnClick);
            this.Controls.Add(this.lblCurrentEnergyValue);
            this.Controls.Add(this.lblStaticCurrentEnergyText);
            this.Name = "Form1";
            this.Text = "Idle Energy Tycoon (Hackable)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblStaticCurrentEnergyText;
        private System.Windows.Forms.Label lblCurrentEnergyValue;
        private System.Windows.Forms.Button btnClick;
        private System.Windows.Forms.Label lblStaticClickPowerText;
        private System.Windows.Forms.Label lblClickPowerValue;
        private System.Windows.Forms.Label lblBasicGenHeader;
        private System.Windows.Forms.Label lblAdvancedGenHeader;
        private System.Windows.Forms.Label lblUpgradesHeader;
        private System.Windows.Forms.Label lblBasicGenLevelText;
        private System.Windows.Forms.Label lblBasicGenLevelValue;
        private System.Windows.Forms.Button btnBuyBasicGen;
        private System.Windows.Forms.Label lblAdvancedGenLevelText;
        private System.Windows.Forms.Label lblAdvancedGenLevelValue;
        private System.Windows.Forms.Button btnBuyAdvancedGen;
        private System.Windows.Forms.Button btnUpgradeClickPower;
        private System.Windows.Forms.Button btnUpgradeEfficiency;
        private System.Windows.Forms.Button btnUpgradeOfflineMultiplier;
        private System.Windows.Forms.Timer gameTimer;
    }
}