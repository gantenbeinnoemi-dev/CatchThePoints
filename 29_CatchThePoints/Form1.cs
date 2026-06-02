namespace _29_CatchThePoints;

using System.Security.Cryptography.X509Certificates;
using Timer = System.Windows.Forms.Timer;
public partial class Form1 : Form
{
    readonly List<Point> allPoints = new List<Point>();

    public const int FormSize = 700;
    const int DropPointTimersecond = 1000;
    const int MovePointTimersecond = 40;
    const int MovePointSpeed = 1;
    

    readonly static Random random = new Random();

    int score = 0;
    bool reduceDropPointTimerInterval = false;

    Timer dropPointTimer = new Timer() { Interval = DropPointTimersecond };
    Timer movePointTimer = new Timer() { Interval = MovePointTimersecond };
    public Form1()
    {
        // Window settings
        Text = $"CtP - Punktestand: {score}";
        Size = new Size(FormSize, FormSize);

        dropPointTimer.Tick += DropPointTimer_Tick;
        movePointTimer.Tick += MovePointTimer_Tick;
        KeyDown += Form1_KeyDown;

    }

    private void MovePointTimer_Tick(object? sender, EventArgs e)
    {
        foreach (Point point in allPoints)
        {
            if (point.Start == Startposition.TopLeft)
            {
                point.Left += MovePointSpeed;
                point.Top += MovePointSpeed;
            }
            else if (point.Start == Startposition.TopRight)
            {
                point.Left -= MovePointSpeed;
                point.Top += MovePointSpeed;
            }
            else if (point.Start == Startposition.BottomLeft)
            {
                point.Left += MovePointSpeed;
                point.Top -= MovePointSpeed;
            }
            else if (point.Start == Startposition.BottomRight)
            {
                point.Left -= MovePointSpeed;
                point.Top -= MovePointSpeed;
            }
        }
    }

    // Spiel wird gestartet
    private void InitGame()
    {
        Controls.Clear();
        allPoints.Clear();
        score = 0;
        Text = $"CtP - Punktestand: {score}";
        dropPointTimer.Interval = DropPointTimersecond;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        // Start und Stop
        if (e.KeyCode == Keys.S)
        {
            dropPointTimer.Start();
            movePointTimer.Start();
        }
        if (e.KeyCode == Keys.P)
        {
            dropPointTimer.Stop();
            movePointTimer.Stop();
            KeyDown -= Form1_KeyDown;
            DialogResult result = MessageBox.Show("Möchten Sie weiterspielen können?", "Stop", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
                InitGame();
            KeyDown += Form1_KeyDown;
        }
    }

    // Timerevent --> Punkt soll erstellt werden
    private void DropPointTimer_Tick(object? sender, EventArgs e)
    {
        if (reduceDropPointTimerInterval && dropPointTimer.Interval > 10)
            dropPointTimer.Interval -= 10;
        reduceDropPointTimerInterval = false; //heheheha shit on
        allPoints.Add(CreatePoint());
        Controls.Add(allPoints[^1]);
        // Game Over prüfen
        if (allPoints.Count > 10)
        {
            GameOver();
        }
    }

    // Neuer Punkt erstellen
    private Point CreatePoint() 
    {
        Point point = new Point() { Size = new Size(Point.PointSize, Point.PointSize) };
        point.BackColor = Color.Orange;
        point.Click += Point_Click;
        return point;
    }

    // Punkt wird mit der Maus angeklickt
    private void Point_Click(object? sender, EventArgs e)
    {
        if (sender is Point point)
        {
            reduceDropPointTimerInterval = true;
            Controls.Remove(point);
            allPoints.Remove(point);
            score++;
            Text = $"CtP - Punktestand: {score}";
        }
    }

    // Bei Game over
    private void GameOver()
    {
        dropPointTimer.Stop();
        movePointTimer.Stop();
        DialogResult result = MessageBox.Show($"Punktestand: {score}\nNochmal?", "Game Over", MessageBoxButtons.YesNo);
        if (result == DialogResult.Yes)
            InitGame();
        else
            Close();
    }
}
