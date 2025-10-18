namespace ClientApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnList;
        private PictureBox picLogo;
        private ListBox lstTeams;
        private Label lblInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnList = new Button();
            picLogo = new PictureBox();
            lstTeams = new ListBox();
            lblInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();

            txtSearch.Location = new Point(16, 15);
            txtSearch.Size = new Size(200, 23);

            btnSearch.Location = new Point(225, 15);
            btnSearch.Text = "Пошук";

            btnList.Location = new Point(310, 15);
            btnList.Text = "Всі команди";

            lstTeams.Location = new Point(16, 50);
            lstTeams.Size = new Size(150, 150);

            picLogo.Location = new Point(180, 50);
            picLogo.Size = new Size(120, 80);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblInfo.Location = new Point(180, 140);
            lblInfo.Size = new Size(300, 100);

            ClientSize = new Size(500, 260);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnList);
            Controls.Add(lstTeams);
            Controls.Add(picLogo);
            Controls.Add(lblInfo);
            Text = "Football Teams Client";

            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
