using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GustoMotoApp
{
    public partial class Form_AddPenalty: Form
    {
        public decimal PenaltyAmount { get; private set; } = 0;
        public string PenaltyReason { get; private set; } = "";
        public Form_AddPenalty()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(tb_penaltyAmount.Text, out decimal value) || value < 0)
            {
                MessageBox.Show("Please enter a valid numeric penalty amount.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tb_penaltyReason.Text))
            {
                MessageBox.Show("Please enter a reason for the penalty.");
                return;
            }

            PenaltyAmount = value;
            PenaltyReason = tb_penaltyReason.Text.Trim();
            DialogResult = DialogResult.OK;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
