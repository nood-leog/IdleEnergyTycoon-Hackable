using System;
using System.Windows.Forms;

namespace IdleEnergyTycoon
{
    public partial class Form1 : Form
    {
        // --- Game State Variables (Easily Hackable) ---
        // Using public fields for max cheat engine visability

        public double CurrentEnergy = 0.0;
        public int ClickPower = 1;

        public int BasicGeneratorLevel = 0;
        public double BasicGeneratorBaseProduction = 1.0;
        public int BasicGeneratorCost = 10;

        public int AdvancedGeneratorLevel = 0;
        public double AdvancedGeneratorBaseProduction = 10.0;
        public int AdvancedGeneratorCost = 100;

        public double GeneratorEfficiency = 1.0; // Multiplier for all generator production
        public double OfflineProductionMultiplier = 1.0; // Another hackable value

        public double GameSpeedMultiplier = 1.0; // Can also be hacked to speed up game

        // We'll track time internally for passive production
        private DateTime _lastUpdateTime;

        public Form1()
        {
            InitializeComponent();
            _lastUpdateTime = DateTime.Now;
            UpdateUI(); // Initial UI update
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initial setup if needed
            gameTimer.Start(); // Ensure timer starts on form load
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan deltaTime = DateTime.Now - _lastUpdateTime;
            _lastUpdateTime = DateTime.Now;

            // Apply game speed multiplier to delta time for passive calculations
            double scaledDeltaSeconds = deltaTime.TotalSeconds * GameSpeedMultiplier;

            double passiveEnergy = CalculatePassiveProduction(scaledDeltaSeconds);
            CurrentEnergy += passiveEnergy;

            UpdateUI();
        }

        private double CalculatePassiveProduction(double deltaSeconds)
        {
            double basicProd = BasicGeneratorLevel * BasicGeneratorBaseProduction;
            double advancedProd = AdvancedGeneratorLevel * AdvancedGeneratorBaseProduction;
            double totalProd = (basicProd + advancedProd) * GeneratorEfficiency * OfflineProductionMultiplier;
            return totalProd * deltaSeconds; // Scale by delta_time
        }

        private void UpdateUI()
        {
            lblCurrentEnergyValue.Text = CurrentEnergy.ToString("F2"); // Format to 2 decimal places
            lblClickPowerValue.Text = ClickPower.ToString();

            lblBasicGenLevelValue.Text = BasicGeneratorLevel.ToString();
            btnBuyBasicGen.Text = $"Buy Basic Generator (Cost: {BasicGeneratorCost})";

            lblAdvancedGenLevelValue.Text = AdvancedGeneratorLevel.ToString();
            btnBuyAdvancedGen.Text = $"Buy Advanced Generator (Cost: {AdvancedGeneratorCost})";

            btnUpgradeClickPower.Text = $"Upgrade Click Power (Cost: {ClickPower * 5})";
            btnUpgradeEfficiency.Text = $"Upgrade Efficiency (Cost: {(int)(GeneratorEfficiency * 100)})";
            btnUpgradeOfflineMultiplier.Text = $"Upgrade Offline Multiplier (Cost: {(int)(OfflineProductionMultiplier * 200)})";
        }

        // --- Button Click Handlers ---

        private void btnClick_Click(object sender, EventArgs e)
        {
            CurrentEnergy += ClickPower;
            UpdateUI();
        }

        private void btnBuyBasicGen_Click(object sender, EventArgs e)
        {
            if (CurrentEnergy >= BasicGeneratorCost)
            {
                CurrentEnergy -= BasicGeneratorCost;
                BasicGeneratorLevel++;
                BasicGeneratorCost = (int)(BasicGeneratorCost * 1.5); // Increase cost for next level
                UpdateUI();
            }
        }

        private void btnBuyAdvancedGen_Click(object sender, EventArgs e)
        {
            if (CurrentEnergy >= AdvancedGeneratorCost)
            {
                CurrentEnergy -= AdvancedGeneratorCost;
                AdvancedGeneratorLevel++;
                AdvancedGeneratorCost = (int)(AdvancedGeneratorCost * 1.8); // Increase cost for next level
                UpdateUI();
            }
        }

        private void btnUpgradeClickPower_Click(object sender, EventArgs e)
        {
            int cost = ClickPower * 5;
            if (CurrentEnergy >= cost)
            {
                CurrentEnergy -= cost;
                ClickPower++;
                UpdateUI();
            }
        }

        private void btnUpgradeEfficiency_Click(object sender, EventArgs e)
        {
            int cost = (int)(GeneratorEfficiency * 100);
            if (CurrentEnergy >= cost)
            {
                CurrentEnergy -= cost;
                GeneratorEfficiency = Math.Round(GeneratorEfficiency + 0.1, 2); // Round to avoid floating point issues
                UpdateUI();
            }
        }

        private void btnUpgradeOfflineMultiplier_Click(object sender, EventArgs e)
        {
            int cost = (int)(OfflineProductionMultiplier * 200);
            if (CurrentEnergy >= cost)
            {
                CurrentEnergy -= cost;
                OfflineProductionMultiplier = Math.Round(OfflineProductionMultiplier + 0.1, 2);
                UpdateUI();
            }
        }
    }
}