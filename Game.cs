using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using EZInput;

class GameObject
{
    public Rectangle Bounds;
    public GameObject(Rectangle bounds) { Bounds = bounds; }
    public void Move(int x, int y) { Bounds.Offset(x, y); }
}

class Enemy : GameObject
{
    public int DeathTicks;
    public Enemy(int x, int y) : base(new Rectangle(x, y, 54, 42)) { }
}

class Shot : GameObject
{
    public bool FromPlayer;
    public Shot(int x, int y, bool fromPlayer) : base(new Rectangle(x, y, 8, 22))
    {
        FromPlayer = fromPlayer;
    }
}

class RelayForm : Form
{
    const int WidthPixels = 720, HeightPixels = 540;
    readonly Timer clock = new Timer();
    readonly List<Enemy> enemies = new List<Enemy>();
    readonly List<Shot> shots = new List<Shot>();
    readonly Random random = new Random();
    readonly Dictionary<string, Image> art = new Dictionary<string, Image>();
    readonly GameObject ship = new GameObject(new Rectangle(330, 470, 60, 48));
    enum Screen { Playing, Won, Lost }
    Screen screen;
    int level, health, score, patrolDirection, enemySpeed, fireDelay, fireTicks, cooldown;
    bool sound = true;
    string enemyArt;
    public RelayForm(int difficulty)
    {
        Text = "Last Relay - " + HomeForm.ModeName(difficulty);
        ClientSize = new Size(WidthPixels, HeightPixels);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        foreach (string file in Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources"), "*", SearchOption.AllDirectories))
            art.Add(Path.GetFileNameWithoutExtension(file), Image.FromFile(file));
        KeyPreview = true;
        health = 100;
        screen = Screen.Playing;
        StartLevel(difficulty);
        clock.Interval = 30;
        clock.Tick += delegate { UpdateGame(); Invalidate(); };
        KeyDown += delegate(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.M) sound = !sound;
            if (e.KeyCode == Keys.Enter && screen != Screen.Playing) Close();
        };
        clock.Start();
    }

    void StartLevel(int stage)
    {
        level = stage;
        enemies.Clear();
        shots.Clear();
        ship.Bounds.X = 330;
        cooldown = fireTicks = 0;
        patrolDirection = 1;
        enemySpeed = stage + 1;
        fireDelay = 65 - 15 * stage;
        string[] colors = { "enemyGreen4", "enemyRed3", "enemyBlack5" };
        enemyArt = colors[stage - 1];
        for (int i = 0; i < stage + 2; i++)
            enemies.Add(new Enemy(70 + i * 90, 88 + (i % 2) * 44));
    }

    void UpdateGame()
    {
        if (screen != Screen.Playing || !ContainsFocus) return;
        if (Keyboard.IsKeyPressed(Key.LeftArrow)) ship.Move(-7, 0);
        if (Keyboard.IsKeyPressed(Key.RightArrow)) ship.Move(7, 0);
        ship.Bounds.X = Math.Max(0, Math.Min(WidthPixels - ship.Bounds.Width, ship.Bounds.X));
        if (cooldown > 0) cooldown--;
        if (cooldown == 0 && Keyboard.IsKeyPressed(Key.Space))
        {
            shots.Add(new Shot(ship.Bounds.X + 26, ship.Bounds.Y - 22, true));
            cooldown = 7;
        }
        UpdatePatrol();
        UpdateShots();
        if (health == 0) screen = Screen.Lost;
        else if (enemies.Count == 0)
        {
            screen = Screen.Won;
        }
    }

