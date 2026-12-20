using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

class HomeForm : Form
{
    int selected = 1;
    readonly Image stars, shipImage;
    public static string ModeName(int mode)
    {
        return new string[] { "Easy", "Medium", "Hard" }[mode - 1];
    }

    public HomeForm()
    {
        Text = "Last Relay";
        ClientSize = new Size(720, 540);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        stars = Image.FromFile(Path.Combine(root, "Background", "background-with-stars.jpg"));
        shipImage = Image.FromFile(Path.Combine(root, "playerShip", "playerShip3_orange.png"));
        Button start = MakeButton("Start", 48, 393);
        Button difficulty = MakeButton("Difficulty", 261, 393);
        Button controls = MakeButton("Controls", 474, 393);
        Controls.AddRange(new Control[] { start, difficulty, controls });
        start.Click += delegate { using (var game = new RelayForm(selected)) game.ShowDialog(this); };
        difficulty.Click += delegate { ChooseDifficulty(); };
        controls.Click += delegate { ShowControls(); };
    }

    static Button MakeButton(string text, int x, int y)
    {
        var button = new Button();
        button.Text = text;
        button.Bounds = new Rectangle(x, y, 198, 57);
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.PaleTurquoise;
        button.BackColor = Color.FromArgb(18, 31, 47);
        button.FlatAppearance.BorderColor = Color.Turquoise;
        button.FlatAppearance.MouseOverBackColor = Color.DarkSlateGray;
        button.Cursor = Cursors.Hand;
        button.Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
        return button;
    }

    static Form MakeDialog(string title)
    {
        var dialog = new Form();
        dialog.Text = title;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.ClientSize = new Size(540, 350);
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.MaximizeBox = dialog.MinimizeBox = false;
        dialog.BackColor = Color.FromArgb(12, 24, 40);
        return dialog;
    }

    static Label Caption(string text, int x, int y, int size)
    {
        return new Label { Text = text, Left = x, Top = y, AutoSize = true,
            ForeColor = Color.WhiteSmoke, Font = new Font(FontFamily.GenericSansSerif, size) };
    }

    void ChooseDifficulty()
    {
        using (Form dialog = MakeDialog("Select difficulty"))
        {
            dialog.Controls.Add(Caption("Choose your patrol", 26, 24, 21));
            for (int i = 1; i <= 3; i++)
            {
                int mode = i;
                Button option = MakeButton(ModeName(mode), 30, 86 + (i - 1) * 78);
                if (mode == selected) option.BackColor = Color.DarkSlateGray;
                dialog.Controls.Add(option);
                dialog.Controls.Add(Caption((mode + 2) + " drones", 260, option.Top + 16, 14));
                option.Click += delegate { selected = mode; dialog.Close(); };
            }
            dialog.ShowDialog(this);
            Invalidate();
        }
    }

    void ShowControls()
    {
        using (Form dialog = MakeDialog("Flight controls"))
        {
            dialog.Controls.Add(Caption("Flight controls", 26, 24, 21));
            string[] keys = { "←", "→", "Space", "M" };
            string[] actions = { "Move left", "Move right", "Fire (hold for repeated shots)", "Toggle sound" };
            for (int i = 0; i < keys.Length; i++)
            {
                dialog.Controls.Add(Caption(keys[i], 32, 84 + 42 * i, 14));
                dialog.Controls.Add(Caption(actions[i], 160, 84 + 42 * i, 14));
            }
            Button back = MakeButton("Back", 30, 267);
            back.Click += delegate { dialog.Close(); };
            dialog.Controls.Add(back);
            dialog.CancelButton = back;
            dialog.ShowDialog(this);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { stars.Dispose(); shipImage.Dispose(); }
        base.Dispose(disposing);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.DrawImage(stars, ClientRectangle);
        using (var shade = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,
            Color.FromArgb(243, 8, 20, 34), Color.FromArgb(134, 11, 24, 43), 12f))
            g.FillRectangle(shade, ClientRectangle);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (Pen orbit = new Pen(Color.FromArgb(100, 111, 198, 198)))
        {
            g.DrawEllipse(orbit, 418, 57, 225, 225);
            g.DrawEllipse(orbit, 391, 30, 279, 279);
            g.DrawArc(Pens.Turquoise, 391, 30, 279, 279, 210, 65);
            g.FillEllipse(Brushes.Turquoise, 524, 26, 8, 8);
        }
        g.DrawImage(shipImage, 469, 117, 128, 103);
        using (Font title = new Font(FontFamily.GenericSansSerif, 55, FontStyle.Bold, GraphicsUnit.Pixel))
        using (Font body = new Font(FontFamily.GenericSansSerif, 16, GraphicsUnit.Pixel))
        {
            g.DrawString("LAST", title, Brushes.WhiteSmoke, 43, 66);
            g.DrawString("RELAY", title, Brushes.Turquoise, 43, 123);
            g.DrawString("Clear the patrols. Restore the signal.", body, Brushes.WhiteSmoke, 48, 223);
            g.DrawLine(Pens.SlateGray, 48, 327, 672, 327);
            g.DrawString("Difficulty   /   " + ModeName(selected) + "", body, Brushes.WhiteSmoke, 48, 351);
            
        }
    }

}
