namespace Golden_Arcade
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            startButton = new Button();
            outputLabel = new Label();
            SuspendLayout();
            // 
            // startButton
            // 
            startButton.BackColor = Color.Black;
            startButton.Font = new Font("Lucida Sans Unicode", 12F, FontStyle.Regular, GraphicsUnit.Point);
            startButton.ForeColor = Color.White;
            startButton.Location = new Point(305, 144);
            startButton.Name = "startButton";
            startButton.Size = new Size(202, 97);
            startButton.TabIndex = 0;
            startButton.Text = "PLAY GAME";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += button1_Click;
            // 
            // outputLabel
            // 
            outputLabel.Font = new Font("Lucida Sans Unicode", 12F, FontStyle.Regular, GraphicsUnit.Point);
            outputLabel.ForeColor = Color.White;
            outputLabel.Location = new Point(305, 273);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(202, 71);
            outputLabel.TabIndex = 1;
            outputLabel.Text = "Game will start in:";
            outputLabel.TextAlign = ContentAlignment.MiddleCenter;
            outputLabel.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(outputLabel);
            Controls.Add(startButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Golden Arcade";
            Load += Form1_Load;
            ResumeLayout(false);

        }

        #endregion

        private Button startButton;
        private Label outputLabel;
    }
}