    void UpdatePatrol()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            if (enemy.DeathTicks > 0)
            {
                enemy.DeathTicks--;
                if (enemy.DeathTicks == 0) enemies.RemoveAt(i);
            }
        }
        foreach (Enemy enemy in enemies)
        {
            int nextX = enemy.Bounds.X + patrolDirection * enemySpeed;
            if (enemy.DeathTicks == 0 && (nextX < 0 || nextX + enemy.Bounds.Width > WidthPixels))
            {
                patrolDirection *= -1;
                break;
            }
        }
        List<Enemy> alive = new List<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            if (enemy.DeathTicks > 0) continue;
            enemy.Move(patrolDirection * enemySpeed, 0);
            alive.Add(enemy);
        }
        fireTicks++;
        if (fireTicks >= fireDelay && alive.Count > 0)
        {
            Enemy shooter = alive[random.Next(alive.Count)];
            shots.Add(new Shot(shooter.Bounds.X + 23, shooter.Bounds.Bottom, false));
            fireTicks = 0;
        }
    }

    void UpdateShots()
    {
        // Walk backwards so removing a shot never skips the next one.
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            Shot shot = shots[i];
            shot.Move(0, shot.FromPlayer ? -12 : 6);
            bool remove = shot.Bounds.Bottom < 0 || shot.Bounds.Top > HeightPixels;
            if (shot.FromPlayer)
            {
                foreach (Enemy enemy in enemies)
                {
                    if (enemy.DeathTicks == 0 && shot.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        enemy.DeathTicks = 8;
                        score += 10;
                        if (sound) SystemSounds.Asterisk.Play();
                        remove = true;
                        break;
                    }
                }
            }
            else if (shot.Bounds.IntersectsWith(ship.Bounds))
            {
                health = Math.Max(0, health - 20);
                remove = true;
            }
            if (remove) shots.RemoveAt(i);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        string backdrop = "Background-2-Stars";
        if (screen == Screen.Won) backdrop = "GameWin";
        if (screen == Screen.Lost) backdrop = "GameOver";
        g.DrawImage(art[backdrop], ClientRectangle);
        if (screen != Screen.Playing)
        {
            g.FillRectangle(Brushes.Black, 85, 292, 550, 192);
            g.FillRectangle(Brushes.Turquoise, 85, 292, 550, 3);
            g.DrawString("ORBITAL COMMUNICATIONS   /   MISSION CONTROL", SystemFonts.MessageBoxFont, Brushes.Turquoise, 110, 315);
            string title = screen == Screen.Won ? "Signal delivered" : "Signal lost";
            using (Font heading = new Font(FontFamily.GenericSansSerif, 24, FontStyle.Bold))
                g.DrawString(title, heading, Brushes.White, 108, 348);
            string detail = "Final score  " + score;
            g.DrawString(detail, SystemFonts.MessageBoxFont, Brushes.White, 110, 406);
            g.DrawString("Enter  Return home     Arrows  Move     Space  Fire     M  Sound " + (sound ? "on" : "off"), SystemFonts.MessageBoxFont, Brushes.White, 110, 440);
            return;
        }
        g.DrawImage(art["playerShip3_orange"], ship.Bounds);
        foreach (Enemy enemy in enemies)
        {
            Rectangle box = enemy.Bounds;
            if (enemy.DeathTicks > 0) box.Inflate(-(8 - enemy.DeathTicks) * 3, -(8 - enemy.DeathTicks) * 2);
            g.DrawImage(art[enemyArt], box);
        }
        foreach (Shot shot in shots)
            g.DrawImage(art[shot.FromPlayer ? "laserGreen01" : "enemyLaser01"], shot.Bounds);
        g.FillRectangle(Brushes.MidnightBlue, 0, 0, WidthPixels, 44);
        g.FillRectangle(Brushes.Turquoise, 0, 42, WidthPixels, 2);
        g.FillRectangle(Brushes.DimGray, 562, 18, 130, 8);
        g.FillRectangle(Brushes.Turquoise, 562, 18, health * 130 / 100, 8);
        g.DrawImage(art["ufoYellow"], 14, 8, 30, 27);
        g.DrawString("LAST RELAY     " + HomeForm.ModeName(level) + "       SCORE  " + score + "       HULL  " + health + "%", SystemFonts.MessageBoxFont, Brushes.White, 55, 15);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            clock.Dispose();
            foreach (Image image in art.Values) image.Dispose();
        }
        base.Dispose(disposing);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new HomeForm());
    }
}
